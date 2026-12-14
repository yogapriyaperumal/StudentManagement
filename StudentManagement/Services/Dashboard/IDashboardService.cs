using StudentManagement.DTOs.Dashboard;

namespace StudentManagement.Services.Dashboard;

public interface IDashboardService
{
    Task<DashboardResponseDto> GetDashboardAsync();
}