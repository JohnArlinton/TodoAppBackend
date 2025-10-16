using FluentAssertions;
using Moq;
using TodoListBackend.Application.Features.TodoItems.Commands.DeleteTodoItem;
using TodoListBackend.Application.IRepositories;
using TodoListBackend.Domain.Entities;
using Xunit;

namespace TodoListBackend.Application.Tests.Features.TodoItems;

public class DeleteTodoItemCommandHandlerTests
{
    private readonly Mock<ITodoRepository> _mockRepository;
    private readonly DeleteTodoItemCommandHandler _handler;

    public DeleteTodoItemCommandHandlerTests()
    {
        _mockRepository = new Mock<ITodoRepository>();
        _handler = new DeleteTodoItemCommandHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ShouldDeleteTodoItem()
    {
        var command = new DeleteTodoItemCommand
        {
            Id = Guid.NewGuid(),
            UserId = "user123"
        };

        var existingTodoItem = new TodoItem
        {
            Id = command.Id,
            Title = "Test Todo",
            UserId = command.UserId,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };

        _mockRepository.Setup(r => r.GetByIdAsync(command.Id, command.UserId))
            .ReturnsAsync(existingTodoItem);

        _mockRepository.Setup(r => r.DeleteAsync(command.Id))
            .ReturnsAsync(true);

        await _handler.Handle(command, CancellationToken.None);

        _mockRepository.Verify(r => r.GetByIdAsync(command.Id, command.UserId), Times.Once);
        _mockRepository.Verify(r => r.DeleteAsync(command.Id), Times.Once);
    }

    [Fact]
    public async Task Handle_TodoItemNotFound_ShouldThrowKeyNotFoundException()
    {
        var command = new DeleteTodoItemCommand
        {
            Id = Guid.NewGuid(),
            UserId = "user123"
        };

        _mockRepository.Setup(r => r.GetByIdAsync(command.Id, command.UserId))
            .ReturnsAsync((TodoItem?)null);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().BeFalse();
        _mockRepository.Verify(r => r.GetByIdAsync(command.Id, command.UserId), Times.Once);
        _mockRepository.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task Handle_UnauthorizedUser_ShouldThrowUnauthorizedAccessException()
    {
        var command = new DeleteTodoItemCommand
        {
            Id = Guid.NewGuid(),
            UserId = "user123"
        };

        var existingTodoItem = new TodoItem
        {
            Id = command.Id,
            Title = "Test Todo",
            UserId = "different-user",
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };

        _mockRepository.Setup(r => r.GetByIdAsync(command.Id, command.UserId))
            .ReturnsAsync(existingTodoItem);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockRepository.Verify(r => r.GetByIdAsync(command.Id, command.UserId), Times.Once);
        _mockRepository.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task Handle_EmptyId_ShouldThrowArgumentException()
    {
        var command = new DeleteTodoItemCommand
        {
            Id = Guid.Empty,
            UserId = "user123"
        };

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockRepository.Verify(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<string>()), Times.Never);
        _mockRepository.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task Handle_EmptyUserId_ShouldThrowArgumentException()
    {
        var command = new DeleteTodoItemCommand
        {
            Id = Guid.NewGuid(),
            UserId = ""
        };

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockRepository.Verify(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<string>()), Times.Never);
        _mockRepository.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task Handle_DatabaseError_ShouldThrowException()
    {
        var command = new DeleteTodoItemCommand
        {
            Id = Guid.NewGuid(),
            UserId = "user123"
        };

        var existingTodoItem = new TodoItem
        {
            Id = command.Id,
            Title = "Test Todo",
            UserId = command.UserId,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };

        _mockRepository.Setup(r => r.GetByIdAsync(command.Id, command.UserId))
            .ReturnsAsync(existingTodoItem);

        _mockRepository.Setup(r => r.DeleteAsync(command.Id))
            .ThrowsAsync(new Exception("Database error"));

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<Exception>().WithMessage("Database error");
        _mockRepository.Verify(r => r.GetByIdAsync(command.Id, command.UserId), Times.Once);
        _mockRepository.Verify(r => r.DeleteAsync(command.Id), Times.Once);
    }
}