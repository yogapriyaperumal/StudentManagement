using StudentManagement.DTOs.Auth;
using StudentManagement.Models;
using StudentManagement.Repositories;

namespace StudentManagement.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly PasswordService _passwordService;

    public AuthService(
        IAuthRepository authRepository,
        PasswordService passwordService)
    {
        _authRepository = authRepository;
        _passwordService = passwordService;
    }

    public async Task<RegisterResponseDto> RegisterAsync(RegisterDto dto)
    {
        // Normalize user input.
        var email = dto.Email.Trim().ToLowerInvariant();
        var fullName = dto.FullName.Trim();

        // Check whether email already exists.
        if (await _authRepository.EmailExistsAsync(email))
        {
            throw new InvalidOperationException(
                "An account with this email already exists.");
        }

        // Create a new user.
        var user = new User
        {
            FullName = fullName,
            Email = email,

            // Public registration always creates Customer accounts.
            Role = UserRole.Customer,

            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        // Hash the password before saving.
        user.PasswordHash =
            _passwordService.HashPassword(user, dto.Password);

        // Save user in database.
        await _authRepository.AddAsync(user);

        // Return safe response without password hash.
        return new RegisterResponseDto
        {
            UserId = user.UserId,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.ToString()
        };
    }
}