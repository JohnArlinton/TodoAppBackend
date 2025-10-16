using TodoListBackend.Application.dtos;

namespace TodoListBackend.Application.Features.Auth.Services;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
    Task<string> GenerateJwtTokenAsync(string userId, string email);
}
