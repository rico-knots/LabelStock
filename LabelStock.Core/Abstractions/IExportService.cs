namespace LabelStock.Core.Abstractions;

public interface IExportService
{
	Task ExportStocksAsync(string xlsxFile, CancellationToken cancellationToken = default);
}