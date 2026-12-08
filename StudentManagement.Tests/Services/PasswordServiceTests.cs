using StudentManagement.Models;
using StudentManagement.Services;

namespace StudentManagement.Tests.Services;

public class PasswordServiceTests
{
    private readonly PasswordService _passwordService;

    public PasswordServiceTests()
    {
        _passwordService = new PasswordService();
    }

    [Fact]
    public void HashPassword_ShouldReturnHashedPassword()
    {
        // Arrange
        var user = new User
        {
            UserId = 1,
            Email = "test@example.com"
        };

        var password = "Test@12345";

        // Act
        var hashedPassword =
            _passwordService.HashPassword(user, password);

        // Assert
        Assert.NotNull(hashedPassword);
        Assert.NotEqual(password, hashedPassword);
    }

    [Fact]
    public void VerifyPassword_ShouldReturnTrue_WhenPasswordIsCorrect()
    {
        // Arrange
        var user = new User
        {
            UserId = 1,
            Email = "test@example.com"
        };

        var password = "Test@12345";

        var hashedPassword =
            _passwordService.HashPassword(user, password);

        // Act
        var result = _passwordService.VerifyPassword(
            user,
            hashedPassword,
            password
        );

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void VerifyPassword_ShouldReturnFalse_WhenPasswordIsIncorrect()
    {
        // Arrange
        var user = new User
        {
            UserId = 1,
            Email = "test@example.com"
        };

        var hashedPassword =
            _passwordService.HashPassword(user, "Test@12345");

        // Act
        var result = _passwordService.VerifyPassword(
            user,
            hashedPassword,
            "WrongPassword123"
        );

        // Assert
        Assert.False(result);
    }
}