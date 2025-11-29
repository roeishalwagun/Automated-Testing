namespace PasswordValidationApp.Services
{
    public interface IValidationService
    {
        bool IsPasswordStrong(string password);
    }
}
