using System.Linq.Expressions;
using LabelStock.Core.Abstractions;
using LabelStock.Core.Data;
using LabelStock.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace LabelStock.Core.Services;

public class LabelService(IDbContextFactory<LabelStockDbContext> dbFactory) : ILabelService
{

	private static readonly Expression<Func<StockEntry, LabelSummary>> ToSummary =
		e => new LabelSummary(e.Id, e.LabelId, e.Barcode, e.Description, e.Customer, e.Stock, e.BoxUnits);

	private static readonly Func<StockEntry, LabelSummary> EntryToSummary = ToSummary.Compile();

	public async Task<IReadOnlyList<LabelSummary>> SearchAsync(string query)
	{
		query = query.Trim();
		if (query.Length == 0)
		{
			return [];
		}

		await using var db = await dbFactory.CreateDbContextAsync();

		var exact = await db.StockEntries
			.AsNoTracking()
			.Where(e => e.Barcode == query || e.LabelId == query)
			.Select(ToSummary)
			.ToListAsync();

		if (exact.Count > 0)
		{
			return exact;
		}

		var pattern = $"%{EscapeLike(query)}%";

		return await db.StockEntries
			.AsNoTracking()
			.Where(e =>
				EF.Functions.Like(e.Description, pattern, "\\") ||
				EF.Functions.Like(e.Customer, pattern, "\\") ||
				(e.Barcode != null && EF.Functions.Like(e.Barcode, pattern, "\\")) ||
				(e.LabelId != null && EF.Functions.Like(e.LabelId, pattern, "\\")))
			.OrderBy(e => e.Description)
			.Select(ToSummary)
			.ToListAsync();
	}

	public async Task<IReadOnlyList<LabelSummary>> GetRecentAsync(int count)
	{
		await using var db = await dbFactory.CreateDbContextAsync();

		return await db.StockEntries
			.AsNoTracking()
			.OrderByDescending(e => e.UpdatedAt)
			.Take(count)
			.Select(ToSummary)
			.ToListAsync();
	}

	public async Task<IReadOnlyList<LabelSummary>> GetAllAsync(string? filter)
	{
		await using var db = await dbFactory.CreateDbContextAsync();

		var query = db.StockEntries.AsNoTracking();

		if (!string.IsNullOrWhiteSpace(filter))
		{
			var pattern = $"%{EscapeLike(filter.Trim())}%";
			query = query.Where(e =>
				EF.Functions.Like(e.Description, pattern, "\\") ||
				EF.Functions.Like(e.Customer, pattern, "\\") ||
				(e.Barcode != null && EF.Functions.Like(e.Barcode, pattern, "\\")) ||
				(e.LabelId != null && EF.Functions.Like(e.LabelId, pattern, "\\")));
		}

		return await query
			.OrderBy(e => e.Description)
			.Select(ToSummary)
			.ToListAsync();
	}

	public async Task<LabelSummary> CreateAsync(
		string? labelId, string? barcode, string customer, string description, int stock, int boxUnits)
	{
		labelId = NullIfBlank(labelId);
		barcode = NullIfBlank(barcode);
		Validate(labelId, barcode, customer, description, stock, boxUnits);

		await using var db = await dbFactory.CreateDbContextAsync();
		await EnsureUniqueAsync(db, ignoreEntryId: null, labelId, barcode);

		var stockEntry = new StockEntry(labelId, barcode, customer.Trim(), description.Trim(), stock, boxUnits, false);

		db.StockEntries.Add(stockEntry);
		await db.SaveChangesAsync();

		return EntryToSummary(stockEntry);
	}

	public async Task<LabelSummary> UpdateAsync(
		int entryId, string? labelId, string? barcode, string customer, string description, int stock, int boxUnits)
	{
		labelId = NullIfBlank(labelId);
		barcode = NullIfBlank(barcode);
		Validate(labelId, barcode, customer, description, stock, boxUnits);

		await using var db = await dbFactory.CreateDbContextAsync();
		await EnsureUniqueAsync(db, entryId, labelId, barcode);

		customer = customer.Trim();
		description = description.Trim();

		var changed = await db.StockEntries
			.Where(e => e.Id == entryId)
			.ExecuteUpdateAsync(s => s
				.SetProperty(e => e.LabelId, labelId)
				.SetProperty(e => e.Barcode, barcode)
				.SetProperty(e => e.Customer, customer)
				.SetProperty(e => e.Description, description)
				.SetProperty(e => e.Stock, stock)
				.SetProperty(e => e.BoxUnits, boxUnits)
				// If UpdatedAt is a DateTimeOffset in your entity, use DateTimeOffset.UtcNow here.
				.SetProperty(e => e.UpdatedAt, DateTime.UtcNow));

		if (changed == 0)
		{
			throw new InvalidOperationException("This label no longer exists.");
		}

		return await db.StockEntries
			.AsNoTracking()
			.Where(e => e.Id == entryId)
			.Select(ToSummary)
			.SingleAsync();
	}

	public async Task DeleteAsync(int entryId)
	{
		await using var db = await dbFactory.CreateDbContextAsync();

		await db.StockEntries
			.Where(e => e.Id == entryId)
			.ExecuteDeleteAsync();
	}

	// ---- helpers ----

	private static void Validate(string? labelId, string? barcode, string customer, string description, int stock, int boxUnits)
	{
		if (labelId is null && barcode is null)
		{
			throw new InvalidOperationException("Fill in an ID or a barcode.");
		}

		if (string.IsNullOrWhiteSpace(description))
		{
			throw new InvalidOperationException("Fill in a description.");
		}

		if (string.IsNullOrWhiteSpace(customer))
		{
			throw new InvalidOperationException("Fill in the customer.");
		}

		if (stock < 0)
		{
			throw new InvalidOperationException("Stock cannot be below 0.");
		}

		if (boxUnits < 1)
		{
			throw new InvalidOperationException("Units per box must be 1 or more.");
		}
	}

	/// <summary>
	/// Only compares a value that was actually filled in. Comparing a missing barcode would
	/// make every label without a barcode look like a duplicate of every other one.
	/// </summary>
	private static async Task EnsureUniqueAsync(LabelStockDbContext db, int? ignoreEntryId, string? labelId, string? barcode)
	{
		if (barcode is not null &&
			await db.StockEntries.AnyAsync(e => e.Barcode == barcode && e.Id != ignoreEntryId))
		{
			throw new InvalidOperationException("This barcode is already in the system.");
		}

		if (labelId is not null &&
			await db.StockEntries.AnyAsync(e => e.LabelId == labelId && e.Id != ignoreEntryId))
		{
			throw new InvalidOperationException("This ID is already in the system.");
		}
	}

	private static string? NullIfBlank(string? text) =>
		string.IsNullOrWhiteSpace(text) ? null : text.Trim();

	private static string EscapeLike(string text) =>
		text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}
