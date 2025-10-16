using AutoMapper;
using FluentAssertions;
using Moq;
using TodoListBackend.Application.Features.TodoItems.Commands.UpdateTodoItem;
using TodoListBackend.Application.IRepositories;
using TodoListBackend.Application.dtos;
using TodoListBackend.Domain.Entities;
using Xunit;

namespace TodoListBackend.Application.Tests.Features.TodoItems;

public class UpdateTodoItemCommandHandlerTests
{
    private readonly Mock<ITodoRepository> _mockRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly UpdateTodoItemCommandHandler _handler;

    public UpdateTodoItemCommandHandlerTests()
    {
        _mockRepository = new Mock<ITodoRepository>();
        _mockMapper = new Mock<IMapper>();
        
        _handler = new UpdateTodoItemCommandHandler(_mockRepository.Object, _mockMapper.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ShouldUpdateTodoItem()
    {
        var command = new UpdateTodoItemCommand
        {
            Id = Guid.NewGuid(),
            Title = "Updated Todo",
            Description = "Updated Description",
            Priority = 2,
            DueDate = DateTime.UtcNow.AddDays(5),
            IsCompleted = true,
            UserId = "user123"
        };

        var existingTodoItem = new TodoItem
        {
            Id = command.Id,
            Title = "Original Todo",
            Description = "Original Description",
            Priority = 1,
            DueDate = DateTime.UtcNow.AddDays(3),
            IsCompleted = false,
            UserId = command.UserId,
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            UpdatedAt = DateTime.UtcNow.AddDays(-1)
        };

        var updatedTodoItem = new TodoItem
        {
            Id = command.Id,
            Title = command.Title,
            Description = command.Description,
            Priority = command.Priority,
            DueDate = command.DueDate,
            IsCompleted = command.IsCompleted,
            UserId = command.UserId,
            CreatedAt = existingTodoItem.CreatedAt,
            UpdatedAt = DateTime.UtcNow,
            CompletedAt = command.IsCompleted ? DateTime.UtcNow : null
        };

        var expectedDto = new TodoItemDto
        {
            Id = updatedTodoItem.Id,
            Title = updatedTodoItem.Title,
            Description = updatedTodoItem.Description,
            Priority = updatedTodoItem.Priority,
            DueDate = updatedTodoItem.DueDate,
            IsCompleted = updatedTodoItem.IsCompleted,
            CreatedAt = updatedTodoItem.CreatedAt,
            UpdatedAt = updatedTodoItem.UpdatedAt,
            CompletedAt = updatedTodoItem.CompletedAt
        };

        _mockRepository.Setup(r => r.GetByIdAsync(command.Id, command.UserId))
            .ReturnsAsync(existingTodoItem);

        _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<TodoItem>()))
            .ReturnsAsync(updatedTodoItem);

        _mockMapper.Setup(m => m.Map<TodoItemDto>(updatedTodoItem))
            .Returns(expectedDto);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedDto);

        _mockRepository.Verify(r => r.GetByIdAsync(command.Id, command.UserId), Times.Once);
        _mockRepository.Verify(r => r.UpdateAsync(It.Is<TodoItem>(t => 
            t.Id == command.Id &&
            t.Title == command.Title &&
            t.Description == command.Description &&
            t.Priority == command.Priority &&
            t.DueDate == command.DueDate &&
            t.IsCompleted == command.IsCompleted)), Times.Once);
    }

    [Fact]
    public async Task Handle_TodoItemNotFound_ShouldThrowKeyNotFoundException()
    {
        var command = new UpdateTodoItemCommand
        {
            Id = Guid.NewGuid(),
            UserId = "user123"
        };

        _mockRepository.Setup(r => r.GetByIdAsync(command.Id, command.UserId))
            .ReturnsAsync((TodoItem?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockRepository.Verify(r => r.GetByIdAsync(command.Id, command.UserId), Times.Once);
        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<TodoItem>()), Times.Never);
    }

    [Fact]
    public async Task Handle_UnauthorizedUser_ShouldThrowUnauthorizedAccessException()
    {
        var command = new UpdateTodoItemCommand
        {
            Id = Guid.NewGuid(),
            Title = "Updated Todo",
            UserId = "user123"
        };

        var existingTodoItem = new TodoItem
        {
            Id = command.Id,
            Title = "Original Todo",
            UserId = "different-user",
            CreatedAt = DateTime.UtcNow.AddDays(-1)
        };

        _mockRepository.Setup(r => r.GetByIdAsync(command.Id, command.UserId))
            .ReturnsAsync(existingTodoItem);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockRepository.Verify(r => r.GetByIdAsync(command.Id, command.UserId), Times.Once);
        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<TodoItem>()), Times.Never);
    }

    [Fact]
    public async Task Handle_CompletionStatusChange_ShouldUpdateCompletedAt()
    {
        var command = new UpdateTodoItemCommand
        {
            Id = Guid.NewGuid(),
            Title = "Todo Item",
            IsCompleted = true,
            UserId = "user123"
        };

        var existingTodoItem = new TodoItem
        {
            Id = command.Id,
            Title = "Todo Item",
            IsCompleted = false,
            UserId = command.UserId,
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            CompletedAt = null
        };

        _mockRepository.Setup(r => r.GetByIdAsync(command.Id, command.UserId))
            .ReturnsAsync(existingTodoItem);

        _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<TodoItem>()))
            .ReturnsAsync((TodoItem item) => item);

        var result = await _handler.Handle(command, CancellationToken.None);

        _mockRepository.Verify(r => r.UpdateAsync(It.Is<TodoItem>(t => 
            t.IsCompleted == true && 
            t.CompletedAt.HasValue)), Times.Once);
    }
}