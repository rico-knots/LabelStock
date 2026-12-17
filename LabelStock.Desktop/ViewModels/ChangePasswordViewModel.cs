using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LabelStock.Core.Abstractions;
using LabelStock.Desktop.Services;

namespace LabelStock.Desktop.ViewModels;

/// <summary>Admin > Settings > Change admin password. Needs the current password first.</summary>
public partial class ChangePasswordViewModel : ViewModelBase
{
    private const int MinimumLength = 6;

    private readonly IAuthService _auth;
    private readonly Navigator _navigator;

    public ChangePasswordViewModel(IAuthService auth, Navigator navigator)
    {
        _auth = auth;
        _navigator = navigator;
    }

    [ObservableProperty]
    private string _currentPassword = "";

    [ObservableProperty]
    private string _newPassword = "";

    [ObservableProperty]
    private string _confirmPassword = "";

    [ObservableProperty]
    private bool _showPassword;

    [ObservableProperty]
    private string _error = "";

    public string RequirementText => $"Use at least {MinimumLength} characters.";

    [RelayCommand]
    private async Task SaveAsync()
    {
        Error = "";

        if (CurrentPassword.Length == 0)
        {
            Error = "Type the current password first.";
            return;
        }

        if (NewPassword.Length < MinimumLength)
        {
            Error = $"The new password needs at least {MinimumLength} characters.";
            return;
        }

        if (NewPassword != ConfirmPassword)
        {
            Error = "The two new passwords are not the same. Please type the second one again.";
            ConfirmPassword = "";
            return;
        }

        if (NewPassword == CurrentPassword)
        {
            Error = "The new password is the same as the current one. Choose a different one.";
            return;
        }

        try
        {
            if (!await _auth.ChangePasswordAsync(CurrentPassword, NewPassword))
            {
                Error = "The current password is not correct.";
                CurrentPassword = "";
                return;
            }

            _navigator.GoTo<AdminViewModel>().ShowMessage("Password changed.");
        }
        catch (Exception)
        {
            Error = "Could not change the password. Please try again.";
        }
    }

    [RelayCommand]
    private void Cancel() => _navigator.GoTo<AdminViewModel>();
}
