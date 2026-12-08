using Microsoft.AspNetCore.Identity;
using StudentManagement.Models;

namespace StudentManagement.Services;

public class PasswordService
{
    private readonly PasswordHasher<User> _passwordHasher;

    public PasswordService()
    {
        _passwordHasher = new PasswordHasher<User>();
    }

    // Convert the original password into a secure hash.
    public string HashPassword(User user, string password)
    {
        return _passwordHasher.HashPassword(user, password);
    }

    // Verify the entered password against the stored hash.
    public bool VerifyPassword(
        User user,
        string hashedPassword,
        string enteredPassword)
    {
        var result = _passwordHasher.VerifyHashedPassword(
            user,
            hashedPassword,
            enteredPassword
        );

        return result != PasswordVerificationResult.Failed;
    }
}