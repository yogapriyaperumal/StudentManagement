
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.DTOs.Orders;
using StudentManagement.Models;
using StudentManagement.Repositories;

namespace StudentManagement.Services.Orders;

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;
    private readonly IOrderRepository _orderRepository;

    public OrderService(
        AppDbContext context,
        IOrderRepository orderRepository)
    {
        _context = context;
        _orderRepository = orderRepository;
    }

    // Create an order from the customer's cart
    public async Task<OrderResponseDto> CreateOrderAsync(
        int userId,
        CreateOrderDto dto)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            // Get the customer's cart with its products
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
            {
                throw new InvalidOperationException(
                    "Your cart is empty.");
            }

            // Validate stock and calculate total
            decimal totalAmount = 0;

            foreach (var cartItem in cart.CartItems)
            {
                if (cartItem.Product == null)
                {
                    throw new InvalidOperationException(
                        "A product in your cart is unavailable.");
                }

                if (cartItem.Product.StockQuantity < cartItem.Quantity)
                {
                    throw new InvalidOperationException(
                        $"Insufficient stock for {cartItem.Product.ProductName}.");
                }

                totalAmount +=
                    cartItem.Product.Price * cartItem.Quantity;
            }

            // Create the order
            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                ShippingAddress = dto.ShippingAddress.Trim(),
                TotalAmount = totalAmount,
                Status = OrderStatus.Pending
            };

            // Create order items and update inventory
            foreach (var cartItem in cart.CartItems)
            {
                var product = cartItem.Product!;

                var subtotal = product.Price * cartItem.Quantity;

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    UnitPrice = product.Price,
                    Quantity = cartItem.Quantity,
                    Subtotal = subtotal
                });

                // Reduce available stock
                product.StockQuantity -= cartItem.Quantity;
            }

            // Simulate payment
            var payment = new Payment
            {
                Amount = totalAmount,
                PaymentMethod = dto.PaymentMethod,
                CreatedAt = DateTime.UtcNow
            };

            if (dto.PaymentMethod == PaymentMethod.CashOnDelivery)
            {
                payment.Status = PaymentStatus.Pending;
                order.Status = OrderStatus.Pending;
            }
            else
            {
                payment.Status = PaymentStatus.Successful;
                payment.PaymentDate = DateTime.UtcNow;
                payment.TransactionReference =
                    $"SIM-{Guid.NewGuid():N}";

                order.Status = OrderStatus.Confirmed;
            }

            order.Payment = payment;

            // Add order to the database context
            await _orderRepository.AddAsync(order);

            // Save once to generate the OrderId
            await _context.SaveChangesAsync();

            // Record stock deductions after OrderId is available
            foreach (var item in order.OrderItems)
            {
                var product = cart.CartItems
                    .Select(ci => ci.Product!)
                    .First(p => p.ProductId == item.ProductId);

                _context.InventoryTransactions.Add(
                    new InventoryTransaction
                    {
                        ProductId = product.ProductId,
                        QuantityChanged = -item.Quantity,
                        StockAfterTransaction = product.StockQuantity,
                        TransactionType = "Order",
                        Notes = "Stock deducted during checkout",
                        TransactionDate = DateTime.UtcNow,
                        OrderId = order.OrderId
                    });
            }

            // Clear customer's cart
            cart.CartItems.Clear();
            cart.UpdatedAt = DateTime.UtcNow;

            // Save inventory transactions and cart changes
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return MapToResponse(order);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    // Get one order belonging to the customer
    public async Task<OrderResponseDto?> GetOrderByIdAsync(
        int orderId,
        int userId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);

        if (order == null || order.UserId != userId)
        {
            return null;
        }

        return MapToResponse(order);
    }

    // Get customer's order history
    public async Task<List<OrderResponseDto>> GetOrderHistoryAsync(
        int userId)
    {
        var orders =
            await _orderRepository.GetByUserIdAsync(userId);

        return orders.Select(MapToResponse).ToList();
    }

    // Cancel an eligible order
    public async Task<bool> CancelOrderAsync(
        int orderId,
        int userId)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null || order.UserId != userId)
            {
                await transaction.RollbackAsync();
                return false;
            }

            // Only pending or confirmed orders can be cancelled
            if (order.Status != OrderStatus.Pending &&
                order.Status != OrderStatus.Confirmed)
            {
                await transaction.RollbackAsync();
                return false;
            }

            // Restore stock and record inventory transactions
            foreach (var item in order.OrderItems)
            {
                if (item.Product != null)
                {
                    item.Product.StockQuantity += item.Quantity;

                    _context.InventoryTransactions.Add(
                        new InventoryTransaction
                        {
                            ProductId = item.Product.ProductId,
                            QuantityChanged = item.Quantity,
                            StockAfterTransaction =
                                item.Product.StockQuantity,
                            TransactionType = "OrderCancellation",
                            Notes = "Stock restored after order cancellation",
                            TransactionDate = DateTime.UtcNow,
                            OrderId = order.OrderId
                        });
                }
            }

            order.Status = OrderStatus.Cancelled;

            // Simulate refund for successful payments
            if (order.Payment?.Status == PaymentStatus.Successful)
            {
                order.Payment.Status = PaymentStatus.Refunded;
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    // Convert Order entity into response DTO
    private static OrderResponseDto MapToResponse(Order order)
    {
        return new OrderResponseDto
        {
            OrderId = order.OrderId,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            ShippingAddress = order.ShippingAddress,
            Status = order.Status,

            Items = order.OrderItems.Select(item =>
                new OrderItemResponseDto
                {
                    OrderItemId = item.OrderItemId,
                    ProductId = item.ProductId ?? 0,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    Subtotal = item.Subtotal
                }).ToList(),

            PaymentStatus =
                order.Payment?.Status ?? PaymentStatus.Pending,

            PaymentMethod =
                order.Payment?.PaymentMethod ??
                PaymentMethod.CashOnDelivery,

            TransactionReference =
                order.Payment?.TransactionReference
        };
    }
}
