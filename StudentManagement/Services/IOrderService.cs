using StudentManagement.DTOs.Orders;

namespace StudentManagement.Services.Orders;

public interface IOrderService
{
	Task<OrderResponseDto> CreateOrderAsync(
		int userId,
		CreateOrderDto dto);

	Task<OrderResponseDto?> GetOrderByIdAsync(
		int orderId,
		int userId);

	Task<List<OrderResponseDto>> GetOrderHistoryAsync(
		int userId);

	Task<bool> CancelOrderAsync(
		int orderId,
		int userId);
}