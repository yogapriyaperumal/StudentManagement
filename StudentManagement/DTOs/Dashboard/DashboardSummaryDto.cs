namespace StudentManagement.DTOs.Dashboard;

public class DashboardSummaryDto
{
    public int TotalProducts { get; set; }

    public int TotalStockUnits { get; set; }

    public int LowStockProducts { get; set; }

    public int OutOfStockProducts { get; set; }

    public int TotalOrders { get; set; }

    public int PendingOrders { get; set; }

    public int ConfirmedOrders { get; set; }

    public decimal TotalRevenue { get; set; }
}