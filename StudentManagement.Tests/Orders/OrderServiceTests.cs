using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;
using StudentManagement.Data;
using StudentManagement.Models;
using StudentManagement.Repositories;
using StudentManagement.Services.Orders;
using StudentManagement.DTOs.Orders;
using Xunit;

namespace StudentManagement.Tests.Orders;

public class OrderServiceTests
{
    [Fact]
    public async Task CreateOrderAsync_EmptyCart_ThrowsException()
    {
        // Arrange: create an in-memory SQLite database
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);

        await context.Database.EnsureCreatedAsync();

        // Create a customer
        var user = new User
        {
            FullName = "Test Customer",
            Email = "customer@test.com",
            PasswordHash = "hashed-password",
            Role = UserRole.Customer,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        // Create an empty cart for the customer
        var cart = new Cart
        {
            UserId = user.UserId,
            CreatedAt = DateTime.UtcNow
        };

        context.Carts.Add(cart);
        await context.SaveChangesAsync();

        // Mock the repository
        var mockRepository = new Mock<IOrderRepository>();

        var service = new OrderService(
            context,
            mockRepository.Object);

        var dto = new CreateOrderDto
        {
            ShippingAddress = "Test Address",
            PaymentMethod = PaymentMethod.CashOnDelivery
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<
            InvalidOperationException>(
            () => service.CreateOrderAsync(user.UserId, dto));

        Assert.Equal("Your cart is empty.", exception.Message);

        // Verify that no order was created
        Assert.Empty(await context.Orders.ToListAsync());

        // Repository should not receive an order
        mockRepository.Verify(
            r => r.AddAsync(It.IsAny<Order>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateOrderAsync_InsufficientStock_ThrowsException()
    {
        // Arrange: create SQLite in-memory database
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);

        await context.Database.EnsureCreatedAsync();

        // Create customer
        var user = new User
        {
            FullName = "Test Customer",
            Email = "stock@test.com",
            PasswordHash = "hashed-password",
            Role = UserRole.Customer
        };

        context.Users.Add(user);

        // Create category
        var category = new Category
        {
            CategoryName = "Electronics"
        };

        context.Categories.Add(category);

        await context.SaveChangesAsync();

        // Create product with stock = 5
        var product = new Product
        {
            ProductName = "Keyboard",
            Price = 1000,
            StockQuantity = 5,
            CategoryId = category.CategoryId
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        // Create customer cart
        var cart = new Cart
        {
            UserId = user.UserId,
            CreatedAt = DateTime.UtcNow
        };

        context.Carts.Add(cart);
        await context.SaveChangesAsync();

        // Add 8 keyboards to cart
        context.CartItems.Add(new CartItem
        {
            CartId = cart.CartId,
            ProductId = product.ProductId,
            Quantity = 8,
            AddedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        // Create service
        var mockRepository = new Mock<IOrderRepository>();

        var service = new OrderService(
            context,
            mockRepository.Object);

        var dto = new CreateOrderDto
        {
            ShippingAddress = "Test Address",
            PaymentMethod = PaymentMethod.CashOnDelivery
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<
            InvalidOperationException>(
            () => service.CreateOrderAsync(user.UserId, dto));

        Assert.Contains("Insufficient stock", exception.Message);

        // Verify stock is unchanged
        var updatedProduct = await context.Products
            .FindAsync(product.ProductId);

        Assert.Equal(5, updatedProduct!.StockQuantity);

        // Verify no order was created
        Assert.Empty(await context.Orders.ToListAsync());

        mockRepository.Verify(
            r => r.AddAsync(It.IsAny<Order>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateOrderAsync_ValidCart_CreatesOrderAndCalculatesTotal()
    {
        // Arrange
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);

        await context.Database.EnsureCreatedAsync();

        // Create customer
        var user = new User
        {
            FullName = "Test Customer",
            Email = "success@test.com",
            PasswordHash = "hashed-password",
            Role = UserRole.Customer
        };

        context.Users.Add(user);

        // Create category
        var category = new Category
        {
            CategoryName = "Electronics"
        };

        context.Categories.Add(category);

        await context.SaveChangesAsync();

        // Create products
        var keyboard = new Product
        {
            ProductName = "Keyboard",
            Price = 1000,
            StockQuantity = 10,
            CategoryId = category.CategoryId
        };

        var mouse = new Product
        {
            ProductName = "Mouse",
            Price = 500,
            StockQuantity = 10,
            CategoryId = category.CategoryId
        };

        context.Products.AddRange(keyboard, mouse);

        await context.SaveChangesAsync();

        // Create cart
        var cart = new Cart
        {
            UserId = user.UserId,
            CreatedAt = DateTime.UtcNow
        };

        context.Carts.Add(cart);

        await context.SaveChangesAsync();

        // Add cart items
        context.CartItems.AddRange(
            new CartItem
            {
                CartId = cart.CartId,
                ProductId = keyboard.ProductId,
                Quantity = 2,
                AddedAt = DateTime.UtcNow
            },
            new CartItem
            {
                CartId = cart.CartId,
                ProductId = mouse.ProductId,
                Quantity = 3,
                AddedAt = DateTime.UtcNow
            });

        await context.SaveChangesAsync();

        //var mockRepository = new Mock<IOrderRepository>();

        // Use the real repository because it adds the order to this context
        var repository = new OrderRepository(context);

        var service = new OrderService(context, repository);

        var dto = new CreateOrderDto
        {
            ShippingAddress = "Chennai, Tamil Nadu",
            PaymentMethod = PaymentMethod.CashOnDelivery
        };

        // Act
        var result = await service.CreateOrderAsync(user.UserId, dto);

        // Assert: order total
        Assert.Equal(3500m, result.TotalAmount);

        // Assert: order status and payment status
        Assert.Equal(OrderStatus.Pending, result.Status);
        Assert.Equal(PaymentStatus.Pending, result.PaymentStatus);

        // Assert: order items
        Assert.Equal(2, result.Items.Count);

        // Assert: database order
        var savedOrder = await context.Orders
            .Include(o => o.OrderItems)
            .Include(o => o.Payment)
            .FirstOrDefaultAsync(o => o.OrderId == result.OrderId);

        Assert.NotNull(savedOrder);
        Assert.Equal(3500m, savedOrder.TotalAmount);
        Assert.Equal(2, savedOrder.OrderItems.Count);

        // Assert: stock reduced
        var updatedKeyboard = await context.Products
            .FindAsync(keyboard.ProductId);

        var updatedMouse = await context.Products
            .FindAsync(mouse.ProductId);

        Assert.Equal(8, updatedKeyboard!.StockQuantity);
        Assert.Equal(7, updatedMouse!.StockQuantity);

        // Assert: cart cleared
        var remainingCartItems = await context.CartItems
            .Where(ci => ci.CartId == cart.CartId)
            .ToListAsync();

        Assert.Empty(remainingCartItems);
    }

    [Fact]
    public async Task CreateOrderAsync_CardPayment_MarksPaymentSuccessful()
    {
        // Arrange: create SQLite database
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);

        await context.Database.EnsureCreatedAsync();

        var user = new User
        {
            FullName = "Payment Customer",
            Email = "payment@test.com",
            PasswordHash = "hashed-password",
            Role = UserRole.Customer
        };

        var category = new Category
        {
            CategoryName = "Electronics"
        };

        context.Users.Add(user);
        context.Categories.Add(category);

        await context.SaveChangesAsync();

        var product = new Product
        {
            ProductName = "Headphones",
            Price = 2000,
            StockQuantity = 10,
            CategoryId = category.CategoryId
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        var cart = new Cart
        {
            UserId = user.UserId,
            CreatedAt = DateTime.UtcNow
        };

        context.Carts.Add(cart);
        await context.SaveChangesAsync();

        context.CartItems.Add(new CartItem
        {
            CartId = cart.CartId,
            ProductId = product.ProductId,
            Quantity = 1,
            AddedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        var repository = new OrderRepository(context);

        var service = new OrderService(context, repository);

        var dto = new CreateOrderDto
        {
            ShippingAddress = "Chennai",
            PaymentMethod = PaymentMethod.Card
        };

        // Act
        var result = await service.CreateOrderAsync(user.UserId, dto);

        // Assert
        Assert.Equal(2000m, result.TotalAmount);
        Assert.Equal(OrderStatus.Confirmed, result.Status);
        Assert.Equal(PaymentStatus.Successful, result.PaymentStatus);
        Assert.Equal(PaymentMethod.Card, result.PaymentMethod);

        Assert.NotNull(result.TransactionReference);
        Assert.StartsWith("SIM-", result.TransactionReference);

        var savedPayment = await context.Payments
            .FirstOrDefaultAsync(p => p.OrderId == result.OrderId);

        Assert.NotNull(savedPayment);
        Assert.Equal(2000m, savedPayment.Amount);
        Assert.NotNull(savedPayment.PaymentDate);
    }

    [Fact]
    public async Task CancelOrderAsync_ValidOrder_CancelsAndRestoresStock()
    {
        // Arrange: create SQLite database
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);

        await context.Database.EnsureCreatedAsync();

        // Create customer and category
        var user = new User
        {
            FullName = "Cancel Customer",
            Email = "cancel@test.com",
            PasswordHash = "hashed-password",
            Role = UserRole.Customer
        };

        var category = new Category
        {
            CategoryName = "Accessories"
        };

        context.Users.Add(user);
        context.Categories.Add(category);

        await context.SaveChangesAsync();

        // Create product
        var product = new Product
        {
            ProductName = "Mouse",
            Price = 500,
            StockQuantity = 10,
            CategoryId = category.CategoryId
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        // Create cart
        var cart = new Cart
        {
            UserId = user.UserId,
            CreatedAt = DateTime.UtcNow
        };

        context.Carts.Add(cart);
        await context.SaveChangesAsync();

        context.CartItems.Add(new CartItem
        {
            CartId = cart.CartId,
            ProductId = product.ProductId,
            Quantity = 2,
            AddedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        var service = new OrderService(
            context,
            new OrderRepository(context));

        // Create order first
        var createdOrder = await service.CreateOrderAsync(
            user.UserId,
            new CreateOrderDto
            {
                ShippingAddress = "Chennai",
                PaymentMethod = PaymentMethod.CashOnDelivery
            });

        // Verify stock after checkout
        var productAfterCheckout =
            await context.Products.FindAsync(product.ProductId);

        Assert.Equal(8, productAfterCheckout!.StockQuantity);

        // Act: cancel order
        var cancelled = await service.CancelOrderAsync(
            createdOrder.OrderId,
            user.UserId);

        // Assert
        Assert.True(cancelled);

        var savedOrder = await context.Orders
            .Include(o => o.Payment)
            .FirstAsync(o => o.OrderId == createdOrder.OrderId);

        Assert.Equal(OrderStatus.Cancelled, savedOrder.Status);
        Assert.Equal(PaymentStatus.Pending, savedOrder.Payment!.Status);

        var restoredProduct =
            await context.Products.FindAsync(product.ProductId);

        Assert.Equal(10, restoredProduct!.StockQuantity);
    }

    [Fact]
    public async Task CancelOrderAsync_ShippedOrder_ReturnsFalse()
    {
        // Arrange
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);

        await context.Database.EnsureCreatedAsync();

        var user = new User
        {
            FullName = "Shipped Customer",
            Email = "shipped@test.com",
            PasswordHash = "hashed-password",
            Role = UserRole.Customer
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var order = new Order
        {
            UserId = user.UserId,
            OrderDate = DateTime.UtcNow,
            TotalAmount = 1500,
            ShippingAddress = "Chennai",
            Status = OrderStatus.Shipped
        };

        context.Orders.Add(order);
        await context.SaveChangesAsync();

        var service = new OrderService(
            context,
            new OrderRepository(context));

        // Act
        var result = await service.CancelOrderAsync(
            order.OrderId,
            user.UserId);

        // Assert
        Assert.False(result);

        var savedOrder = await context.Orders
            .FindAsync(order.OrderId);

        Assert.Equal(OrderStatus.Shipped, savedOrder!.Status);
    }

    [Fact]
    public async Task CancelOrderAsync_DeliveredOrder_ReturnsFalse()
    {
        // Arrange
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);

        await context.Database.EnsureCreatedAsync();

        var user = new User
        {
            FullName = "Delivered Customer",
            Email = "delivered@test.com",
            PasswordHash = "hashed-password",
            Role = UserRole.Customer
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var order = new Order
        {
            UserId = user.UserId,
            OrderDate = DateTime.UtcNow,
            TotalAmount = 2000,
            ShippingAddress = "Madurai",
            Status = OrderStatus.Delivered
        };

        context.Orders.Add(order);
        await context.SaveChangesAsync();

        var service = new OrderService(
            context,
            new OrderRepository(context));

        // Act
        var result = await service.CancelOrderAsync(
            order.OrderId,
            user.UserId);

        // Assert
        Assert.False(result);

        var savedOrder = await context.Orders
            .FindAsync(order.OrderId);

        Assert.Equal(OrderStatus.Delivered, savedOrder!.Status);
    }

    [Fact]
    public async Task GetOrderByIdAsync_OtherUsersOrder_ReturnsNull()
    {
        // Arrange
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);

        await context.Database.EnsureCreatedAsync();

        var customerA = new User
        {
            FullName = "Customer A",
            Email = "customerA@test.com",
            PasswordHash = "hashed-password",
            Role = UserRole.Customer
        };

        var customerB = new User
        {
            FullName = "Customer B",
            Email = "customerB@test.com",
            PasswordHash = "hashed-password",
            Role = UserRole.Customer
        };

        context.Users.AddRange(customerA, customerB);
        await context.SaveChangesAsync();

        // Customer A owns this order
        var order = new Order
        {
            UserId = customerA.UserId,
            OrderDate = DateTime.UtcNow,
            TotalAmount = 1500,
            ShippingAddress = "Chennai",
            Status = OrderStatus.Pending
        };

        context.Orders.Add(order);
        await context.SaveChangesAsync();

        var service = new OrderService(
            context,
            new OrderRepository(context));

        // Act: Customer B tries to access Customer A's order
        var result = await service.GetOrderByIdAsync(
            order.OrderId,
            customerB.UserId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetOrderHistoryAsync_ReturnsOnlyUsersOrdersInDescendingOrder()
    {
        // Arrange: create SQLite in-memory database
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);

        await context.Database.EnsureCreatedAsync();

        // Create two customers
        var customerA = new User
        {
            FullName = "Customer A",
            Email = "historyA@test.com",
            PasswordHash = "hashed-password",
            Role = UserRole.Customer
        };

        var customerB = new User
        {
            FullName = "Customer B",
            Email = "historyB@test.com",
            PasswordHash = "hashed-password",
            Role = UserRole.Customer
        };

        context.Users.AddRange(customerA, customerB);
        await context.SaveChangesAsync();

        // Create orders for Customer A
        var olderOrder = new Order
        {
            UserId = customerA.UserId,
            OrderDate = new DateTime(2026, 12, 1),
            TotalAmount = 1000,
            ShippingAddress = "Chennai",
            Status = OrderStatus.Delivered
        };

        var newerOrder = new Order
        {
            UserId = customerA.UserId,
            OrderDate = new DateTime(2026, 12, 10),
            TotalAmount = 2000,
            ShippingAddress = "Madurai",
            Status = OrderStatus.Confirmed
        };

        // Create an order for Customer B
        var customerBOrder = new Order
        {
            UserId = customerB.UserId,
            OrderDate = new DateTime(2026, 12, 11),
            TotalAmount = 3000,
            ShippingAddress = "Coimbatore",
            Status = OrderStatus.Pending
        };

        context.Orders.AddRange(
            olderOrder,
            newerOrder,
            customerBOrder);

        await context.SaveChangesAsync();

        var service = new OrderService(
            context,
            new OrderRepository(context));

        // Act: retrieve Customer A's order history
        var result = await service.GetOrderHistoryAsync(
            customerA.UserId);

        // Assert: Customer A should receive only two orders
        Assert.Equal(2, result.Count);

        // Assert: newest order should appear first
        Assert.Equal(newerOrder.OrderId, result[0].OrderId);
        Assert.Equal(olderOrder.OrderId, result[1].OrderId);

        // Assert: Customer B's order must not appear
        Assert.DoesNotContain(
            result,
            order => order.OrderId == customerBOrder.OrderId);
    }



}