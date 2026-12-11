
namespace StudentManagement.Models;

public class Cart
{
    public int CartId { get; set; }

    // The customer who owns this cart
    public int UserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    // Navigation property
    public User User { get; set; } = null!;

    // One cart can contain many cart items
    public ICollection<CartItem> CartItems { get; set; }
        = new List<CartItem>();
}
