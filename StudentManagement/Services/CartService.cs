
using StudentManagement.DTOs.Cart;
using StudentManagement.Models;
using StudentManagement.Repositories;

namespace StudentManagement.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public CartService(
        ICartRepository cartRepository,
        IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task<CartResponseDto> GetCartAsync(int userId)
    {
        var cart = await GetOrCreateCartAsync(userId);

        return MapCart(cart);
    }

    public async Task<CartResponseDto> AddItemAsync(
        int userId, AddCartItemDto dto)
    {
        if (dto.Quantity < 1 || dto.Quantity > 100)
            throw new InvalidOperationException(
                "Quantity must be between 1 and 100.");

        var cart = await GetOrCreateCartAsync(userId);

        // Find product
        var product = await _productRepository
            .GetByIdAsync(dto.ProductId);

        if (product == null)
            throw new KeyNotFoundException("Product not found.");

        if (product.StockQuantity < dto.Quantity)
            throw new InvalidOperationException(
                "Insufficient product stock.");

        // Check whether product already exists in cart
        var existingItem = await _cartRepository.GetCartItemAsync(
            cart.CartId, dto.ProductId);

        if (existingItem != null)
        {
            var newQuantity = existingItem.Quantity + dto.Quantity;

            if (newQuantity > 100 ||
                newQuantity > product.StockQuantity)
            {
                throw new InvalidOperationException(
                    "Requested quantity exceeds available stock.");
            }

            existingItem.Quantity = newQuantity;
        }
        else
        {
            var cartItem = new CartItem
            {
                CartId = cart.CartId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                AddedAt = DateTime.UtcNow
            };

            await _cartRepository.AddCartItemAsync(cartItem);
        }

        cart.UpdatedAt = DateTime.UtcNow;

        await _cartRepository.SaveChangesAsync();

        return MapCart(
            await _cartRepository.GetCartByUserIdAsync(userId)
            ?? throw new InvalidOperationException("Cart not found."));
    }

    public async Task<CartResponseDto> UpdateItemAsync(
        int userId, int cartItemId, UpdateCartItemDto dto)
    {
        if (dto.Quantity < 1 || dto.Quantity > 100)
            throw new InvalidOperationException(
                "Quantity must be between 1 and 100.");

        var cart = await GetOrCreateCartAsync(userId);

        var item = await _cartRepository.GetCartItemByIdAsync(
            cart.CartId, cartItemId);

        if (item == null)
            throw new KeyNotFoundException("Cart item not found.");

        var product = await _productRepository
            .GetByIdAsync(item.ProductId);

        if (product == null)
            throw new KeyNotFoundException("Product not found.");

        if (dto.Quantity > product.StockQuantity)
            throw new InvalidOperationException(
                "Insufficient product stock.");

        item.Quantity = dto.Quantity;
        cart.UpdatedAt = DateTime.UtcNow;

        await _cartRepository.SaveChangesAsync();

        return MapCart(
            await _cartRepository.GetCartByUserIdAsync(userId)
            ?? throw new InvalidOperationException("Cart not found."));
    }

    public async Task<CartResponseDto> RemoveItemAsync(
        int userId, int cartItemId)
    {
        var cart = await GetOrCreateCartAsync(userId);

        var item = await _cartRepository.GetCartItemByIdAsync(
            cart.CartId, cartItemId);

        if (item == null)
            throw new KeyNotFoundException("Cart item not found.");

        await _cartRepository.RemoveCartItemAsync(item);

        cart.UpdatedAt = DateTime.UtcNow;

        await _cartRepository.SaveChangesAsync();

        return MapCart(
            await _cartRepository.GetCartByUserIdAsync(userId)
            ?? throw new InvalidOperationException("Cart not found."));
    }

    private async Task<Cart> GetOrCreateCartAsync(int userId)
    {
        var cart = await _cartRepository.GetCartByUserIdAsync(userId);

        if (cart != null)
            return cart;

        cart = await _cartRepository.CreateCartAsync(userId);

        await _cartRepository.SaveChangesAsync();

        return cart;
    }

    private static CartResponseDto MapCart(Cart cart)
    {
        var items = cart.CartItems.Select(item =>
            new CartItemResponseDto
            {
                CartItemId = item.CartItemId,
                ProductId = item.ProductId,
                ProductName = item.Product.ProductName,
                Price = item.Product.Price,
                Quantity = item.Quantity,
                Subtotal = item.Product.Price * item.Quantity
            }).ToList();

        return new CartResponseDto
        {
            CartId = cart.CartId,
            Items = items,
            TotalItems = items.Sum(item => item.Quantity),
            TotalAmount = items.Sum(item => item.Subtotal)
        };
    }
}
