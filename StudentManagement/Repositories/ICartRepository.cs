
using StudentManagement.Models;

namespace StudentManagement.Repositories;

public interface ICartRepository
{
    Task<Cart?> GetCartByUserIdAsync(int userId);

    Task<Cart?> GetCartByIdAsync(int cartId);

    Task<Cart> CreateCartAsync(int userId);

    Task<CartItem?> GetCartItemAsync(int cartId, int productId);

    Task<CartItem?> GetCartItemByIdAsync(int cartId, int cartItemId);

    Task AddCartItemAsync(CartItem item);

    Task RemoveCartItemAsync(CartItem item);

    Task SaveChangesAsync();
}
