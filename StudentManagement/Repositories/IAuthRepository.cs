using StudentManagement.Models;

namespace StudentManagement.Repositories;

public interface IAuthRepository
{
    Task<bool> EmailExistsAsync(string email);

    Task AddAsync(User user);

    Task<User?> GetByEmailAsync(string email);
}