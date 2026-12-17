using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace LabelStock.Dektop.Services;

public interface IFileDialogService
{
	Task<string?> PickOpenFileAsync(string title, string startLocation, string fileTypeName,
		string pattern);
	Task<string?> PickSaveFileAsync(string title, string suggestedFileName, string fileTypeName, string extension);
	Task<string?> PickFolderAsync(string title, string startLocation);
}