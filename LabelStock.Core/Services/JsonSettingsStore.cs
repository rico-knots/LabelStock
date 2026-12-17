using System.Text.Json;
using LabelStock.Core.Abstractions;
using LabelStock.Core.Settings;

namespace LabelStock.Core.Services;

public sealed class JsonSettingsStore : ISettingStore
{
	private sealed record Data(string? BackupFolder);


	private readonly string _file;
	private Data _data;

	public JsonSettingsStore()
	{
		_file = AppSettings.SettingsFilePath;
		_data = Load();
	}
	
	public string? BackupFolder => _data.BackupFolder;
	
	public async Task SetbackupFolderAsync(string backupFolder)
	{
		_data = _data with { BackupFolder = backupFolder };
		
		var temp = _file + ".temp";
		await File.WriteAllTextAsync(temp, JsonSerializer.Serialize(_data));
		File.Move(temp, _file, overwrite: true);
	}
	
	private Data Load()
	{
		try
		{
			return File.Exists(_file)
				? JsonSerializer.Deserialize<Data>(File.ReadAllText(_file)) ?? new Data(null)
				: new Data(null);
		}
		catch ( Exception e )
		{
			return new Data(null);
		}
	}
}