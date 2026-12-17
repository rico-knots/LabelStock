using System.Globalization;
using LabelStock.Core.Abstractions;
using LabelStock.Core.Data;
using LabelStock.Core.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LabelStock.Core.Services;

public class BackupService(IDbContextFactory<LabelStockDbContext> dbFactory, ISettingStore settings) : IBackupService
{
	private const string Prefix = "labelstock-";
	private const string SafetyPrefix = "before-restore-";
	private const string Extension = ".db";
	private const string DateFormat = "yyyy-MM-dd_HHmm";
	private const int KeepBackups = 7;
	private static readonly TimeSpan MaxAge = TimeSpan.FromHours(24);

	private readonly SemaphoreSlim _gate = new(1, 1);   // never two backups/restores at once

	public BackupStatus Status { get; private set; } = ReadStatusFromDisk(settings.BackupFolder);

	public event EventHandler? StatusChanged;

	// ---------------- Backup ----------------

	public async Task BackupNowAsync(CancellationToken ct = default)
	{
		await _gate.WaitAsync(ct);
		string? tempPath = null;
		try
		{
			var folder = settings.BackupFolder;
			if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
			{
				throw new InvalidOperationException("USB stick not found.");
			}

			var finalPath = Path.Combine(folder, $"{Prefix}{DateTime.Now.ToString(DateFormat, CultureInfo.InvariantCulture)}{Extension}");
			tempPath = finalPath + ".tmp";   // a half-written file must never look like a backup

			await using var db = await dbFactory.CreateDbContextAsync(ct);
			var live = (SqliteConnection)db.Database.GetDbConnection();
			await EnsureOpenAsync(live, ct);

			await CopyToFileAsync(live, tempPath, ct);
			await VerifyAsync(tempPath, ct);

			File.Move(tempPath, finalPath, overwrite: true);
			tempPath = null;

			Prune(folder);
			SetStatus(ReadStatusFromDisk(folder));
		}
		catch (Exception ex)
		{
			SetStatus(new BackupStatus(false, Status.LastSuccess,
				ex is InvalidOperationException ? ex.Message : "The backup did not work"));
			throw;   // the admin screen shows its own message
		}
		finally
		{
			if (tempPath is not null)
			{
				try { File.Delete(tempPath); } catch (IOException) { }
			}
			_gate.Release();
		}
	}

	// ---------------- Restore ----------------

	public async Task RestoreNowAsync(string backupFile, CancellationToken ct = default)
	{
		await _gate.WaitAsync(ct);
		try
		{
			if (!File.Exists(backupFile))
			{
				throw new InvalidOperationException("The backup file was not found.");
			}

			// Refuse anything that is not a healthy LabelStock database BEFORE touching the live one.
			await VerifyAsync(backupFile, ct);
			await RequireStockTableAsync(backupFile, ct);

			await using var db = await dbFactory.CreateDbContextAsync(ct);
			var live = (SqliteConnection)db.Database.GetDbConnection();
			await EnsureOpenAsync(live, ct);

			// Safety copy of what is there now, so a wrong restore can be undone.
			var safetyFolder = settings.BackupFolder is { } f && Directory.Exists(f)
				? f
				: Path.GetDirectoryName(live.DataSource)!;
			var safetyFile = Path.Combine(safetyFolder,
				$"{SafetyPrefix}{DateTime.Now.ToString("yyyy-MM-dd_HHmmss", CultureInfo.InvariantCulture)}{Extension}");
			await CopyToFileAsync(live, safetyFile, ct);

			// Copy the chosen backup INTO the live database. SQLite does this as one transaction,
			// so a failure halfway leaves the current data untouched.
			await using (var backup = new SqliteConnection($"Data Source={backupFile};Mode=ReadOnly;Pooling=False"))
			{
				await backup.OpenAsync(ct);
				await Task.Run(() => backup.BackupDatabase(live), ct);
			}

			// An older backup may lack newer columns: bring it up to date.
			await db.Database.MigrateAsync(ct);
			SqliteConnection.ClearAllPools();
		}
		finally
		{
			_gate.Release();
		}
	}

	// ---------------- Settings ----------------

	public async Task SetBackupFolderAsync(string folder)
	{
		await settings.SetbackupFolderAsync(folder);
		SetStatus(ReadStatusFromDisk(folder));
	}

