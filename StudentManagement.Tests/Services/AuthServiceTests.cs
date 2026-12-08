using Moq;
using StudentManagement.DTOs.Auth;
using StudentManagement.Models;
using StudentManagement.Repositories;
using StudentManagement.Services;

namespace StudentManagement.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IAuthRepository> _repositoryMock;
    private readonly PasswordService _passwordService;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _repositoryMock = new Mock<IAuthRepository>();
        _passwordService = new PasswordService();

        _authService = new AuthService(
            _repositoryMock.Object,
            _passwordService);
    }

    [Fact]
    public async Task RegisterAsync_ShouldRegisterCustomer_WhenDataIsValid()
    {
        // Arrange
        var dto = new RegisterDto
        {
            FullName = "Test User",
            Email = "TEST@example.com",
            Password = "Test@12345"
        };

        User? savedUser = null;

        _repositoryMock
            .Setup(r => r.EmailExistsAsync("test@example.com"))
            .ReturnsAsync(false);

        _repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<User>()))
            .Callback<User>(user =>
            {
                user.UserId = 1;
                savedUser = user;
            })
            .Returns(Task.CompletedTask);

        // Act
        var result = await _authService.RegisterAsync(dto);

        // Assert
        Assert.Equal(1, result.UserId);
        Assert.Equal("Test User", result.FullName);
        Assert.Equal("test@example.com", result.Email);
        Assert.Equal("Customer", result.Role);

        Assert.NotNull(savedUser);
        Assert.NotEqual(dto.Password, savedUser.PasswordHash);

        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<User>()),
            Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_ShouldThrowException_WhenEmailAlreadyExists()
    {
        // Arrange
        var dto = new RegisterDto
        {
            FullName = "Test User",
            Email = "test@example.com",
            Password = "Test@12345"
        };

        _repositoryMock
            .Setup(r => r.EmailExistsAsync("test@example.com"))
            .ReturnsAsync(true);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _authService.RegisterAsync(dto));

        // Assert
        Assert.Contains("already exists", exception.Message);

        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_ShouldNormalizeEmailAndName()
    {
        // Arrange
        var dto = new RegisterDto
        {
            FullName = "  Test User  ",
            Email = "  TEST@EXAMPLE.COM  ",
            Password = "Test@12345"
        };

        User? savedUser = null;

        _repositoryMock
            .Setup(r => r.EmailExistsAsync("test@example.com"))
            .ReturnsAsync(false);

        _repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<User>()))
            .Callback<User>(user => savedUser = user)
            .Returns(Task.CompletedTask);

        // Act
        await _authService.RegisterAsync(dto);

        // Assert
        Assert.NotNull(savedUser);
        Assert.Equal("Test User", savedUser.FullName);
        Assert.Equal("test@example.com", savedUser.Email);
    }
}