
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using LabelStock.Dektop.Services;

namespace LabelStock.Desktop.Services;

public class FileDialogService : IFileDialogService
{
	public async Task<string?> PickOpenFileAsync(string title, string startLocation,
		string fileTypeName, string pattern)
	{
		var topLevel = TopLevel.GetTopLevel(GetMainWindow());
		if ( topLevel is null ) return null;
		
		IStorageFolder? start = await topLevel.StorageProvider.TryGetFolderFromPathAsync(startLocation);

		var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
		{
			AllowMultiple = false,
			SuggestedStartLocation = start,
			FileTypeFilter = new[]
			{
				new FilePickerFileType(fileTypeName) { Patterns = new [] { pattern } }
			}
		});

		return files.Count == 0 ? null : files[0].TryGetLocalPath();
	}


	public async Task<string?> PickSaveFileAsync(string title, string suggestedFileName, string fileTypeName, string extension)
	{
		var topLevel = TopLevel.GetTopLevel(GetMainWindow());
		if ( topLevel is null ) return null;

		var res = await topLevel.StorageProvider.SaveFilePickerWithResultAsync(new FilePickerSaveOptions()
		{
			Title = title,
			SuggestedFileName = suggestedFileName,
			DefaultExtension = extension.TrimStart('*', '.'),
			FileTypeChoices = new[]
			{
				new FilePickerFileType(fileTypeName) { Patterns = new [] { extension } }
			}
		});

		return res.File?.TryGetLocalPath();
	}
	
	public async Task<string?> PickFolderAsync(string title, string startLocation)
	{
		var topLevel = TopLevel.GetTopLevel(GetMainWindow());
		if ( topLevel is null ) return null;
		
		IStorageFolder? start = await topLevel.StorageProvider.TryGetFolderFromPathAsync(startLocation);

		var res = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
		{
			AllowMultiple = false,
			SuggestedStartLocation = start,
			Title = title
			
		});

		return res.Count == 0 ? null : res[0].TryGetLocalPath();
	}


	private static Window? GetMainWindow() =>
		(Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;
}