
using StudentManagement.DTOs.Cart;

namespace StudentManagement.Services;

public interface ICartService
{
    Task<CartResponseDto> GetCartAsync(int userId);

    Task<CartResponseDto> AddItemAsync(
        int userId, AddCartItemDto dto);

    Task<CartResponseDto> UpdateItemAsync(
        int userId, int cartItemId, UpdateCartItemDto dto);

    Task<CartResponseDto> RemoveItemAsync(
        int userId, int cartItemId);
}
