using StudentManagement.Models;

namespace StudentManagement.Repositories;

public interface IOrderRepository
{
    Task AddAsync(Order order);

    Task<Order?> GetByIdAsync(int orderId);

    Task<List<Order>> GetByUserIdAsync(int userId);

    Task SaveChangesAsync();
}