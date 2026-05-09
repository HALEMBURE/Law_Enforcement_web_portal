using System.Text.RegularExpressions;

namespace LawEnforcementWebPortal.Services;

public interface IPasswordValidator
{
    (bool IsValid, string ErrorMessage) ValidatePassword(string password);
}

public class PasswordValidator : IPasswordValidator
{
    private const int MinPasswordLength = 8;

    public (bool IsValid, string ErrorMessage) ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return (false, "Password cannot be empty");

        if (password.Length < MinPasswordLength)
            return (false, $"Password must be at least {MinPasswordLength} characters long");

        if (!Regex.IsMatch(password, @"[A-Z]"))
            return (false, "Password must contain at least one uppercase letter");

        if (!Regex.IsMatch(password, @"[a-z]"))
            return (false, "Password must contain at least one lowercase letter");

        if (!Regex.IsMatch(password, @"[0-9]"))
            return (false, "Password must contain at least one digit");

        if (!Regex.IsMatch(password, @"[!@#$%^&*()_+\-=\[\]{};:',.<>?/\\|`~]"))
            return (false, "Password must contain at least one special character (!@#$%^&*()_+-=[]{}:',.<>?/\\|`~)");

        return (true, "Password is valid");
    }
}
