using StudentManagement.DTOs.Inventory;

namespace StudentManagement.Services.Inventory;

public interface IInventoryService
{
	Task<List<InventoryProductResponseDto>> GetInventoryAsync();

	Task<InventoryProductResponseDto> AdjustStockAsync(
		int productId,
		StockAdjustmentRequestDto request);

	Task<List<InventoryTransactionResponseDto>> GetTransactionHistoryAsync(
		int productId);
}