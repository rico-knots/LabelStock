namespace LabelStock.Core.Abstractions;

public interface ISettingStore
{
	string? BackupFolder { get; }
	Task SetbackupFolderAsync(string backupFolder);
}