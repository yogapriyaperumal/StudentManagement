
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.DTOs.Cart;
using StudentManagement.Services;

namespace StudentManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Customer")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private int GetCurrentUserId()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (!int.TryParse(userId, out var id))
            throw new UnauthorizedAccessException(
                "Invalid user identity.");

        return id;
    }

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var result = await _cartService.GetCartAsync(
            GetCurrentUserId());

        return Ok(result);
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem(
        AddCartItemDto dto)
    {
        var result = await _cartService.AddItemAsync(
            GetCurrentUserId(), dto);

        return Ok(result);
    }

    [HttpPut("items/{cartItemId:int}")]
    public async Task<IActionResult> UpdateItem(
        int cartItemId, UpdateCartItemDto dto)
    {
        var result = await _cartService.UpdateItemAsync(
            GetCurrentUserId(), cartItemId, dto);

        return Ok(result);
    }

    [HttpDelete("items/{cartItemId:int}")]
    public async Task<IActionResult> RemoveItem(
        int cartItemId)
    {
        var result = await _cartService.RemoveItemAsync(
            GetCurrentUserId(), cartItemId);

        return Ok(result);
    }
}
