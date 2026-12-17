using ClosedXML.Excel;
using LabelStock.Core.Abstractions;
using LabelStock.Core.Data;
using Microsoft.EntityFrameworkCore;

namespace LabelStock.Core.Services;

public class ExportService(IDbContextFactory<LabelStockDbContext> dbFactory) : IExportService
{
	public async Task ExportStocksAsync(string xlsxFile, CancellationToken cancellationToken = default)
	{
		await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

		var rows = await db.StockEntries
			.AsNoTracking()
			.OrderBy(e => e.Description)
			.Select(e => new { e.LabelId, e.Barcode, e.Customer, e.Description, e.Stock, e.BoxUnits })
			.ToListAsync(cancellationToken);

		using var workbook = new XLWorkbook();
		var sheet = workbook.Worksheets.Add("Labels");

		string[] headers = ["ID", "Barcode", "Customer", "Description", "Stock (Rolls)", "Rolls per box"];
		for (var c = 0; c < headers.Length; c++)
		{
			sheet.Cell(1, c + 1).Value = headers[c];
		}

		var row = 2;
		foreach (var r in rows)
		{
			sheet.Cell(row, 1).Value = r.LabelId ?? "";
			sheet.Cell(row, 2).Value = r.Barcode ?? "";   // text, so Excel does not turn a barcode into 8,7104E+12
			sheet.Cell(row, 3).Value = r.Customer;
			sheet.Cell(row, 4).Value = r.Description;
			sheet.Cell(row, 5).Value = r.Stock;
			sheet.Cell(row, 6).Value = r.BoxUnits;
			row++;
		}

		sheet.Row(1).Style.Font.Bold = true;
		sheet.SheetView.FreezeRows(1);
		sheet.Columns().AdjustToContents();   // the "wider columns" part

		workbook.SaveAs(xlsxFile);
	}
}