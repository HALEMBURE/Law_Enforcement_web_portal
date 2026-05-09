using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace LawEnforcementWebPortal.Services;

public interface IPasswordService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string storedHash, out string? upgradedHash);
}

public class PasswordService : IPasswordService
{
    private static readonly Regex LegacySha256Pattern = new("^[A-F0-9]{64}$", RegexOptions.Compiled);
    private readonly PasswordHasher<string> _passwordHasher = new();

    public string HashPassword(string password)
    {
        return _passwordHasher.HashPassword(string.Empty, password);
    }

    public bool VerifyPassword(string password, string storedHash, out string? upgradedHash)
    {
        upgradedHash = null;

        if (string.IsNullOrWhiteSpace(storedHash))
        {
            return false;
        }

        if (IsLegacySha256Hash(storedHash))
        {
            var legacyHashToCompare = ComputeLegacyHash(password);
            var legacyVerified = legacyHashToCompare == storedHash;
            if (legacyVerified)
            {
                upgradedHash = HashPassword(password);
            }

            return legacyVerified;
        }

        var result = _passwordHasher.VerifyHashedPassword(string.Empty, storedHash, password);
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            upgradedHash = HashPassword(password);
        }

        return result != PasswordVerificationResult.Failed;
    }

    private static bool IsLegacySha256Hash(string storedHash)
    {
        return LegacySha256Pattern.IsMatch(storedHash);
    }

    private static string ComputeLegacyHash(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}
