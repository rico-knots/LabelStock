using LabelStock.Core.Models;

namespace LabelStock.Core.Abstractions;

public interface ILabelService
{
    /// <summary>
    /// Looks up labels by what the user typed or scanned. An exact barcode or ID match returns
    /// just that label; anything else returns labels whose description, customer, ID or barcode contains the text.
    /// </summary>
    Task<IReadOnlyList<LabelSummary>> SearchAsync(string query);

    /// <summary>The labels to show under "Recently scanned".</summary>
    Task<IReadOnlyList<LabelSummary>> GetRecentAsync(int count);

    /// <summary>Every label, optionally filtered by description, customer, ID or barcode (admin list).</summary>
    Task<IReadOnlyList<LabelSummary>> GetAllAsync(string? filter);

    /// <summary>
    /// Creates a label. At least one of <paramref name="labelId"/> and <paramref name="barcode"/> must be given.
    /// Throws <see cref="InvalidOperationException"/> (with a message fit for the screen) if the ID or barcode already exists.
    /// </summary>
    Task<LabelSummary> CreateAsync(string? labelId, string? barcode, string customer, string description, int stock, int boxUnits);

    /// <summary>Changes every field of an existing label. Same rules and exceptions as <see cref="CreateAsync"/>.</summary>
    Task<LabelSummary> UpdateAsync(int entryId, string? labelId, string? barcode, string customer, string description, int stock, int boxUnits);

    Task DeleteAsync(int entryId);
}
