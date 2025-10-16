using MediatR;
using System.Linq;
using TodoListBackend.Application.Features.Auth.Services;
using TodoListBackend.Application.dtos;

namespace TodoListBackend.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    private readonly IAuthService _authService;

    public RegisterCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(request.Email))
            throw new ArgumentException("Email is required", nameof(request.Email));
        
        if (string.IsNullOrEmpty(request.Password))
            throw new ArgumentException("Password is required", nameof(request.Password));
        
        if (string.IsNullOrEmpty(request.FirstName))
            throw new ArgumentException("First name is required", nameof(request.FirstName));
        
        if (string.IsNullOrEmpty(request.LastName))
            throw new ArgumentException("Last name is required", nameof(request.LastName));

        if (!IsValidEmail(request.Email))
            throw new ArgumentException("Invalid email format", nameof(request.Email));

        if (!IsValidPassword(request.Password))
            throw new ArgumentException("Password does not meet requirements", nameof(request.Password));

        var registerDto = new RegisterDto
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Password = request.Password
        };

        return await _authService.RegisterAsync(registerDto);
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

    private static bool IsValidPassword(string password)
    {
        if (password.Length < 6)
            return false;

        var weakPasswords = new[] { "password", "123456", "12345678", "qwerty", "abc123" };
        if (weakPasswords.Contains(password.ToLower()))
            return false;

        if (password.All(char.IsDigit))
            return false;

        return true;
    }
}