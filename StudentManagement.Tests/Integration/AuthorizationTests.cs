using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using StudentManagement.Models;
using Xunit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;

namespace StudentManagement.Tests.Integration;

public class AuthorizationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public AuthorizationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private void AuthenticateAs(UserRole role)
    {
        var token = TestAuthTokenFactory.GenerateToken(role);

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    [Fact]
    public async Task Categories_WithoutToken_Returns401()
    {
        var response = await _client.GetAsync("/api/categories");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Categories_WithInvalidToken_Returns401()
    {
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", "invalid-token");

        var response = await _client.GetAsync("/api/categories");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Customer_CanViewCategories()
    {
        AuthenticateAs(UserRole.Customer);

        var response = await _client.GetAsync("/api/categories");

        var responseBody = await response.Content.ReadAsStringAsync();

        Console.WriteLine($"HTTP STATUS: {(int)response.StatusCode}");
        Console.WriteLine($"RESPONSE: {responseBody}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Customer_CannotCreateCategory()
    {
        AuthenticateAs(UserRole.Customer);

        var response = await _client.PostAsJsonAsync(
            "/api/categories",
            new
            {
                CategoryName = "Test Category"
            });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Customer_CanViewProducts()
    {
        AuthenticateAs(UserRole.Customer);

        var response = await _client.GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Customer_CannotCreateProduct()
    {
        AuthenticateAs(UserRole.Customer);

        var response = await _client.PostAsJsonAsync(
            "/api/products",
            new
            {
                ProductName = "Test Product",
                Description = "Integration test",
                Price = 100.00m,
                StockQuantity = 10,
                CategoryId = 1
            });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Admin_CanViewCategories()
    {
        AuthenticateAs(UserRole.Admin);

        var response = await _client.GetAsync("/api/categories");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Admin_CanViewProducts()
    {
        AuthenticateAs(UserRole.Admin);

        var response = await _client.GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
    [Fact]
    public async Task Admin_CanCreateCategory()
    {
        AuthenticateAs(UserRole.Admin);

        var response = await _client.PostAsJsonAsync(
            "/api/categories",
            new
            {
                CategoryName = $"Integration Category {Guid.NewGuid()}"
            });

        Assert.True(
            response.IsSuccessStatusCode,
            $"Expected a successful response, but received {(int)response.StatusCode}"
        );
    }
    [Fact]
    public void CustomerToken_ShouldPassJwtValidation()
    {
        var token = TestAuthTokenFactory.GenerateToken(UserRole.Customer);

        var options = _factory.Services
            .GetRequiredService<IOptionsMonitor<JwtBearerOptions>>()
            .Get(JwtBearerDefaults.AuthenticationScheme);

        var handler = new JwtSecurityTokenHandler();

        try
        {
            handler.ValidateToken(
                token,
                options.TokenValidationParameters,
                out var validatedToken
            );

            Assert.NotNull(validatedToken);
        }
        catch (Exception ex)
        {
            Assert.Fail($"JWT validation failed: {ex}");
        }
    }
}