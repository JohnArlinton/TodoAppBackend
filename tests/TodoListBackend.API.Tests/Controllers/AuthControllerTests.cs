using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoListBackend.API.Controllers;
using TodoListBackend.Application.Features.Auth.Commands.Login;
using TodoListBackend.Application.Features.Auth.Commands.Register;
using TodoListBackend.API.Common;
using TodoListBackend.Application.dtos;
using Xunit;

namespace TodoListBackend.API.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IMediator> _mockMediator;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _mockMediator = new Mock<IMediator>();
        _controller = new AuthController(_mockMediator.Object);
    }

    [Fact]
    public async Task Login_ValidCredentials_ShouldReturnOkWithToken()
    {
        // Arrange
        var loginDto = new LoginDto
        {
            Email = "test@example.com",
            Password = "ValidPassword123!"
        };

        var authResponse = new AuthResponseDto
        {
            Token = "jwt-token-here",
            RefreshToken = "refresh-token-here",
            ExpiresAt = DateTime.UtcNow.AddHours(24),
            User = new UserDto
            {
                Id = "user-123",
                FirstName = "Test",
                LastName = "User",
                Email = "test@example.com"
            }
        };

        _mockMediator.Setup(m => m.Send(It.Is<LoginCommand>(c => 
            c.Email == loginDto.Email && 
            c.Password == loginDto.Password), It.IsAny<CancellationToken>()))
            .ReturnsAsync(authResponse);

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var apiResponse = okResult!.Value as ApiResponse<AuthResponseDto>;
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().BeEquivalentTo(authResponse);

        _mockMediator.Verify(m => m.Send(It.Is<LoginCommand>(c => 
            c.Email == loginDto.Email && 
            c.Password == loginDto.Password), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Login_InvalidCredentials_ShouldReturnOkWithFailureResponse()
    {
        // Arrange
        var loginDto = new LoginDto
        {
            Email = "test@example.com",
            Password = "WrongPassword"
        };

        _mockMediator.Setup(m => m.Send(It.Is<LoginCommand>(c => 
            c.Email == loginDto.Email && 
            c.Password == loginDto.Password), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new UnauthorizedAccessException("Invalid email or password"));

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        result.Result.Should().BeOfType<UnauthorizedObjectResult>();
        var unauthorizedResult = result.Result as UnauthorizedObjectResult;
        var apiResponse = unauthorizedResult!.Value as ApiResponse<AuthResponseDto>;
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeFalse();
        apiResponse.Message.Should().Be("Invalid email or password");

        _mockMediator.Verify(m => m.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Login_InvalidModelState_ShouldReturnBadRequest()
    {
        // Arrange
        _controller.ModelState.AddModelError("Email", "Email is required");
        var loginDto = new LoginDto();

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
        _mockMediator.Verify(m => m.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_ValidData_ShouldReturnOkWithSuccessResponse()
    {
        // Arrange
        var registerDto = new RegisterDto
        {
            Email = "newuser@example.com",
            Password = "StrongPassword123!",
            FirstName = "John",
            LastName = "Doe"
        };

        var authResponse = new AuthResponseDto
        {
            Token = "jwt-token-here",
            RefreshToken = "refresh-token-here",
            ExpiresAt = DateTime.UtcNow.AddHours(24),
            User = new UserDto
            {
                Id = "new-user-123",
                FirstName = "John",
                LastName = "Doe",
                Email = "newuser@example.com"
            }
        };

        _mockMediator.Setup(m => m.Send(It.Is<RegisterCommand>(c => 
            c.Email == registerDto.Email && 
            c.Password == registerDto.Password && 
            c.FirstName == registerDto.FirstName && 
            c.LastName == registerDto.LastName), It.IsAny<CancellationToken>()))
            .ReturnsAsync(authResponse);

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var apiResponse = okResult!.Value as ApiResponse<AuthResponseDto>;
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().BeEquivalentTo(authResponse);

        _mockMediator.Verify(m => m.Send(It.Is<RegisterCommand>(c => 
            c.Email == registerDto.Email && 
            c.Password == registerDto.Password && 
            c.FirstName == registerDto.FirstName && 
            c.LastName == registerDto.LastName), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Register_DuplicateEmail_ShouldReturnOkWithFailureResponse()
    {
        // Arrange
        var registerDto = new RegisterDto
        {
            Email = "existing@example.com",
            Password = "StrongPassword123!",
            FirstName = "John",
            LastName = "Doe"
        };

        _mockMediator.Setup(m => m.Send(It.Is<RegisterCommand>(c => 
            c.Email == registerDto.Email && 
            c.Password == registerDto.Password && 
            c.FirstName == registerDto.FirstName && 
            c.LastName == registerDto.LastName), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("User with this email already exists"));

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result.Result as BadRequestObjectResult;
        var apiResponse = badRequestResult!.Value as ApiResponse<AuthResponseDto>;
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeFalse();
        apiResponse.Message.Should().Be("User with this email already exists");

        _mockMediator.Verify(m => m.Send(It.IsAny<RegisterCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Register_InvalidModelState_ShouldReturnBadRequest()
    {
        // Arrange
        _controller.ModelState.AddModelError("Email", "Email is required");
        _controller.ModelState.AddModelError("Password", "Password is required");
        var registerDto = new RegisterDto();

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
        _mockMediator.Verify(m => m.Send(It.IsAny<RegisterCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Login_WithNullDto_ShouldReturnBadRequest()
    {
        // Act
        var result = await _controller.Login(null!);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
        _mockMediator.Verify(m => m.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_WithNullDto_ShouldReturnBadRequest()
    {
        // Act
        var result = await _controller.Register(null!);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
        _mockMediator.Verify(m => m.Send(It.IsAny<RegisterCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Login_WithEmptyEmail_ShouldStillCallMediator()
    {
        // Arrange
        var loginDto = new LoginDto
        {
            Email = "",
            Password = "password"
        };

        _mockMediator.Setup(m => m.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new UnauthorizedAccessException("Invalid email or password"));

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        result.Result.Should().BeOfType<UnauthorizedObjectResult>();
        _mockMediator.Verify(m => m.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Register_WithEmptyFields_ShouldStillCallMediator()
    {
        // Arrange
        var registerDto = new RegisterDto
        {
            Email = "",
            Password = "",
            FirstName = "",
            LastName = ""
        };

        _mockMediator.Setup(m => m.Send(It.IsAny<RegisterCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Invalid input"));

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
        _mockMediator.Verify(m => m.Send(It.IsAny<RegisterCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}