using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using StudentManagement.Models;

namespace StudentManagement.Tests.Integration;

public static class TestAuthTokenFactory
{
    private const string SecretKey =
        "THIS_IS_A_TEST_SECRET_KEY_WITH_AT_LEAST_32_BYTES";

    public static string GenerateToken(UserRole role)
    {
        var claims = new[]
        {
            new Claim(
                JwtRegisteredClaimNames.Sub,
                "100"
            ),

            new Claim(
                JwtRegisteredClaimNames.Email,
                "test@example.com"
            ),

            new Claim(
                ClaimTypes.Name,
                "Integration Test User"
            ),

            new Claim(
                ClaimTypes.Role,
                role.ToString()
            )
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(SecretKey)
        );

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer: "StudentManagementTest",
            audience: "StudentManagementTestClient",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}