using AutoMapper;
using FluentAssertions;
using TodoListBackend.Application.Mappings;
using TodoListBackend.Application.dtos;
using TodoListBackend.Domain.Entities;
using Xunit;

namespace TodoListBackend.Application.Tests.Common;

public class MappingProfileTests
{
    private readonly IMapper _mapper;

    public MappingProfileTests()
    {
        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });

        _mapper = configuration.CreateMapper();
    }

    [Fact]
    public void MappingProfile_ShouldHaveValidConfiguration()
    {
        // Act & Assert
        _mapper.ConfigurationProvider.AssertConfigurationIsValid();
    }

    [Fact]
    public void TodoItem_To_TodoItemDto_ShouldMapCorrectly()
    {
        // Arrange
        var todoItem = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = "Test Todo",
            Description = "Test Description",
            IsCompleted = true,
            Priority = 3,
            DueDate = DateTime.UtcNow.AddDays(1),
            CompletedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            UpdatedAt = DateTime.UtcNow,
            UserId = "user-123"
        };

        // Act
        var dto = _mapper.Map<TodoItemDto>(todoItem);

        // Assert
        dto.Should().NotBeNull();
        dto.Id.Should().Be(todoItem.Id);
        dto.Title.Should().Be(todoItem.Title);
        dto.Description.Should().Be(todoItem.Description);
        dto.IsCompleted.Should().Be(todoItem.IsCompleted);
        dto.Priority.Should().Be(todoItem.Priority);
        dto.DueDate.Should().Be(todoItem.DueDate);
        dto.CompletedAt.Should().Be(todoItem.CompletedAt);
        dto.CreatedAt.Should().Be(todoItem.CreatedAt);
        dto.UpdatedAt.Should().Be(todoItem.UpdatedAt);
    }

    [Fact]
    public void CreateTodoItemDto_To_TodoItem_ShouldMapCorrectly()
    {
        // Arrange
        var createDto = new CreateTodoItemDto
        {
            Title = "New Todo",
            Description = "New Description",
            Priority = 2,
            DueDate = DateTime.UtcNow.AddDays(2)
        };

        // Act
        var todoItem = _mapper.Map<TodoItem>(createDto);

        // Assert
        todoItem.Should().NotBeNull();
        todoItem.Title.Should().Be(createDto.Title);
        todoItem.Description.Should().Be(createDto.Description);
        todoItem.Priority.Should().Be(createDto.Priority);
        todoItem.DueDate.Should().Be(createDto.DueDate);
        todoItem.IsCompleted.Should().BeFalse(); // Default value
        todoItem.CompletedAt.Should().BeNull(); // Default value
    }

    [Fact]
    public void UpdateTodoItemDto_To_TodoItem_ShouldMapCorrectly()
    {
        // Arrange
        var updateDto = new UpdateTodoItemDto
        {
            Title = "Updated Todo",
            Description = "Updated Description",
            IsCompleted = true,
            Priority = 1,
            DueDate = DateTime.UtcNow.AddDays(3)
        };

        // Act
        var todoItem = _mapper.Map<TodoItem>(updateDto);

        // Assert
        todoItem.Should().NotBeNull();
        todoItem.Title.Should().Be(updateDto.Title);
        todoItem.Description.Should().Be(updateDto.Description);
        todoItem.IsCompleted.Should().Be(updateDto.IsCompleted);
        todoItem.Priority.Should().Be(updateDto.Priority);
        todoItem.DueDate.Should().Be(updateDto.DueDate);
    }

    [Fact]
    public void TodoItem_WithNullValues_ShouldMapCorrectly()
    {
        // Arrange
        var todoItem = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = "Test Todo",
            Description = null,
            IsCompleted = false,
            Priority = 2,
            DueDate = null,
            CompletedAt = null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            UserId = "user-123"
        };

        // Act
        var dto = _mapper.Map<TodoItemDto>(todoItem);

        // Assert
        dto.Should().NotBeNull();
        dto.Id.Should().Be(todoItem.Id);
        dto.Title.Should().Be(todoItem.Title);
        dto.Description.Should().BeNull();
        dto.IsCompleted.Should().BeFalse();
        dto.Priority.Should().Be(2);
        dto.DueDate.Should().BeNull();
        dto.CompletedAt.Should().BeNull();
    }

    [Fact]
    public void CreateTodoItemDto_WithNullValues_ShouldMapCorrectly()
    {
        // Arrange
        var createDto = new CreateTodoItemDto
        {
            Title = "New Todo",
            Description = null,
            Priority = 1,
            DueDate = null
        };

        // Act
        var todoItem = _mapper.Map<TodoItem>(createDto);

        // Assert
        todoItem.Should().NotBeNull();
        todoItem.Title.Should().Be(createDto.Title);
        todoItem.Description.Should().BeNull();
        todoItem.Priority.Should().Be(1);
        todoItem.DueDate.Should().BeNull();
    }

    [Fact]
    public void UpdateTodoItemDto_WithNullValues_ShouldMapCorrectly()
    {
        // Arrange
        var updateDto = new UpdateTodoItemDto
        {
            Title = "Updated Todo",
            Description = null,
            IsCompleted = false,
            Priority = 3,
            DueDate = null
        };

        // Act
        var todoItem = _mapper.Map<TodoItem>(updateDto);

        // Assert
        todoItem.Should().NotBeNull();
        todoItem.Title.Should().Be(updateDto.Title);
        todoItem.Description.Should().BeNull();
        todoItem.IsCompleted.Should().BeFalse();
        todoItem.Priority.Should().Be(3);
        todoItem.DueDate.Should().BeNull();
    }
}