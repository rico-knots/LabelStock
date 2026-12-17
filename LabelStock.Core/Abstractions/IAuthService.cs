namespace LabelStock.Core.Abstractions;

public interface IAuthService
{
    Task<bool> VerifyPasswordAsync(string password);
    Task<bool> PasswordExistsAsync();
    Task<bool> ChangePasswordAsync(string oldPassword, string newPassword);
    Task SetPasswordAsync(string password);
}
