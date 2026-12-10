
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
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
    private readonly JwtService _jwtService;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _repositoryMock = new Mock<IAuthRepository>();
        _passwordService = new PasswordService();

        // Configure JWT settings for testing.
        var jwtSettings = Options.Create(new JwtSettings
        {
            Issuer = "StudentManagementAPI",
            Audience = "StudentManagementAngular",
            SecretKey = "THIS_IS_A_TEST_SECRET_KEY_WITH_AT_LEAST_32_BYTES",
            ExpiryMinutes = 60
        });

        _jwtService = new JwtService(jwtSettings);

        // Inject all three dependencies into AuthService.
        _authService = new AuthService(
            _repositoryMock.Object,
            _passwordService,
            _jwtService);
    }

    // REGISTRATION TESTS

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

    // LOGIN TESTS

    [Fact]
    public async Task LoginAsync_ShouldSucceed_WhenCredentialsAreValid()
    {
        // Arrange
        var user = new User
        {
            UserId = 1,
            FullName = "Test User",
            Email = "test@example.com",
            Role = UserRole.Customer,
            IsActive = true
        };

        user.PasswordHash =
            _passwordService.HashPassword(user, "Test@12345");

        _repositoryMock
            .Setup(r => r.GetByEmailAsync("test@example.com"))
            .ReturnsAsync(user);

        var dto = new LoginDto
        {
            Email = "TEST@example.com",
            Password = "Test@12345"
        };

        // Act
        var result = await _authService.LoginAsync(dto);

        // Assert
        Assert.Equal(1, result.UserId);
        Assert.Equal("test@example.com", result.Email);
        Assert.Equal("Customer", result.Role);
    }

    [Fact]
    public async Task LoginAsync_ShouldFail_WhenEmailDoesNotExist()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetByEmailAsync("unknown@example.com"))
            .ReturnsAsync((User?)null);

        var dto = new LoginDto
        {
            Email = "unknown@example.com",
            Password = "Test@12345"
        };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _authService.LoginAsync(dto));
    }

    [Fact]
    public async Task LoginAsync_ShouldFail_WhenPasswordIsIncorrect()
    {
        // Arrange
        var user = new User
        {
            UserId = 1,
            Email = "test@example.com",
            IsActive = true
        };

        user.PasswordHash =
            _passwordService.HashPassword(user, "Test@12345");

        _repositoryMock
            .Setup(r => r.GetByEmailAsync("test@example.com"))
            .ReturnsAsync(user);

        var dto = new LoginDto
        {
            Email = "test@example.com",
            Password = "WrongPassword123"
        };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _authService.LoginAsync(dto));
    }

    [Fact]
    public async Task LoginAsync_ShouldFail_WhenAccountIsInactive()
    {
        // Arrange
        var user = new User
        {
            UserId = 1,
            Email = "test@example.com",
            IsActive = false
        };

        user.PasswordHash =
            _passwordService.HashPassword(user, "Test@12345");

        _repositoryMock
            .Setup(r => r.GetByEmailAsync("test@example.com"))
            .ReturnsAsync(user);

        var dto = new LoginDto
        {
            Email = "test@example.com",
            Password = "Test@12345"
        };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _authService.LoginAsync(dto));
    }

    // JWT TEST

    [Fact]
    public async Task LoginAsync_ShouldReturnJwtToken_WhenCredentialsAreValid()
    {
        // Arrange
        var user = new User
        {
            UserId = 1,
            FullName = "Test User",
            Email = "test@example.com",
            Role = UserRole.Customer,
            IsActive = true
        };

        user.PasswordHash =
            _passwordService.HashPassword(user, "Test@12345");

        _repositoryMock
            .Setup(r => r.GetByEmailAsync("test@example.com"))
            .ReturnsAsync(user);

        var dto = new LoginDto
        {
            Email = "test@example.com",
            Password = "Test@12345"
        };

        // Act
        var result = await _authService.LoginAsync(dto);

        // Assert
        Assert.NotNull(result.Token);
        Assert.NotEmpty(result.Token);

        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(result.Token);

        Assert.Equal(
            "StudentManagementAPI",
            token.Issuer);

        Assert.Equal(
            "test@example.com",
            token.Claims.First(c => c.Type == "email").Value);

        Assert.Contains(
            token.Claims,
            c => c.Type == ClaimTypes.Role
                 && c.Value == "Customer");

        Assert.Contains(
            token.Claims,
            c => c.Type == ClaimTypes.Name
                 && c.Value == "Test User");

        Assert.True(token.ValidTo > DateTime.UtcNow);
    }
}
