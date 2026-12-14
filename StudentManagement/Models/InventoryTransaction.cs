
namespace StudentManagement.Models;

public class InventoryTransaction
{
    public int InventoryTransactionId { get; set; }

    public int ProductId { get; set; }

    public int QuantityChanged { get; set; }

    public int StockAfterTransaction { get; set; }

    public string TransactionType { get; set; } = string.Empty;

    public string? Notes { get; set; }

    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    public int? OrderId { get; set; }

    public Product Product { get; set; } = null!;
}
