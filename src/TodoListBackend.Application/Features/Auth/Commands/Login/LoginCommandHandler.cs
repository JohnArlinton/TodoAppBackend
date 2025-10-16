using MediatR;
using TodoListBackend.Application.Features.Auth.Services;
using TodoListBackend.Application.dtos;

namespace TodoListBackend.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IAuthService _authService;

    public LoginCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(request.Email))
            throw new ArgumentException("Email is required", nameof(request.Email));
        
        if (string.IsNullOrEmpty(request.Password))
            throw new ArgumentException("Password is required", nameof(request.Password));

        if (!IsValidEmail(request.Email))
            throw new ArgumentException("Invalid email format", nameof(request.Email));

        var loginDto = new LoginDto
        {
            Email = request.Email,
            Password = request.Password
        };

        return await _authService.LoginAsync(loginDto);
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}