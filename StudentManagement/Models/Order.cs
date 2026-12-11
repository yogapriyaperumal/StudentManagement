
namespace StudentManagement.Models;

public class Order
{
    public int OrderId { get; set; }

    public int UserId { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    public decimal TotalAmount { get; set; }

    public string ShippingAddress { get; set; } = string.Empty;

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    // Customer who placed the order
    public User User { get; set; } = null!;

    // Products included in this order
    public ICollection<OrderItem> OrderItems { get; set; }
        = new List<OrderItem>();

    // Payment information
    public Payment? Payment { get; set; }
}
