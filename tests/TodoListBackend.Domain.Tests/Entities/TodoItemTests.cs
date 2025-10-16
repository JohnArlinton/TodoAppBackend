using FluentAssertions;
using TodoListBackend.Domain.Entities;
using Xunit;

namespace TodoListBackend.Domain.Tests;

public class TodoItemTests
{
    [Fact]
    public void TodoItem_ShouldInitializeWithDefaultValues()
    {
        // Arrange & Act
        var todoItem = new TodoItem();

        // Assert
        todoItem.Id.Should().NotBeEmpty();
        todoItem.Title.Should().Be(string.Empty);
        todoItem.Description.Should().BeNull();
        todoItem.IsCompleted.Should().BeFalse();
        todoItem.CreatedAt.Should().Be(default(DateTime));
        todoItem.UpdatedAt.Should().BeNull();
        todoItem.CompletedAt.Should().BeNull();
        todoItem.UserId.Should().Be(string.Empty);
        todoItem.Priority.Should().Be(1);
        todoItem.DueDate.Should().BeNull();
    }

    [Fact]
    public void TodoItem_ShouldSetPropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var title = "Test Todo";
        var description = "Test Description";
        var userId = "user123";
        var createdAt = DateTime.UtcNow;
        var dueDate = DateTime.UtcNow.AddDays(7);

        // Act
        var todoItem = new TodoItem
        {
            Id = id,
            Title = title,
            Description = description,
            IsCompleted = true,
            CreatedAt = createdAt,
            UpdatedAt = DateTime.UtcNow,
            CompletedAt = DateTime.UtcNow,
            UserId = userId,
            Priority = 3,
            DueDate = dueDate
        };

        // Assert
        todoItem.Id.Should().Be(id);
        todoItem.Title.Should().Be(title);
        todoItem.Description.Should().Be(description);
        todoItem.IsCompleted.Should().BeTrue();
        todoItem.CreatedAt.Should().Be(createdAt);
        todoItem.UpdatedAt.Should().NotBeNull();
        todoItem.CompletedAt.Should().NotBeNull();
        todoItem.UserId.Should().Be(userId);
        todoItem.Priority.Should().Be(3);
        todoItem.DueDate.Should().Be(dueDate);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void TodoItem_ShouldAcceptValidPriorityValues(int priority)
    {
        // Arrange & Act
        var todoItem = new TodoItem { Priority = priority };

        // Assert
        todoItem.Priority.Should().Be(priority);
    }

    [Fact]
    public void TodoItem_ShouldAllowNullDescription()
    {
        // Arrange & Act
        var todoItem = new TodoItem
        {
            Title = "Test Todo",
            Description = null
        };

        // Assert
        todoItem.Description.Should().BeNull();
    }

    [Fact]
    public void TodoItem_ShouldAllowNullDueDate()
    {
        // Arrange & Act
        var todoItem = new TodoItem
        {
            Title = "Test Todo",
            DueDate = null
        };

        // Assert
        todoItem.DueDate.Should().BeNull();
    }
}
