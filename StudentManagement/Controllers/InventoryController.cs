using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.DTOs.Inventory;
using StudentManagement.Services.Inventory;

namespace StudentManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    // GET: api/inventory
    // Returns stock details for all products.
    [HttpGet]
    public async Task<IActionResult> GetInventory()
    {
        var inventory = await _inventoryService.GetInventoryAsync();

        return Ok(inventory);
    }

    // POST: api/inventory/{productId}/adjust
    // Adds or removes product stock.
    [HttpPost("{productId:int}/adjust")]
    public async Task<IActionResult> AdjustStock(
        int productId,
        [FromBody] StockAdjustmentRequestDto request)
    {
        try
        {
            var result = await _inventoryService.AdjustStockAsync(
                productId,
                request);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/inventory/{productId}/transactions
    // Returns stock movement history for one product.
    [HttpGet("{productId:int}/transactions")]
    public async Task<IActionResult> GetTransactionHistory(int productId)
    {
        try
        {
            var transactions =
                await _inventoryService.GetTransactionHistoryAsync(productId);

            return Ok(transactions);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}