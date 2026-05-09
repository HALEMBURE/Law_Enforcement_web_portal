using LawEnforcementWebPortal.Models;
using LawEnforcementWebPortal.Services;
using Xunit;

namespace LawEnforcementWebPortal.Tests;

public class PasswordServiceTests
{
    private readonly PasswordService _passwordService = new();

    [Fact]
    public void HashPassword_CreatesNonLegacyHash()
    {
        var hash = _passwordService.HashPassword("StrongPassword123!");

        Assert.NotEmpty(hash);
        Assert.NotEqual(PasswordHelper.HashPassword("StrongPassword123!"), hash);
    }

    [Fact]
    public void VerifyPassword_AcceptsCurrentHash()
    {
        var password = "StrongPassword123!";
        var hash = _passwordService.HashPassword(password);

        var verified = _passwordService.VerifyPassword(password, hash, out var upgradedHash);

        Assert.True(verified);
        Assert.Null(upgradedHash);
    }

    [Fact]
    public void VerifyPassword_AcceptsLegacyHashAndRequestsUpgrade()
    {
        var password = "LegacyPassword123!";
        var legacyHash = PasswordHelper.HashPassword(password);

        var verified = _passwordService.VerifyPassword(password, legacyHash, out var upgradedHash);

        Assert.True(verified);
        Assert.NotNull(upgradedHash);
        Assert.NotEqual(legacyHash, upgradedHash);
    }

    [Fact]
    public void VerifyPassword_RejectsIncorrectPassword()
    {
        var verified = _passwordService.VerifyPassword("wrong", _passwordService.HashPassword("correct"), out var upgradedHash);

        Assert.False(verified);
        Assert.Null(upgradedHash);
    }
}
