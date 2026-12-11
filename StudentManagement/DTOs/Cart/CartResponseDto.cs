
namespace StudentManagement.DTOs.Cart;

public class CartResponseDto
{
    public int CartId { get; set; }

    public List<CartItemResponseDto> Items { get; set; } = [];

    public int TotalItems { get; set; }

    public decimal TotalAmount { get; set; }
}
