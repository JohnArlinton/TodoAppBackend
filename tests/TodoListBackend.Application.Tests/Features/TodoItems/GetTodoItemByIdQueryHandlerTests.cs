using AutoMapper;
using FluentAssertions;
using Moq;
using TodoListBackend.Application.Features.TodoItems.Queries.GetTodoItemById;
using TodoListBackend.Application.IRepositories;
using TodoListBackend.Application.dtos;
using TodoListBackend.Domain.Entities;
using Xunit;

namespace TodoListBackend.Application.Tests.Features.TodoItems;

public class GetTodoItemByIdQueryHandlerTests
{
    private readonly Mock<ITodoRepository> _mockRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly GetTodoItemByIdQueryHandler _handler;

    public GetTodoItemByIdQueryHandlerTests()
    {
        _mockRepository = new Mock<ITodoRepository>();
        _mockMapper = new Mock<IMapper>();
        _handler = new GetTodoItemByIdQueryHandler(_mockRepository.Object, _mockMapper.Object);
    }

    [Fact]
    public async Task Handle_ValidQuery_ShouldReturnTodoItemDto()
    {
        // Arrange
        var todoId = Guid.NewGuid();
        var userId = "user123";
        var query = new GetTodoItemByIdQuery { Id = todoId, UserId = userId };

        var todoItem = new TodoItem
        {
            Id = todoId,
            Title = "Test Todo",
            Description = "Test Description",
            IsCompleted = false,
            UserId = userId,
            Priority = 2,
            CreatedAt = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(7)
        };

        var expectedDto = new TodoItemDto
        {
            Id = todoItem.Id,
            Title = todoItem.Title,
            Description = todoItem.Description,
            IsCompleted = todoItem.IsCompleted,
            Priority = todoItem.Priority,
            CreatedAt = todoItem.CreatedAt,
            DueDate = todoItem.DueDate
        };

        _mockRepository.Setup(r => r.GetByIdAsync(todoId, userId))
            .ReturnsAsync(todoItem);

        _mockMapper.Setup(m => m.Map<TodoItemDto>(todoItem))
            .Returns(expectedDto);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(todoId);
        result.Title.Should().Be(todoItem.Title);
        result.Description.Should().Be(todoItem.Description);
        result.IsCompleted.Should().Be(todoItem.IsCompleted);
        result.Priority.Should().Be(todoItem.Priority);
        result.DueDate.Should().Be(todoItem.DueDate);
        
        _mockRepository.Verify(r => r.GetByIdAsync(todoId, userId), Times.Once);
        _mockMapper.Verify(m => m.Map<TodoItemDto>(todoItem), Times.Once);
    }

    [Fact]
    public async Task Handle_TodoItemNotFound_ShouldReturnNull()
    {
        // Arrange
        var todoId = Guid.NewGuid();
        var userId = "user123";
        var query = new GetTodoItemByIdQuery { Id = todoId, UserId = userId };

        _mockRepository.Setup(r => r.GetByIdAsync(todoId, userId))
            .ReturnsAsync((TodoItem)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();
        
        _mockRepository.Verify(r => r.GetByIdAsync(todoId, userId), Times.Once);
        _mockMapper.Verify(m => m.Map<TodoItemDto>(It.IsAny<TodoItem>()), Times.Never);
    }

    [Fact]
    public async Task Handle_EmptyId_ShouldCallRepositoryWithEmptyId()
    {
        // Arrange
        var userId = "user123";
        var query = new GetTodoItemByIdQuery { Id = Guid.Empty, UserId = userId };

        _mockRepository.Setup(r => r.GetByIdAsync(Guid.Empty, userId))
            .ReturnsAsync((TodoItem)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();
        
        _mockRepository.Verify(r => r.GetByIdAsync(Guid.Empty, userId), Times.Once);
    }

    [Fact]
    public async Task Handle_EmptyUserId_ShouldCallRepositoryWithEmptyUserId()
    {
        // Arrange
        var todoId = Guid.NewGuid();
        var query = new GetTodoItemByIdQuery { Id = todoId, UserId = "" };

        _mockRepository.Setup(r => r.GetByIdAsync(todoId, ""))
            .ReturnsAsync((TodoItem)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();
        
        _mockRepository.Verify(r => r.GetByIdAsync(todoId, ""), Times.Once);
    }

    [Fact]
    public async Task Handle_RepositoryThrowsException_ShouldPropagateException()
    {
        // Arrange
        var todoId = Guid.NewGuid();
        var userId = "user123";
        var query = new GetTodoItemByIdQuery { Id = todoId, UserId = userId };

        _mockRepository.Setup(r => r.GetByIdAsync(todoId, userId))
            .ThrowsAsync(new InvalidOperationException("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _handler.Handle(query, CancellationToken.None));

        _mockRepository.Verify(r => r.GetByIdAsync(todoId, userId), Times.Once);
        _mockMapper.Verify(m => m.Map<TodoItemDto>(It.IsAny<TodoItem>()), Times.Never);
    }
}