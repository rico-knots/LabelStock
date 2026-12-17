using LabelStock.Core.Models;

namespace LabelStock.Core.Abstractions;

public interface IBackupService
{
	BackupStatus Status { get; }
	event EventHandler? StatusChanged;

	Task BackupNowAsync(CancellationToken ct = default);
	Task RestoreNowAsync(string backupFile, CancellationToken ct = default);
	Task SetBackupFolderAsync(string folder);

	/// <summary>Checks every 15 minutes and backs up when the newest backup is older than 24 hours. Runs until cancelled.</summary>
	Task RunScheduleAsync(CancellationToken ct);
}