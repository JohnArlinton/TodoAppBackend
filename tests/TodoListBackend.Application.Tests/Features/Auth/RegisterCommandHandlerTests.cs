using FluentAssertions;
using Moq;
using TodoListBackend.Application.Features.Auth.Commands.Register;
using TodoListBackend.Application.Features.Auth.Services;
using TodoListBackend.Application.dtos;
using Xunit;

namespace TodoListBackend.Application.Tests.Features.Auth;

public class RegisterCommandHandlerTests
{
    private readonly Mock<IAuthService> _mockAuthService;
    private readonly RegisterCommandHandler _handler;

    public RegisterCommandHandlerTests()
    {
        _mockAuthService = new Mock<IAuthService>();
        _handler = new RegisterCommandHandler(_mockAuthService.Object);
    }

    [Fact]
    public async Task Handle_ValidRegistration_ShouldReturnSuccessResponse()
    {
        var command = new RegisterCommand
        {
            Email = "newuser@example.com",
            Password = "StrongPassword123!",
            FirstName = "John",
            LastName = "Doe"
        };

        var expectedResponse = new AuthResponseDto
        {
            Token = "jwt-token-here",
            RefreshToken = "refresh-token-here",
            ExpiresAt = DateTime.UtcNow.AddHours(1),
            User = new UserDto
            {
                Id = "user-id-123",
                FirstName = "John",
                LastName = "Doe",
                Email = "newuser@example.com"
            }
        };

        _mockAuthService.Setup(s => s.RegisterAsync(It.Is<RegisterDto>(dto => 
            dto.Email == command.Email && 
            dto.Password == command.Password && 
            dto.FirstName == command.FirstName && 
            dto.LastName == command.LastName)))
            .ReturnsAsync(expectedResponse);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedResponse);

        _mockAuthService.Verify(s => s.RegisterAsync(It.Is<RegisterDto>(dto => 
            dto.Email == command.Email && 
            dto.Password == command.Password && 
            dto.FirstName == command.FirstName && 
            dto.LastName == command.LastName)), Times.Once);
    }

    [Fact]
    public async Task Handle_DuplicateEmail_ShouldReturnFailureResponse()
    {
        var command = new RegisterCommand
        {
            Email = "existing@example.com",
            Password = "StrongPassword123!",
            FirstName = "John",
            LastName = "Doe"
        };

        var expectedResponse = new AuthResponseDto
        {
            Token = string.Empty,
            RefreshToken = string.Empty,
            ExpiresAt = DateTime.MinValue,
            User = new UserDto()
        };

        _mockAuthService.Setup(s => s.RegisterAsync(It.Is<RegisterDto>(dto => 
            dto.Email == command.Email && 
            dto.Password == command.Password && 
            dto.FirstName == command.FirstName && 
            dto.LastName == command.LastName)))
            .ReturnsAsync(expectedResponse);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedResponse);

        _mockAuthService.Verify(s => s.RegisterAsync(It.Is<RegisterDto>(dto => 
            dto.Email == command.Email && 
            dto.Password == command.Password && 
            dto.FirstName == command.FirstName && 
            dto.LastName == command.LastName)), Times.Once);
    }

    [Theory]
    [InlineData("", "password", "John", "Doe")]
    [InlineData("email@test.com", "", "John", "Doe")]
    [InlineData("email@test.com", "password", "", "Doe")]
    [InlineData("email@test.com", "password", "John", "")]
    [InlineData(null, "password", "John", "Doe")]
    [InlineData("email@test.com", null, "John", "Doe")]
    [InlineData("email@test.com", "password", null, "Doe")]
    [InlineData("email@test.com", "password", "John", null)]
    public async Task Handle_InvalidInput_ShouldThrowArgumentException(
        string email, string password, string firstName, string lastName)
    {
        var command = new RegisterCommand
        {
            Email = email,
            Password = password,
            FirstName = firstName,
            LastName = lastName
        };

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockAuthService.Verify(s => s.RegisterAsync(
            It.IsAny<RegisterDto>()), Times.Never);
    }

    [Theory]
    [InlineData("invalid-email")]
    [InlineData("@domain.com")]
    [InlineData("user@")]
    [InlineData("user.domain.com")]
    public async Task Handle_InvalidEmailFormat_ShouldThrowArgumentException(string invalidEmail)
    {
        var command = new RegisterCommand
        {
            Email = invalidEmail,
            Password = "StrongPassword123!",
            FirstName = "John",
            LastName = "Doe"
        };

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockAuthService.Verify(s => s.RegisterAsync(
            It.IsAny<RegisterDto>()), Times.Never);
    }

    [Theory]
    [InlineData("weak")]
    [InlineData("12345")]
    [InlineData("password")]
    public async Task Handle_WeakPassword_ShouldThrowArgumentException(string weakPassword)
    {
        var command = new RegisterCommand
        {
            Email = "test@example.com",
            Password = weakPassword,
            FirstName = "John",
            LastName = "Doe"
        };

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockAuthService.Verify(s => s.RegisterAsync(
            It.IsAny<RegisterDto>()), Times.Never);
    }

    [Fact]
    public async Task Handle_AuthServiceThrowsException_ShouldPropagateException()
    {
        var command = new RegisterCommand
        {
            Email = "test@example.com",
            Password = "StrongPassword123!",
            FirstName = "John",
            LastName = "Doe"
        };

        _mockAuthService.Setup(s => s.RegisterAsync(It.Is<RegisterDto>(dto => 
            dto.Email == command.Email && 
            dto.Password == command.Password && 
            dto.FirstName == command.FirstName && 
            dto.LastName == command.LastName)))
            .ThrowsAsync(new InvalidOperationException("Registration service error"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockAuthService.Verify(s => s.RegisterAsync(It.Is<RegisterDto>(dto => 
            dto.Email == command.Email && 
            dto.Password == command.Password && 
            dto.FirstName == command.FirstName && 
            dto.LastName == command.LastName)), Times.Once);
    }
}