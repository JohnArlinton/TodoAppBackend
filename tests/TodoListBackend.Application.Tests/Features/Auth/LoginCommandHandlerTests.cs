using FluentAssertions;
using Moq;
using TodoListBackend.Application.Features.Auth.Commands.Login;
using TodoListBackend.Application.Features.Auth.Services;
using TodoListBackend.Application.dtos;
using Xunit;

namespace TodoListBackend.Application.Tests.Features.Auth;

public class LoginCommandHandlerTests
{
    private readonly Mock<IAuthService> _mockAuthService;
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _mockAuthService = new Mock<IAuthService>();
        _handler = new LoginCommandHandler(_mockAuthService.Object);
    }

    [Fact]
    public async Task Handle_ValidCredentials_ShouldReturnSuccessResponse()
    {
        var command = new LoginCommand
        {
            Email = "test@example.com",
            Password = "ValidPassword123!"
        };

        var expectedToken = "jwt-token-here";
        var expectedResponse = new AuthResponseDto
        {
            Token = expectedToken,
            RefreshToken = "refresh-token-here",
            ExpiresAt = DateTime.UtcNow.AddHours(1),
            User = new UserDto
            {
                Id = "user-id-123",
                FirstName = "Test",
                LastName = "User",
                Email = "test@example.com"
            }
        };

        _mockAuthService.Setup(s => s.LoginAsync(It.Is<LoginDto>(dto => 
                dto.Email == command.Email && dto.Password == command.Password)))
            .ReturnsAsync(expectedResponse);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedResponse);

        _mockAuthService.Verify(s => s.LoginAsync(It.Is<LoginDto>(dto => 
            dto.Email == command.Email && dto.Password == command.Password)), Times.Once);
    }

    [Fact]
    public async Task Handle_InvalidCredentials_ShouldReturnFailureResponse()
    {
        var command = new LoginCommand
        {
            Email = "test@example.com",
            Password = "WrongPassword"
        };

        var expectedResponse = new AuthResponseDto
        {
            Token = string.Empty,
            RefreshToken = string.Empty,
            ExpiresAt = DateTime.MinValue,
            User = new UserDto()
        };

        _mockAuthService.Setup(s => s.LoginAsync(It.Is<LoginDto>(dto => 
                dto.Email == command.Email && dto.Password == command.Password)))
            .ReturnsAsync(expectedResponse);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedResponse);

        _mockAuthService.Verify(s => s.LoginAsync(It.Is<LoginDto>(dto => 
            dto.Email == command.Email && dto.Password == command.Password)), Times.Once);
    }

    [Theory]
    [InlineData("", "password")]
    [InlineData("email@test.com", "")]
    [InlineData(null, "password")]
    [InlineData("email@test.com", null)]
    public async Task Handle_InvalidInput_ShouldThrowArgumentException(string email, string password)
    {
        var command = new LoginCommand
        {
            Email = email,
            Password = password
        };

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockAuthService.Verify(s => s.LoginAsync(It.IsAny<LoginDto>()), Times.Never);
    }

    [Theory]
    [InlineData("invalid-email")]
    [InlineData("@domain.com")]
    [InlineData("user@")]
    [InlineData("user.domain.com")]
    public async Task Handle_InvalidEmailFormat_ShouldThrowArgumentException(string invalidEmail)
    {
        var command = new LoginCommand
        {
            Email = invalidEmail,
            Password = "ValidPassword123!"
        };

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockAuthService.Verify(s => s.LoginAsync(It.IsAny<LoginDto>()), Times.Never);
    }

    [Fact]
    public async Task Handle_AuthServiceThrowsException_ShouldPropagateException()
    {
        var command = new LoginCommand
        {
            Email = "test@example.com",
            Password = "ValidPassword123!"
        };

        _mockAuthService.Setup(s => s.LoginAsync(It.Is<LoginDto>(dto => 
                dto.Email == command.Email && dto.Password == command.Password)))
            .ThrowsAsync(new InvalidOperationException("Authentication service error"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockAuthService.Verify(s => s.LoginAsync(It.Is<LoginDto>(dto => 
            dto.Email == command.Email && dto.Password == command.Password)), Times.Once);
    }

    [Fact]
    public async Task Handle_UserNotFound_ShouldReturnFailureResponse()
    {
        var command = new LoginCommand
        {
            Email = "nonexistent@example.com",
            Password = "ValidPassword123!"
        };

        var expectedResponse = new AuthResponseDto
        {
            Token = string.Empty,
            RefreshToken = string.Empty,
            ExpiresAt = DateTime.MinValue,
            User = new UserDto()
        };

        _mockAuthService.Setup(s => s.LoginAsync(It.Is<LoginDto>(dto => 
                dto.Email == command.Email && dto.Password == command.Password)))
            .ReturnsAsync(expectedResponse);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedResponse);

        _mockAuthService.Verify(s => s.LoginAsync(It.Is<LoginDto>(dto => 
            dto.Email == command.Email && dto.Password == command.Password)), Times.Once);
    }

    [Fact]
    public async Task Handle_EmptyEmail_ShouldThrowArgumentException()
    {
        var command = new LoginCommand
        {
            Email = "",
            Password = "ValidPassword123!"
        };

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockAuthService.Verify(s => s.LoginAsync(It.IsAny<LoginDto>()), Times.Never);
    }

    [Fact]
    public async Task Handle_EmptyPassword_ShouldThrowArgumentException()
    {
        var command = new LoginCommand
        {
            Email = "test@example.com",
            Password = ""
        };

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockAuthService.Verify(s => s.LoginAsync(It.IsAny<LoginDto>()), Times.Never);
    }
}