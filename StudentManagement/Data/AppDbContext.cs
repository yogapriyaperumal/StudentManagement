using Microsoft.EntityFrameworkCore;
using StudentManagement.Models;
using System.Reflection.Emit;

namespace StudentManagement.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }

    public DbSet<Department> Departments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>(entity =>
        {
            entity.Property(s => s.StudentName)
                .HasColumnType("varchar(100)")
                .IsRequired();

            entity.Property(s => s.Email)
                .HasColumnType("varchar(150)")
                .IsRequired();

            entity.HasIndex(s => s.Email)
                .IsUnique();

            entity.HasOne(s => s.Department)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.DepartmentId);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.Property(d => d.DepartmentName)
                .HasColumnType("varchar(100)")
                .IsRequired();
        });
    }
}