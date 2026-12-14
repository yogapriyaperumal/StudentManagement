namespace StudentManagement.DTOs.Inventory;

public class StockAdjustmentRequestDto
{
    public int Quantity { get; set; }

    public string TransactionType { get; set; } = string.Empty;

    public string? Notes { get; set; }
}