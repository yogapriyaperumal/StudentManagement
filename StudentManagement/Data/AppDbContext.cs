
using Microsoft.EntityFrameworkCore;
using StudentManagement.Models;

namespace StudentManagement.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<InventoryTransaction> InventoryTransactions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Student table configuration
        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(s => s.StudentId);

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

        // Department table configuration
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(d => d.DepartmentId);

            entity.Property(d => d.DepartmentName)
                .HasColumnType("varchar(100)")
                .IsRequired();
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.CategoryId);

            entity.Property(c => c.CategoryName)
                .HasColumnType("varchar(100)")
                .IsRequired();

            entity.HasIndex(c => c.CategoryName)
                .IsUnique();
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.ProductId);

            entity.Property(p => p.ProductName)
                .HasColumnType("varchar(150)")
                .IsRequired();

            entity.Property(p => p.Description)
                .HasColumnType("varchar(500)");

            entity.Property(p => p.Price)
                .HasColumnType("decimal(10,2)");

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_Products_Price",
                    "[Price] > 0");

                table.HasCheckConstraint(
                    "CK_Products_StockQuantity",
                    "[StockQuantity] >= 0");
            });

            entity.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(p => p.CategoryId);
        });
        // User table configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.UserId);

            entity.Property(u => u.FullName)
                .HasColumnType("varchar(100)")
                .IsRequired();

            entity.Property(u => u.Email)
                .HasColumnType("varchar(150)")
                .IsRequired();

            // Email must be unique.
            entity.HasIndex(u => u.Email)
                .IsUnique();

            entity.Property(u => u.PasswordHash)
                .HasColumnType("varchar(500)")
                .IsRequired();

            // Store enum as text: Admin or Customer.
            entity.Property(u => u.Role)
                .HasConversion<string>()
                .HasColumnType("varchar(20)")
                .IsRequired();

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_Users_Role",
                    "[Role] IN ('Admin', 'Customer')");
            });

            entity.Property(u => u.CreatedAt)
                .HasColumnType("datetime2")
                .IsRequired();

            entity.Property(u => u.IsActive)
                .HasDefaultValue(true);
        });
        // Cart configuration
        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasKey(c => c.CartId);

            entity.HasIndex(c => c.UserId)
                  .IsUnique();

            entity.Property(c => c.CreatedAt)
                  .HasDefaultValueSql("GETDATE()");

            entity.HasOne(c => c.User)
                  .WithOne()
                  .HasForeignKey<Cart>(c => c.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // CartItem configuration
        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasKey(ci => ci.CartItemId);

            entity.HasIndex(ci => new { ci.CartId, ci.ProductId })
                  .IsUnique();

            entity.HasIndex(ci => ci.CartId);

            entity.HasIndex(ci => ci.ProductId);

            entity.Property(ci => ci.Quantity)
                  .IsRequired();

            entity.Property(ci => ci.AddedAt)
                  .HasDefaultValueSql("GETDATE()");

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_CartItems_Quantity",
                    "[Quantity] > 0");
            });

            entity.HasOne(ci => ci.Cart)
                  .WithMany(c => c.CartItems)
                  .HasForeignKey(ci => ci.CartId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ci => ci.Product)
                  .WithMany()
                  .HasForeignKey(ci => ci.ProductId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
        // Order configuration
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.OrderId);

            entity.Property(o => o.TotalAmount)
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            entity.Property(o => o.ShippingAddress)
                .HasColumnType("varchar(500)")
                .IsRequired();

            entity.Property(o => o.Status)
                .HasConversion<string>()
                .HasColumnType("varchar(20)")
                .IsRequired();

            entity.Property(o => o.OrderDate)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("GETDATE()");

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_Orders_TotalAmount",
                    "[TotalAmount] > 0");

                table.HasCheckConstraint(
                    "CK_Orders_Status",
                    "[Status] IN ('Pending', 'Confirmed', 'Processing', 'Shipped', 'Delivered', 'Cancelled')");
            });

            entity.HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(o => o.UserId);
            entity.HasIndex(o => o.OrderDate);
        });
        // OrderItem configuration
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(oi => oi.OrderItemId);

            entity.Property(oi => oi.ProductName)
                .HasColumnType("varchar(150)")
                .IsRequired();

            entity.Property(oi => oi.UnitPrice)
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            entity.Property(oi => oi.Subtotal)
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_OrderItems_Quantity",
                    "[Quantity] > 0");

                table.HasCheckConstraint(
                    "CK_OrderItems_UnitPrice",
                    "[UnitPrice] > 0");

                table.HasCheckConstraint(
                    "CK_OrderItems_Subtotal",
                    "[Subtotal] > 0");
            });

            entity.HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(oi => oi.OrderId);
            entity.HasIndex(oi => oi.ProductId);
        });
        // Payment configuration
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(p => p.PaymentId);

            entity.HasIndex(p => p.OrderId)
                .IsUnique();

            entity.Property(p => p.Amount)
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            entity.Property(p => p.PaymentMethod)
                .HasConversion<string>()
                .HasColumnType("varchar(30)")
                .IsRequired();

            entity.Property(p => p.Status)
                .HasConversion<string>()
                .HasColumnType("varchar(20)")
                .IsRequired();

            entity.Property(p => p.TransactionReference)
                .HasColumnType("varchar(100)");

            entity.Property(p => p.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("GETDATE()");

            entity.Property(p => p.PaymentDate)
                .HasColumnType("datetime2");

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_Payments_Amount",
                    "[Amount] > 0");

                table.HasCheckConstraint(
                    "CK_Payments_Status",
                    "[Status] IN ('Pending', 'Successful', 'Failed', 'Refunded')");

                table.HasCheckConstraint(
                    "CK_Payments_Method",
                    "[PaymentMethod] IN ('CashOnDelivery', 'Card', 'UPI')");
            });

            entity.HasOne(p => p.Order)
                .WithOne(o => o.Payment)
                .HasForeignKey<Payment>(p => p.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        // Inventory transaction configuration
        modelBuilder.Entity<InventoryTransaction>(entity =>
        {
            entity.HasKey(i => i.InventoryTransactionId);

            entity.Property(i => i.TransactionType)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(i => i.Notes)
                .HasMaxLength(300);

            entity.Property(i => i.TransactionDate)
                .HasColumnType("datetime2")
                .IsRequired();

            entity.HasCheckConstraint(
                "CK_InventoryTransactions_QuantityChanged",
                "[QuantityChanged] <> 0");

            entity.HasCheckConstraint(
                "CK_InventoryTransactions_StockAfterTransaction",
                "[StockAfterTransaction] >= 0");

            entity.HasOne(i => i.Product)
                .WithMany()
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(i => new
            {
                i.ProductId,
                i.TransactionDate
            });
        });
    }
}
