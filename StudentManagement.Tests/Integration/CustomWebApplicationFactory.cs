using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Data.Sqlite;
using StudentManagement.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace StudentManagement.Tests.Integration;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection =
        new("Data Source=:memory:");

    public CustomWebApplicationFactory()
    {
        // Keep the in-memory database alive.
        _connection.Open();

        // Start the application and create the test database.
        using var scope = Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        db.Database.EnsureCreated();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, configuration) =>
        {
            var testSettings = new Dictionary<string, string?>
            {
                // Test JWT settings
                ["Jwt:Issuer"] = "StudentManagementTest",
                ["Jwt:Audience"] = "StudentManagementTestClient",
                ["Jwt:SecretKey"] =
                    "THIS_IS_A_TEST_SECRET_KEY_WITH_AT_LEAST_32_BYTES",
                ["Jwt:ExpiryMinutes"] = "60",

                // Prevent AdminSeeder from accessing the database.
                ["AdminBootstrap:Email"] = "",
                ["AdminBootstrap:Password"] = "",
                ["AdminBootstrap:FullName"] = ""
            };

            configuration.AddInMemoryCollection(testSettings);
        });

        builder.ConfigureServices(services =>
        {
            // Remove the original SQL Server DbContext registration.
            services.RemoveAll<AppDbContext>();
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();

            // Register SQLite for integration tests.
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlite(_connection);
            });
            services.PostConfigure<JwtBearerOptions>(
    JwtBearerDefaults.AuthenticationScheme,
    options =>
    {
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine(
                    "JWT AUTHENTICATION FAILED: " +
                    context.Exception.ToString()
                );

                return Task.CompletedTask;
            },

            OnTokenValidated = context =>
            {
                Console.WriteLine("JWT AUTHENTICATION SUCCEEDED");

                return Task.CompletedTask;
            }
        };
    });
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
        }
    }
}