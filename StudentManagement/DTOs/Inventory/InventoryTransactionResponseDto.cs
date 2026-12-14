namespace StudentManagement.DTOs.Inventory;

public class InventoryTransactionResponseDto
{
    public int InventoryTransactionId { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int QuantityChanged { get; set; }

    public int StockAfterTransaction { get; set; }

    public string TransactionType { get; set; } = string.Empty;

    public string? Notes { get; set; }

    public DateTime TransactionDate { get; set; }

    public int? OrderId { get; set; }
}