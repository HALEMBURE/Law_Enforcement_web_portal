using Xunit;
using LawEnforcementWebPortal.Services;

namespace LawEnforcementWebPortal.Tests;

public class PasswordValidatorTests
{
    [Fact]
    public void ValidatePassword_RejectsEmptyPassword()
    {
        // Arrange
        var validator = new PasswordValidator();

        // Act
        var result = validator.ValidatePassword("");

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("cannot be empty", result.ErrorMessage);
    }

    [Fact]
    public void ValidatePassword_RejectsTooShortPassword()
    {
        // Arrange
        var validator = new PasswordValidator();

        // Act
        var result = validator.ValidatePassword("Pass1!");

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("at least 8 characters", result.ErrorMessage);
    }

    [Fact]
    public void ValidatePassword_RejectsPasswordWithoutUppercase()
    {
        // Arrange
        var validator = new PasswordValidator();

        // Act
        var result = validator.ValidatePassword("password123!");

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("uppercase", result.ErrorMessage);
    }

    [Fact]
    public void ValidatePassword_RejectsPasswordWithoutLowercase()
    {
        // Arrange
        var validator = new PasswordValidator();

        // Act
        var result = validator.ValidatePassword("PASSWORD123!");

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("lowercase", result.ErrorMessage);
    }

    [Fact]
    public void ValidatePassword_RejectsPasswordWithoutNumber()
    {
        // Arrange
        var validator = new PasswordValidator();

        // Act
        var result = validator.ValidatePassword("Password!");

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("digit", result.ErrorMessage);
    }

    [Fact]
    public void ValidatePassword_RejectsPasswordWithoutSpecialCharacter()
    {
        // Arrange
        var validator = new PasswordValidator();

        // Act
        var result = validator.ValidatePassword("Password123");

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("special character", result.ErrorMessage);
    }

    [Fact]
    public void ValidatePassword_AcceptsValidPassword()
    {
        // Arrange
        var validator = new PasswordValidator();

        // Act
        var result = validator.ValidatePassword("ValidPassword123!");

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void ValidatePassword_AcceptsPasswordWithVariousSpecialCharacters()
    {
        // Arrange
        var validator = new PasswordValidator();

        // Act
        var validPasswords = new[]
        {
            "TestPass123!",
            "TestPass123@",
            "TestPass123#",
            "TestPass123$",
            "TestPass123%"
        };

        // Assert
        foreach (var password in validPasswords)
        {
            var result = validator.ValidatePassword(password);
            Assert.True(result.IsValid, $"Password '{password}' should be valid");
        }
    }
}
