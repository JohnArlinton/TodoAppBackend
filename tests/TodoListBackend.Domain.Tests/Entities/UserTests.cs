using FluentAssertions;
using TodoListBackend.Domain.Entities;
using Xunit;

namespace TodoListBackend.Domain.Tests.Entities;

public class UserTests
{
    [Fact]
    public void User_ShouldInitializeWithDefaultValues()
    {
        // Arrange & Act
        var user = new User();

        // Assert
        user.Id.Should().NotBeNullOrEmpty();
        user.FirstName.Should().Be(string.Empty);
        user.LastName.Should().Be(string.Empty);
        user.CreatedAt.Should().Be(default(DateTime));
        user.LastLoginAt.Should().BeNull();
        user.TodoItems.Should().NotBeNull();
        user.TodoItems.Should().BeEmpty();
    }

    [Fact]
    public void User_ShouldSetPropertiesCorrectly()
    {
        // Arrange
        var firstName = "John";
        var lastName = "Doe";
        var email = "john.doe@example.com";
        var userName = "johndoe";
        var createdAt = DateTime.UtcNow;
        var lastLoginAt = DateTime.UtcNow;

        // Act
        var user = new User
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            UserName = userName,
            CreatedAt = createdAt,
            LastLoginAt = lastLoginAt
        };

        // Assert
        user.FirstName.Should().Be(firstName);
        user.LastName.Should().Be(lastName);
        user.Email.Should().Be(email);
        user.UserName.Should().Be(userName);
        user.CreatedAt.Should().Be(createdAt);
        user.LastLoginAt.Should().Be(lastLoginAt);
    }

    [Fact]
    public void User_ShouldAllowNullLastLoginAt()
    {
        // Arrange & Act
        var user = new User
        {
            FirstName = "John",
            LastName = "Doe",
            LastLoginAt = null
        };

        // Assert
        user.LastLoginAt.Should().BeNull();
    }

    [Fact]
    public void User_ShouldInitializeTodoItemsCollection()
    {
        // Arrange & Act
        var user = new User();

        // Assert
        user.TodoItems.Should().NotBeNull();
        user.TodoItems.Should().BeOfType<List<TodoItem>>();
    }

    [Fact]
    public void User_ShouldAllowAddingTodoItems()
    {
        // Arrange
        var user = new User();
        var todoItem = new TodoItem
        {
            Title = "Test Todo",
            UserId = "user123"
        };

        // Act
        user.TodoItems.Add(todoItem);

        // Assert
        user.TodoItems.Should().HaveCount(1);
        user.TodoItems.First().Should().Be(todoItem);
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("John", "")]
    [InlineData("", "Doe")]
    [InlineData("John", "Doe")]
    public void User_ShouldAcceptVariousNameCombinations(string firstName, string lastName)
    {
        // Arrange & Act
        var user = new User
        {
            FirstName = firstName,
            LastName = lastName
        };

        // Assert
        user.FirstName.Should().Be(firstName);
        user.LastName.Should().Be(lastName);
    }
}