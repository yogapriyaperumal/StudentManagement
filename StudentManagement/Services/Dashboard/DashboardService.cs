using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.DTOs.Dashboard;
using StudentManagement.Models;

namespace StudentManagement.Services.Dashboard;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    private const int LowStockThreshold = 5;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardResponseDto> GetDashboardAsync()
    {
        // Product and inventory calculations
        var totalProducts = await _context.Products.CountAsync();

        var totalStockUnits = await _context.Products
            .SumAsync(p => (int?)p.StockQuantity) ?? 0;

        var lowStockProducts = await _context.Products
            .CountAsync(p =>
                p.StockQuantity > 0 &&
                p.StockQuantity <= LowStockThreshold);

        var outOfStockProducts = await _context.Products
            .CountAsync(p => p.StockQuantity == 0);

        // Order calculations
        var totalOrders = await _context.Orders.CountAsync();

        var pendingOrders = await _context.Orders
            .CountAsync(o => o.Status == OrderStatus.Pending);

        var confirmedOrders = await _context.Orders
            .CountAsync(o => o.Status == OrderStatus.Confirmed);

        // Revenue from successful payments
        var totalRevenue = await _context.Payments
            .Where(p => p.Status == PaymentStatus.Successful)
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;

        // GROUP BY category for inventory summary
        var categoryInventory = await _context.Products
            .GroupBy(p => new
            {
                p.CategoryId,
                CategoryName = p.Category!.CategoryName
            })
            .Select(group => new CategoryInventorySummaryDto
            {
                CategoryId = group.Key.CategoryId,
                CategoryName = group.Key.CategoryName,
                ProductCount = group.Count(),
                TotalStockUnits = group.Sum(p => p.StockQuantity)
            })
            .OrderBy(c => c.CategoryName)
            .ToListAsync();

        return new DashboardResponseDto
        {
            Summary = new DashboardSummaryDto
            {
                TotalProducts = totalProducts,
                TotalStockUnits = totalStockUnits,
                LowStockProducts = lowStockProducts,
                OutOfStockProducts = outOfStockProducts,
                TotalOrders = totalOrders,
                PendingOrders = pendingOrders,
                ConfirmedOrders = confirmedOrders,
                TotalRevenue = totalRevenue
            },

            CategoryInventory = categoryInventory
        };
    }
}