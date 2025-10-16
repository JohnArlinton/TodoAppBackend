using AutoMapper;
using FluentAssertions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using TodoListBackend.Application.Features.Auth.Services;
using TodoListBackend.Application.dtos;
using TodoListBackend.Domain.Entities;
using Xunit;

namespace TodoListBackend.Application.Tests.Services;

public class FakeUserManager : UserManager<User>
{
    public FakeUserManager()
        : base(new Mock<IUserStore<User>>().Object,
              new Mock<IOptions<IdentityOptions>>().Object,
              new Mock<IPasswordHasher<User>>().Object,
              new IUserValidator<User>[0],
              new IPasswordValidator<User>[0],
              new Mock<ILookupNormalizer>().Object,
              new Mock<IdentityErrorDescriber>().Object,
              new Mock<IServiceProvider>().Object,
              new Mock<ILogger<UserManager<User>>>().Object)
    { }

    public override Task<User?> FindByEmailAsync(string email)
    {
        return Task.FromResult(FindByEmailResult);
    }

    public override Task<IdentityResult> CreateAsync(User user, string password)
    {
        return Task.FromResult(CreateAsyncResult);
    }

    public override Task<IdentityResult> UpdateAsync(User user)
    {
        return Task.FromResult(IdentityResult.Success);
    }

    public User? FindByEmailResult { get; set; }
    public IdentityResult CreateAsyncResult { get; set; } = IdentityResult.Success;
}

public class FakeSignInManager : SignInManager<User>
{
    public FakeSignInManager()
        : base(new FakeUserManager(),
              new Mock<IHttpContextAccessor>().Object,
              new Mock<IUserClaimsPrincipalFactory<User>>().Object,
              new Mock<IOptions<IdentityOptions>>().Object,
              new Mock<ILogger<SignInManager<User>>>().Object,
              new Mock<IAuthenticationSchemeProvider>().Object)
    { }

    public override Task<SignInResult> CheckPasswordSignInAsync(User user, string password, bool lockoutOnFailure)
    {
        return Task.FromResult(CheckPasswordSignInAsyncResult);
    }

    public SignInResult CheckPasswordSignInAsyncResult { get; set; } = SignInResult.Success;
}

public class AuthServiceTests
{
    private readonly FakeUserManager _fakeUserManager;
    private readonly FakeSignInManager _fakeSignInManager;
    private readonly Mock<IConfiguration> _mockConfiguration;
    private readonly Mock<IMapper> _mockMapper;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _fakeUserManager = new FakeUserManager();
        _fakeSignInManager = new FakeSignInManager();
        _mockConfiguration = new Mock<IConfiguration>();
        _mockMapper = new Mock<IMapper>();

        // Setup JWT configuration
        var jwtSection = new Mock<IConfigurationSection>();
        jwtSection.Setup(x => x["SecretKey"]).Returns("super-secret-key-that-is-long-enough-for-jwt-signing-minimum-256-bits");
        jwtSection.Setup(x => x["Issuer"]).Returns("TodoListApp");
        jwtSection.Setup(x => x["Audience"]).Returns("TodoListUsers");
        jwtSection.Setup(x => x["ExpiryInHours"]).Returns("24");
        
        _mockConfiguration.Setup(c => c.GetSection("JwtSettings")).Returns(jwtSection.Object);

        _authService = new AuthService(
            _fakeUserManager,
            _fakeSignInManager,
            _mockConfiguration.Object,
            _mockMapper.Object);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ShouldReturnAuthResponseDto()
    {
        // Arrange
        var email = "test@example.com";
        var password = "ValidPassword123!";
        var user = new User
        {
            Id = "user-123",
            Email = email,
            UserName = email,
            FirstName = "John",
            LastName = "Doe"
        };

        var userDto = new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName
        };

        _fakeUserManager.FindByEmailResult = user;
        _fakeSignInManager.CheckPasswordSignInAsyncResult = SignInResult.Success;

        _mockMapper.Setup(m => m.Map<UserDto>(user))
            .Returns(userDto);

        // Act
        var loginDto = new LoginDto { Email = email, Password = password };
        var result = await _authService.LoginAsync(loginDto);

        // Assert
        result.Should().NotBeNull();
        result.Token.Should().NotBeNullOrEmpty();
        result.ExpiresAt.Should().BeAfter(DateTime.UtcNow);
        result.User.Should().BeEquivalentTo(userDto);
    }

    [Fact]
    public async Task LoginAsync_UserNotFound_ShouldThrowUnauthorizedAccessException()
    {
        // Arrange
        var email = "nonexistent@example.com";
        var password = "password";

        _fakeUserManager.FindByEmailResult = null;

        // Act & Assert
        var loginDto = new LoginDto { Email = email, Password = password };
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _authService.LoginAsync(loginDto));
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ShouldThrowUnauthorizedAccessException()
    {
        // Arrange
        var email = "test@example.com";
        var password = "WrongPassword";
        var user = new User
        {
            Id = "user-123",
            Email = email,
            UserName = email
        };

        _fakeUserManager.FindByEmailResult = user;
        _fakeSignInManager.CheckPasswordSignInAsyncResult = SignInResult.Failed;

        // Act & Assert
        var loginDto = new LoginDto { Email = email, Password = password };
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _authService.LoginAsync(loginDto));
    }

    [Fact]
    public async Task RegisterAsync_ValidData_ShouldReturnAuthResponseDto()
    {
        // Arrange
        var email = "newuser@example.com";
        var password = "StrongPassword123!";
        var firstName = "John";
        var lastName = "Doe";

        var userDto = new UserDto
        {
            Id = "new-user-id",
            Email = email,
            FirstName = firstName,
            LastName = lastName
        };

        _fakeUserManager.FindByEmailResult = null;
        _fakeUserManager.CreateAsyncResult = IdentityResult.Success;

        _mockMapper.Setup(m => m.Map<UserDto>(It.IsAny<User>()))
            .Returns(userDto);

        // Act
        var registerDto = new RegisterDto { Email = email, Password = password, FirstName = firstName, LastName = lastName };
        var result = await _authService.RegisterAsync(registerDto);

        // Assert
        result.Should().NotBeNull();
        result.Token.Should().NotBeNullOrEmpty();
        result.ExpiresAt.Should().BeAfter(DateTime.UtcNow);
        result.User.Should().BeEquivalentTo(userDto);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var email = "existing@example.com";
        var password = "StrongPassword123!";
        var firstName = "John";
        var lastName = "Doe";

        var existingUser = new User { Email = email };

        _fakeUserManager.FindByEmailResult = existingUser;

        // Act & Assert
        var registerDto = new RegisterDto { Email = email, Password = password, FirstName = firstName, LastName = lastName };
        await Assert.ThrowsAsync<InvalidOperationException>(() => _authService.RegisterAsync(registerDto));
    }

    [Fact]
    public async Task RegisterAsync_CreateUserFails_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var email = "newuser@example.com";
        var password = "StrongPassword123!";
        var firstName = "John";
        var lastName = "Doe";

        var identityErrors = new[]
        {
            new IdentityError { Code = "PasswordTooWeak", Description = "Password is too weak" }
        };

        _fakeUserManager.FindByEmailResult = null;
        _fakeUserManager.CreateAsyncResult = IdentityResult.Failed(identityErrors);

        // Act & Assert
        var registerDto = new RegisterDto { Email = email, Password = password, FirstName = firstName, LastName = lastName };
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _authService.RegisterAsync(registerDto));
        
        exception.Message.Should().Contain("Password is too weak");
    }
}