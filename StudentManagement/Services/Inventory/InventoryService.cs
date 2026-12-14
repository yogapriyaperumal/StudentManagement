using StudentManagement.DTOs.Inventory;
using StudentManagement.Models;
using StudentManagement.Repositories;

namespace StudentManagement.Services.Inventory;

public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _repository;

    private const int LowStockThreshold = 5;

    public InventoryService(IInventoryRepository repository)
    {
        _repository = repository;
    }

    // Get all products with their current stock
    public async Task<List<InventoryProductResponseDto>> GetInventoryAsync()
    {
        var products = await _repository.GetAllProductsAsync();

        return products.Select(MapToInventoryResponse).ToList();
    }

    // Add or remove stock
    public async Task<InventoryProductResponseDto> AdjustStockAsync(
        int productId,
        StockAdjustmentRequestDto request)
    {
        // Validate quantity
        if (request.Quantity <= 0)
        {
            throw new ArgumentException(
                "Quantity must be greater than zero.");
        }

        // Validate transaction type
        var transactionType = request.TransactionType.Trim();

        if (transactionType != "StockIn" &&
            transactionType != "StockOut")
        {
            throw new ArgumentException(
                "Transaction type must be StockIn or StockOut.");
        }

        // Find product
        var product = await _repository.GetProductByIdAsync(productId);

        if (product == null)
        {
            throw new KeyNotFoundException("Product not found.");
        }

        // Calculate stock change
        int quantityChanged = transactionType == "StockIn"
            ? request.Quantity
            : -request.Quantity;

        int updatedStock = product.StockQuantity + quantityChanged;

        // Prevent negative stock
        if (updatedStock < 0)
        {
            throw new InvalidOperationException(
                "Insufficient stock. Stock cannot become negative.");
        }

        // Update product stock
        product.StockQuantity = updatedStock;

        // Create inventory transaction record
        var transaction = new InventoryTransaction
        {
            ProductId = product.ProductId,
            QuantityChanged = quantityChanged,
            StockAfterTransaction = updatedStock,
            TransactionType = transactionType,
            Notes = request.Notes,
            TransactionDate = DateTime.UtcNow
        };

        // Add transaction and save both changes
        await _repository.AddTransactionAsync(transaction);
        await _repository.SaveChangesAsync();

        return MapToInventoryResponse(product);
    }

    // Get transaction history for a product
    public async Task<List<InventoryTransactionResponseDto>>
        GetTransactionHistoryAsync(int productId)
    {
        var product = await _repository.GetProductByIdAsync(productId);

        if (product == null)
        {
            throw new KeyNotFoundException("Product not found.");
        }

        var transactions =
            await _repository.GetTransactionsByProductIdAsync(productId);

        return transactions.Select(t => new InventoryTransactionResponseDto
        {
            InventoryTransactionId = t.InventoryTransactionId,
            ProductId = t.ProductId,
            ProductName = t.Product.ProductName,
            QuantityChanged = t.QuantityChanged,
            StockAfterTransaction = t.StockAfterTransaction,
            TransactionType = t.TransactionType,
            Notes = t.Notes,
            TransactionDate = t.TransactionDate,
            OrderId = t.OrderId
        }).ToList();
    }

    // Map Product entity to inventory response DTO
    private static InventoryProductResponseDto MapToInventoryResponse(
        Product product)
    {
        return new InventoryProductResponseDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            CategoryName = product.Category?.CategoryName ?? string.Empty,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            IsLowStock = product.StockQuantity <= LowStockThreshold
        };
    }
}