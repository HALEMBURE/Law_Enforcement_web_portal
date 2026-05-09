using Xunit;
using LawEnforcementWebPortal.Models;

namespace LawEnforcementWebPortal.Tests;

public class PasswordHelperTests
{
    [Fact]
    public void HashPassword_ReturnsSameHashForSamePassword()
    {
        // Arrange
        var password = "TestPassword123!";

        // Act
        var hash1 = PasswordHelper.HashPassword(password);
        var hash2 = PasswordHelper.HashPassword(password);

        // Assert
        Assert.Equal(hash1, hash2);
    }

    [Fact]
    public void HashPassword_ReturnsDifferentHashForDifferentPasswords()
    {
        // Arrange
        var password1 = "TestPassword123!";
        var password2 = "TestPassword456!";

        // Act
        var hash1 = PasswordHelper.HashPassword(password1);
        var hash2 = PasswordHelper.HashPassword(password2);

        // Assert
        Assert.NotEqual(hash1, hash2);
    }

    [Fact]
    public void VerifyPassword_ReturnsTrueForCorrectPassword()
    {
        // Arrange
        var password = "TestPassword123!";
        var hash = PasswordHelper.HashPassword(password);

        // Act
        var result = PasswordHelper.VerifyPassword(password, hash);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void VerifyPassword_ReturnsFalseForIncorrectPassword()
    {
        // Arrange
        var password = "TestPassword123!";
        var wrongPassword = "WrongPassword123!";
        var hash = PasswordHelper.HashPassword(password);

        // Act
        var result = PasswordHelper.VerifyPassword(wrongPassword, hash);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void HashPassword_NotEmpty()
    {
        // Arrange
        var password = "TestPassword123!";

        // Act
        var hash = PasswordHelper.HashPassword(password);

        // Assert
        Assert.NotEmpty(hash);
    }
}