	// ---------------- Schedule ----------------

	public async Task RunScheduleAsync(CancellationToken ct)
	{
		using var timer = new PeriodicTimer(TimeSpan.FromMinutes(15));
		do
		{
			SetStatus(ReadStatusFromDisk(settings.BackupFolder));   // also notices a pulled-out stick

			var tooOld = Status.LastSuccess is null || DateTimeOffset.Now - Status.LastSuccess > MaxAge;
			if (tooOld && Directory.Exists(settings.BackupFolder ?? ""))
			{
				try { await BackupNowAsync(ct); }
				catch (Exception) when (!ct.IsCancellationRequested) { /* Status already says why */ }
			}
		}
		while (await timer.WaitForNextTickAsync(ct));
	}

	// ---------------- Helpers ----------------

	private void SetStatus(BackupStatus status)
	{
		if (status == Status)
		{
			return;
		}

		Status = status;
		StatusChanged?.Invoke(this, EventArgs.Empty);
	}

	private static BackupStatus ReadStatusFromDisk(string? folder)
	{
		if (string.IsNullOrEmpty(folder))
		{
			return new BackupStatus(false, null, "No backup folder chosen");
		}

		if (!Directory.Exists(folder))
		{
			return new BackupStatus(false, null, "USB stick not found");
		}

		var newest = Directory.EnumerateFiles(folder, $"{Prefix}*{Extension}")
			.Select(TryReadDate)
			.Where(d => d is not null)
			.Max();

		if (newest is null)
		{
			return new BackupStatus(false, null, "No backup yet");
		}

		var when = new DateTimeOffset(newest.Value);
		return DateTimeOffset.Now - when > MaxAge + TimeSpan.FromHours(2)   // slack so it does not flicker at exactly 24h
			? new BackupStatus(false, when, "Last backup is too old")
			: new BackupStatus(true, when, null);
	}

	private static DateTime? TryReadDate(string path)
	{
		var name = Path.GetFileNameWithoutExtension(path)[Prefix.Length..];
		return DateTime.TryParseExact(name, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
			? date
			: null;
	}

	private static void Prune(string folder)
	{
		var old = Directory.EnumerateFiles(folder, $"{Prefix}*{Extension}")
			.OrderByDescending(f => f)   // the date is in the name, so name order is date order
			.Skip(KeepBackups);

		foreach (var file in old)
		{
			try { File.Delete(file); } catch (IOException) { /* try again next time */ }
		}
	}

	private static async Task EnsureOpenAsync(SqliteConnection connection, CancellationToken ct)
	{
		if (connection.State != System.Data.ConnectionState.Open)
		{
			await connection.OpenAsync(ct);
		}
	}

	// Pooling=False: otherwise SQLite keeps the file open and moving or deleting it fails on Windows.
	private static async Task CopyToFileAsync(SqliteConnection source, string file, CancellationToken ct)
	{
		await using var destination = new SqliteConnection($"Data Source={file};Pooling=False");
		await destination.OpenAsync(ct);
		await Task.Run(() => source.BackupDatabase(destination), ct);

		await using var command = destination.CreateCommand();
		command.CommandText = "PRAGMA journal_mode = DELETE;";
		await command.ExecuteNonQueryAsync(ct);
	}

	private static async Task VerifyAsync(string file, CancellationToken ct)
	{
		await using var check = new SqliteConnection($"Data Source={file};Mode=ReadOnly;Pooling=False");
		await check.OpenAsync(ct);

		await using var command = check.CreateCommand();
		command.CommandText = "PRAGMA integrity_check;";
		if ((string?)await command.ExecuteScalarAsync(ct) != "ok")
		{
			throw new InvalidOperationException("The backup file is damaged.");
		}
	}

	private static async Task RequireStockTableAsync(string file, CancellationToken ct)
	{
		await using var check = new SqliteConnection($"Data Source={file};Mode=ReadOnly;Pooling=False");
		await check.OpenAsync(ct);

		await using var command = check.CreateCommand();
		command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'StockEntries';";
		if ((long)(await command.ExecuteScalarAsync(ct) ?? 0L) == 0)
		{
			throw new InvalidOperationException("This is not a LabelStock backup.");
		}
	}
}