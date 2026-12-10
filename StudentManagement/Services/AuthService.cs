using StudentManagement.DTOs.Auth;
using StudentManagement.Models;
using StudentManagement.Repositories;

namespace StudentManagement.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly PasswordService _passwordService;
    private readonly JwtService _jwtService;

    public AuthService(
    IAuthRepository authRepository,
    PasswordService passwordService,
    JwtService jwtService)
    {
        _authRepository = authRepository;
        _passwordService = passwordService;
        _jwtService = jwtService;
    }

    // USER REGISTRATION
    public async Task<RegisterResponseDto> RegisterAsync(RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var fullName = dto.FullName.Trim();

        if (await _authRepository.EmailExistsAsync(email))
        {
            throw new InvalidOperationException(
                "An account with this email already exists.");
        }

        var user = new User
        {
            FullName = fullName,
            Email = email,
            Role = UserRole.Customer,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        user.PasswordHash =
            _passwordService.HashPassword(user, dto.Password);

        await _authRepository.AddAsync(user);

        return new RegisterResponseDto
        {
            UserId = user.UserId,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.ToString()
        };
    }

    // USER LOGIN
    public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        // Find user by email.
        var user = await _authRepository.GetByEmailAsync(email);

        // Reject unknown or inactive accounts.
        if (user == null || !user.IsActive)
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        // Verify entered password against stored hash.
        var isPasswordValid = _passwordService.VerifyPassword(
            user,
            user.PasswordHash,
            dto.Password
        );

        if (!isPasswordValid)
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        // Return safe user information.
        return new LoginResponseDto
        {
            UserId = user.UserId,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.ToString(),
            Token = _jwtService.GenerateToken(user)
        };
    }
}