
using Moq;
using StudentManagement.DTOs.Cart;
using StudentManagement.Models;
using StudentManagement.Repositories;
using StudentManagement.Services;
using Xunit;

namespace StudentManagement.Tests.Services;

public class CartServiceTests
{
    private readonly Mock<ICartRepository> _cartRepo = new();
    private readonly Mock<IProductRepository> _productRepo = new();
    private readonly CartService _service;

    public CartServiceTests()
    {
        _service = new CartService(
            _cartRepo.Object,
            _productRepo.Object);
    }

    private static Cart CreateCart()
    {
        return new Cart
        {
            CartId = 1,
            UserId = 10,
            CartItems = new List<CartItem>()
        };
    }

    private static Product CreateProduct()
    {
        return new Product
        {
            ProductId = 5,
            ProductName = "Laptop",
            Price = 50000,
            StockQuantity = 10
        };
    }

    [Fact]
    public async Task GetCartAsync_ShouldCreateCart_WhenCartDoesNotExist()
    {
        var cart = CreateCart();

        _cartRepo.Setup(r => r.GetCartByUserIdAsync(10))
            .ReturnsAsync((Cart?)null);

        _cartRepo.Setup(r => r.CreateCartAsync(10))
            .ReturnsAsync(cart);

        _cartRepo.Setup(r => r.GetCartByUserIdAsync(10))
            .ReturnsAsync(cart);

        var result = await _service.GetCartAsync(10);

        Assert.Equal(1, result.CartId);
        _cartRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task AddItemAsync_ShouldAddNewProduct()
    {
        var cart = CreateCart();
        var product = CreateProduct();

        _cartRepo.Setup(r => r.GetCartByUserIdAsync(10))
            .ReturnsAsync(cart);

        _productRepo.Setup(r => r.GetByIdAsync(5))
            .ReturnsAsync(product);

        _cartRepo.Setup(r => r.GetCartItemAsync(1, 5))
            .ReturnsAsync((CartItem?)null);

        _cartRepo.Setup(r => r.GetCartByUserIdAsync(10))
            .ReturnsAsync(() =>
            {
                cart.CartItems = new List<CartItem>
                {
                    new()
                    {
                        CartItemId = 1,
                        CartId = 1,
                        ProductId = 5,
                        Quantity = 2,
                        Product = product
                    }
                };

                return cart;
            });

        var result = await _service.AddItemAsync(
            10,
            new AddCartItemDto
            {
                ProductId = 5,
                Quantity = 2
            });

        Assert.Equal(2, result.TotalItems);
        Assert.Equal(100000, result.TotalAmount);

        _cartRepo.Verify(r => r.AddCartItemAsync(
            It.IsAny<CartItem>()), Times.Once);
    }

    [Fact]
    public async Task AddItemAsync_ShouldRejectInsufficientStock()
    {
        var cart = CreateCart();
        var product = CreateProduct();

        product.StockQuantity = 1;

        _cartRepo.Setup(r => r.GetCartByUserIdAsync(10))
            .ReturnsAsync(cart);

        _productRepo.Setup(r => r.GetByIdAsync(5))
            .ReturnsAsync(product);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.AddItemAsync(
                10,
                new AddCartItemDto
                {
                    ProductId = 5,
                    Quantity = 2
                }));
    }

    [Fact]
    public async Task AddItemAsync_ShouldIncreaseExistingProductQuantity()
    {
        var cart = CreateCart();
        var product = CreateProduct();

        var existingItem = new CartItem
        {
            CartItemId = 1,
            CartId = 1,
            ProductId = 5,
            Quantity = 2,
            Product = product
        };

        cart.CartItems.Add(existingItem);

        _cartRepo.Setup(r => r.GetCartByUserIdAsync(10))
            .ReturnsAsync(cart);

        _productRepo.Setup(r => r.GetByIdAsync(5))
            .ReturnsAsync(product);

        _cartRepo.Setup(r => r.GetCartItemAsync(1, 5))
            .ReturnsAsync(existingItem);

        var result = await _service.AddItemAsync(
            10,
            new AddCartItemDto
            {
                ProductId = 5,
                Quantity = 3
            });

        Assert.Equal(5, existingItem.Quantity);
        Assert.Equal(5, result.TotalItems);
    }

    [Fact]
    public async Task UpdateItemAsync_ShouldUpdateQuantity()
    {
        var cart = CreateCart();
        var product = CreateProduct();

        var item = new CartItem
        {
            CartItemId = 1,
            CartId = 1,
            ProductId = 5,
            Quantity = 1,
            Product = product
        };

        cart.CartItems.Add(item);

        _cartRepo.Setup(r => r.GetCartByUserIdAsync(10))
            .ReturnsAsync(cart);

        _cartRepo.Setup(r => r.GetCartItemByIdAsync(1, 1))
            .ReturnsAsync(item);

        _productRepo.Setup(r => r.GetByIdAsync(5))
            .ReturnsAsync(product);

        var result = await _service.UpdateItemAsync(
            10,
            1,
            new UpdateCartItemDto { Quantity = 4 });

        Assert.Equal(4, item.Quantity);
        Assert.Equal(200000, result.TotalAmount);
    }

    [Fact]
    public async Task RemoveItemAsync_ShouldRemoveCartItem()
    {
        var cart = CreateCart();
        var product = CreateProduct();

        var item = new CartItem
        {
            CartItemId = 1,
            CartId = 1,
            ProductId = 5,
            Quantity = 1,
            Product = product
        };

        cart.CartItems.Add(item);

        _cartRepo.Setup(r => r.GetCartByUserIdAsync(10))
            .ReturnsAsync(cart);

        _cartRepo.Setup(r => r.GetCartItemByIdAsync(1, 1))
            .ReturnsAsync(item);

        _cartRepo.Setup(r => r.GetCartByUserIdAsync(10))
            .ReturnsAsync(() =>
            {
                cart.CartItems.Clear();
                return cart;
            });

        var result = await _service.RemoveItemAsync(10, 1);

        Assert.Empty(result.Items);

        _cartRepo.Verify(
            r => r.RemoveCartItemAsync(item), Times.Once);
    }
}
