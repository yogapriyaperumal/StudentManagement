
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Services;

public class AdminSeeder
{
    private readonly AppDbContext _context;
    private readonly PasswordService _passwordService;
    private readonly IConfiguration _configuration;

    public AdminSeeder(
        AppDbContext context,
        PasswordService passwordService,
        IConfiguration configuration)
    {
        _context = context;
        _passwordService = passwordService;
        _configuration = configuration;
    }

    public async Task CreateAdminIfNotExistsAsync()
    {
        var email = _configuration["AdminBootstrap:Email"];
        var password = _configuration["AdminBootstrap:Password"];
        var fullName = _configuration["AdminBootstrap:FullName"];

        // Skip if bootstrap credentials are not configured.
        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(fullName))
        {
            return;
        }

        email = email.Trim().ToLowerInvariant();

        // Do not overwrite an existing account.
        var existingUser = await _context.Users
            .AnyAsync(u => u.Email == email);

        if (existingUser)
        {
            return;
        }

        var admin = new User
        {
            FullName = fullName.Trim(),
            Email = email,
            Role = UserRole.Admin,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        admin.PasswordHash =
            _passwordService.HashPassword(admin, password);

        _context.Users.Add(admin);

        await _context.SaveChangesAsync();
    }
}
