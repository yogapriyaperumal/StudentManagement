using StudentManagement.DTOs.Auth;

namespace StudentManagement.Services;

public interface IAuthService
{
    Task<RegisterResponseDto> RegisterAsync(RegisterDto dto);
}