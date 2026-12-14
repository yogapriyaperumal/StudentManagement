namespace StudentManagement.DTOs.Dashboard;

public class CategoryInventorySummaryDto
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public int ProductCount { get; set; }

    public int TotalStockUnits { get; set; }
}