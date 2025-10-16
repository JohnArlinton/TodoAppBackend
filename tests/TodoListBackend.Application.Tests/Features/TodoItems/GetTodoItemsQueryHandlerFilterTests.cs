using AutoMapper;
using FluentAssertions;
using Moq;
using TodoListBackend.Application.Features.TodoItems.Queries.GetTodoItems;
using TodoListBackend.Application.IRepositories;
using TodoListBackend.Application.dtos;
using TodoListBackend.Domain.Entities;
using Xunit;

namespace TodoListBackend.Application.Tests.Features.TodoItems;

public class GetTodoItemsQueryHandlerFilterTests
{
    private readonly Mock<ITodoRepository> _mockRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly GetTodoItemsQueryHandler _handler;

    public GetTodoItemsQueryHandlerFilterTests()
    {
        _mockRepository = new Mock<ITodoRepository>();
        _mockMapper = new Mock<IMapper>();
        _handler = new GetTodoItemsQueryHandler(_mockRepository.Object, _mockMapper.Object);
    }

    [Fact]
    public async Task Handle_WithIsCompletedFilter_ShouldPassFilterToRepository()
    {
        // Arrange
        var userId = "user123";
        var isCompleted = true;
        var query = new GetTodoItemsQuery 
        { 
            UserId = userId, 
            IsCompleted = isCompleted 
        };

        var todoItems = new List<TodoItem>
        {
            new TodoItem
            {
                Id = Guid.NewGuid(),
                Title = "Completed Todo",
                IsCompleted = true,
                UserId = userId,
                Priority = 1,
                CreatedAt = DateTime.UtcNow
            }
        };

        var expectedDtos = new List<TodoItemDto>
        {
            new TodoItemDto
            {
                Id = todoItems[0].Id,
                Title = todoItems[0].Title,
                IsCompleted = todoItems[0].IsCompleted,
                Priority = todoItems[0].Priority,
                CreatedAt = todoItems[0].CreatedAt
            }
        };

        _mockRepository.Setup(r => r.GetAllAsync(userId, isCompleted, null))
            .ReturnsAsync(todoItems);

        _mockMapper.Setup(m => m.Map<List<TodoItemDto>>(todoItems))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result[0].IsCompleted.Should().BeTrue();
        
        _mockRepository.Verify(r => r.GetAllAsync(userId, isCompleted, null), Times.Once);
        _mockMapper.Verify(m => m.Map<List<TodoItemDto>>(todoItems), Times.Once);
    }

    [Fact]
    public async Task Handle_WithPriorityFilter_ShouldPassFilterToRepository()
    {
        // Arrange
        var userId = "user123";
        var priority = 3;
        var query = new GetTodoItemsQuery 
        { 
            UserId = userId, 
            Priority = priority 
        };

        var todoItems = new List<TodoItem>
        {
            new TodoItem
            {
                Id = Guid.NewGuid(),
                Title = "High Priority Todo",
                IsCompleted = false,
                UserId = userId,
                Priority = priority,
                CreatedAt = DateTime.UtcNow
            }
        };

        var expectedDtos = new List<TodoItemDto>
        {
            new TodoItemDto
            {
                Id = todoItems[0].Id,
                Title = todoItems[0].Title,
                IsCompleted = todoItems[0].IsCompleted,
                Priority = todoItems[0].Priority,
                CreatedAt = todoItems[0].CreatedAt
            }
        };

        _mockRepository.Setup(r => r.GetAllAsync(userId, null, priority))
            .ReturnsAsync(todoItems);

        _mockMapper.Setup(m => m.Map<List<TodoItemDto>>(todoItems))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result[0].Priority.Should().Be(priority);
        
        _mockRepository.Verify(r => r.GetAllAsync(userId, null, priority), Times.Once);
        _mockMapper.Verify(m => m.Map<List<TodoItemDto>>(todoItems), Times.Once);
    }

    [Fact]
    public async Task Handle_WithBothFilters_ShouldPassBothFiltersToRepository()
    {
        // Arrange
        var userId = "user123";
        var isCompleted = false;
        var priority = 2;
        var query = new GetTodoItemsQuery 
        { 
            UserId = userId, 
            IsCompleted = isCompleted,
            Priority = priority 
        };

        var todoItems = new List<TodoItem>
        {
            new TodoItem
            {
                Id = Guid.NewGuid(),
                Title = "Filtered Todo",
                IsCompleted = false,
                UserId = userId,
                Priority = priority,
                CreatedAt = DateTime.UtcNow
            }
        };

        var expectedDtos = new List<TodoItemDto>
        {
            new TodoItemDto
            {
                Id = todoItems[0].Id,
                Title = todoItems[0].Title,
                IsCompleted = todoItems[0].IsCompleted,
                Priority = todoItems[0].Priority,
                CreatedAt = todoItems[0].CreatedAt
            }
        };

        _mockRepository.Setup(r => r.GetAllAsync(userId, isCompleted, priority))
            .ReturnsAsync(todoItems);

        _mockMapper.Setup(m => m.Map<List<TodoItemDto>>(todoItems))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result[0].IsCompleted.Should().BeFalse();
        result[0].Priority.Should().Be(priority);
        
        _mockRepository.Verify(r => r.GetAllAsync(userId, isCompleted, priority), Times.Once);
        _mockMapper.Verify(m => m.Map<List<TodoItemDto>>(todoItems), Times.Once);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Handle_WithIsCompletedVariations_ShouldHandleBothValues(bool isCompleted)
    {
        // Arrange
        var userId = "user123";
        var query = new GetTodoItemsQuery 
        { 
            UserId = userId, 
            IsCompleted = isCompleted 
        };

        var todoItems = new List<TodoItem>();
        var expectedDtos = new List<TodoItemDto>();

        _mockRepository.Setup(r => r.GetAllAsync(userId, isCompleted, null))
            .ReturnsAsync(todoItems);

        _mockMapper.Setup(m => m.Map<List<TodoItemDto>>(todoItems))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
        
        _mockRepository.Verify(r => r.GetAllAsync(userId, isCompleted, null), Times.Once);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(5)]
    public async Task Handle_WithDifferentPriorities_ShouldPassCorrectPriority(int priority)
    {
        // Arrange
        var userId = "user123";
        var query = new GetTodoItemsQuery 
        { 
            UserId = userId, 
            Priority = priority 
        };

        var todoItems = new List<TodoItem>();
        var expectedDtos = new List<TodoItemDto>();

        _mockRepository.Setup(r => r.GetAllAsync(userId, null, priority))
            .ReturnsAsync(todoItems);

        _mockMapper.Setup(m => m.Map<List<TodoItemDto>>(todoItems))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        
        _mockRepository.Verify(r => r.GetAllAsync(userId, null, priority), Times.Once);
    }
}