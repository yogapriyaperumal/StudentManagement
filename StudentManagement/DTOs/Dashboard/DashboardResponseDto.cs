namespace StudentManagement.DTOs.Dashboard;

public class DashboardResponseDto
{
    public DashboardSummaryDto Summary { get; set; } = new();

    public List<CategoryInventorySummaryDto> CategoryInventory { get; set; } = [];
}