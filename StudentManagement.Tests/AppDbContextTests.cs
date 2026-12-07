using Xunit;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;


namespace StudentManagement.Tests;

public class AppDbContextTests
{
    [Fact]
    public async Task CanConnectToDatabase_ReturnsTrue()
    {
        // Arrange
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);

        // Act
        await context.Database.EnsureCreatedAsync();
        var result = await context.Database.CanConnectAsync();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void DbContext_ContainsStudentsAndDepartments()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;

        using var context = new AppDbContext(options);

        // Act
        var students = context.Model.FindEntityType(typeof(StudentManagement.Models.Student));
        var departments = context.Model.FindEntityType(typeof(StudentManagement.Models.Department));

        // Assert
        Assert.NotNull(students);
        Assert.NotNull(departments);
    }
}
