using System.Collections.ObjectModel;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LabelStock.Core.Abstractions;
using LabelStock.Dektop.Services;
using LabelStock.Desktop.Services;

namespace LabelStock.Desktop.ViewModels;

/// <summary>Screen 5: backups, export, settings and the full label list with delete.</summary>
public partial class AdminViewModel : ViewModelBase
{
    private readonly ILabelService _labels;
    private readonly IBackupService _backup;
    private readonly Navigator _navigator;
    private readonly IFileDialogService _fileDialogs;
    private readonly IExportService _export;
    private readonly ISettingStore _settingStore;

    public AdminViewModel(ILabelService labels, IBackupService backup, Navigator navigator, IFileDialogService fileDialogs, IExportService export, ISettingStore settingStore)
    {
        _labels = labels;
        _backup = backup;
        _navigator = navigator;
        _fileDialogs = fileDialogs;
        _export = export;
        _settingStore = settingStore;

        RefreshBackup();
        _ = LoadRowsAsync();
    }

    public ObservableCollection<LabelRowViewModel> Rows { get; } = new();

    [ObservableProperty]
    private string _filterText = "";

    // ---- Backup box ----

    [ObservableProperty]
    private bool _backupOk;

    [ObservableProperty]
    private string _lastBackupText = "";

    [ObservableProperty]
    private string _backupNote = "";

    // ---- Messages ----

    /// <summary>Feedback after an admin action, empty when there is nothing to say.</summary>
    [ObservableProperty]
    private string _statusMessage = "";

    // ---- Delete confirmation ----

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasPendingDelete))]
    [NotifyPropertyChangedFor(nameof(DeleteQuestion))]
    private LabelRowViewModel? _pendingDelete;

    public bool HasPendingDelete => PendingDelete is not null;

    public string DeleteQuestion =>
        PendingDelete is null ? "" : $"Delete “{PendingDelete.Description}”? This cannot be undone.";

    partial void OnFilterTextChanged(string value) => _ = LoadRowsAsync();

    // ---- Commands ----

    [RelayCommand]
    private async Task BackupNowAsync()
    {
        StatusMessage = "";
        try
        {
            await _backup.BackupNowAsync();
            StatusMessage = "Backup finished.";
        }
        catch (Exception)
        {
            StatusMessage = "The backup did not work. Check that the USB stick is in the laptop.";
        }

        RefreshBackup();
    }

    [RelayCommand]
    private void NewLabel() => _navigator.GoTo<NewLabelViewModel>().Start(null);

    [RelayCommand]
    private async Task ConfirmDeleteAsync()
    {
        if (PendingDelete is not { } row)
        {
            return;
        }

        try
        {
            await _labels.DeleteAsync(row.Id);
            Rows.Remove(row);
            StatusMessage = $"Deleted “{row.Description}”.";
        }
        catch (Exception)
        {
            StatusMessage = "Could not delete the label. Please try again.";
        }

        PendingDelete = null;
    }

    [RelayCommand]
    private void CancelDelete() => PendingDelete = null;

    [RelayCommand]
    private void Lock() => _navigator.GoTo<ScanViewModel>();

    [RelayCommand]
    private async Task RestoreAsync()
    {
	    StatusMessage = "";
	    var file =
		    await _fileDialogs.PickOpenFileAsync("", _settingStore.BackupFolder ?? "", "SQLite Database", "*.db");

	    if ( file is null )
	    {
		    return;
	    }

	    try
	    {
		    await _backup.RestoreNowAsync(file);
		    await LoadRowsAsync();
		    RefreshBackup();
		    StatusMessage = "Restored from backup!";
		    
	    }
	    catch ( Exception e)
	    {
		    Console.WriteLine(e);
		    StatusMessage = "Something went wrong.";
	    }
    }

    [RelayCommand]
    private async Task ExportAsync()
    {
	    StatusMessage = "";
	    var path = await _fileDialogs.PickSaveFileAsync(
		    "Export label sheet", $"labels-{DateTime.Today:dd-MM-yyyy}", "Spreadsheet (Excel)", "*.xlsx");
	    if (path is null)
	    {
		    return; // the user cancelled
	    }

	    try
	    {
		    await _export.ExportStocksAsync(path);
		    StatusMessage = "Exported. You can open the file in Excel.";
	    }
	    catch (Exception e)
	    {
		    Console.WriteLine(e);
		    StatusMessage = "The export did not work. Try another folder.";
	    }
    }

    [RelayCommand]
    private void ChangePassword() => _navigator.GoTo<ChangePasswordViewModel>();


    public void ShowMessage(string message)
    {
	    StatusMessage = message;
    }

    [RelayCommand]
    
    private async Task ChooseBackupFolder()
    {
	    StatusMessage = "";
	    var path = await _fileDialogs.PickFolderAsync("labelstock_backups", _settingStore.BackupFolder ?? "");

	    if ( path is null )
	    {
		    return; // cancelled
	    }

	    try
	    {
		    await _backup.SetBackupFolderAsync(path);
		    StatusMessage = "Backup folder set to: " + path;
	    }
	    catch (Exception)
	    {
		    StatusMessage =  "Something went wrong.";
	    }
    }

    
    private async Task LoadRowsAsync()
    {
        try
        {
            var all = await _labels.GetAllAsync(string.IsNullOrWhiteSpace(FilterText) ? null : FilterText.Trim());

            Rows.Clear();
            foreach (var label in all)
            {
                Rows.Add(new LabelRowViewModel(
                    label,
                    edit: row => _navigator.GoTo<EditLabelViewModel>().Start(row.Label),
                    delete: row => PendingDelete = row));
            }
        }
        catch (Exception)
        {
            StatusMessage = "Could not load the labels.";
        }
    }

    private void RefreshBackup()
    {
        var status = _backup.Status;
        BackupOk = status.IsOk;
        LastBackupText = BackupFormat.LastBackupLine(status);
        BackupNote = status.IsOk
            ? "Saved to the USB stick. The 7 newest backups are kept."
            : status.Problem ?? "The last backup did not work.";
    }
}
