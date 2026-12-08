using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentManagement.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Existing tables are already present in the database.
        }
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Preserve existing database tables and data.
        }
    }
}
