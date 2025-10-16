using AutoMapper;
using FluentAssertions;
using Moq;
using TodoListBackend.Application.Features.TodoItems.Commands.CreateTodoItem;
using TodoListBackend.Application.IRepositories;
using TodoListBackend.Application.dtos;
using TodoListBackend.Domain.Entities;
using Xunit;

namespace TodoListBackend.Application.Tests.Features.TodoItems;

public class CreateTodoItemCommandHandlerTests
{
    private readonly Mock<ITodoRepository> _mockRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly CreateTodoItemCommandHandler _handler;

    public CreateTodoItemCommandHandlerTests()
    {
        _mockRepository = new Mock<ITodoRepository>();
        _mockMapper = new Mock<IMapper>();
        
        _handler = new CreateTodoItemCommandHandler(_mockRepository.Object, _mockMapper.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ShouldCreateTodoItem()
    {
        var command = new CreateTodoItemCommand
        {
            Title = "Test Todo",
            Description = "Test Description",
            Priority = 2,
            DueDate = DateTime.UtcNow.AddDays(7),
            UserId = "user123"
        };

        var createdTodoItem = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = command.Title,
            Description = command.Description,
            Priority = command.Priority,
            DueDate = command.DueDate,
            UserId = command.UserId,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _mockRepository.Setup(r => r.CreateAsync(It.IsAny<TodoItem>()))
            .ReturnsAsync(createdTodoItem);

        _mockMapper.Setup(m => m.Map<TodoItemDto>(createdTodoItem))
            .Returns(new TodoItemDto
            {
                Id = createdTodoItem.Id,
                Title = createdTodoItem.Title,
                Description = createdTodoItem.Description,
                Priority = createdTodoItem.Priority,
                DueDate = createdTodoItem.DueDate,
                IsCompleted = createdTodoItem.IsCompleted,
                CreatedAt = createdTodoItem.CreatedAt,
                UpdatedAt = createdTodoItem.UpdatedAt,
                CompletedAt = createdTodoItem.CompletedAt
            });

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Title.Should().Be(command.Title);
        result.Description.Should().Be(command.Description);
        result.Priority.Should().Be(command.Priority);
        result.DueDate.Should().Be(command.DueDate);
        result.IsCompleted.Should().BeFalse();

        _mockRepository.Verify(r => r.CreateAsync(It.Is<TodoItem>(t => 
            t.Title == command.Title &&
            t.Description == command.Description &&
            t.Priority == command.Priority &&
            t.DueDate == command.DueDate &&
            t.UserId == command.UserId &&
            t.IsCompleted == false)), Times.Once);
    }

    [Fact]
    public async Task Handle_EmptyTitle_ShouldThrowArgumentException()
    {
        var command = new CreateTodoItemCommand
        {
            Title = "",
            Description = "Test Description",
            Priority = 2,
            DueDate = DateTime.UtcNow.AddDays(7),
            UserId = "user123"
        };

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<TodoItem>()), Times.Never);
    }

    [Fact]
    public async Task Handle_NullTitle_ShouldThrowArgumentException()
    {
        var command = new CreateTodoItemCommand
        {
            Title = null,
            Description = "Test Description",
            Priority = 2,
            DueDate = DateTime.UtcNow.AddDays(7),
            UserId = "user123"
        };

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<TodoItem>()), Times.Never);
    }

    [Fact]
    public async Task Handle_EmptyUserId_ShouldThrowArgumentException()
    {
        var command = new CreateTodoItemCommand
        {
            Title = "Test Todo",
            Description = "Test Description",
            Priority = 2,
            DueDate = DateTime.UtcNow.AddDays(7),
            UserId = ""
        };

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<TodoItem>()), Times.Never);
    }

    [Fact]
    public async Task Handle_NullUserId_ShouldThrowArgumentException()
    {
        var command = new CreateTodoItemCommand
        {
            Title = "Test Todo",
            Description = "Test Description",
            Priority = 2,
            DueDate = DateTime.UtcNow.AddDays(7),
            UserId = null
        };

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<TodoItem>()), Times.Never);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    [InlineData(10)]
    public async Task Handle_InvalidPriority_ShouldThrowArgumentException(int invalidPriority)
    {
        var command = new CreateTodoItemCommand
        {
            Title = "Test Todo",
            Description = "Test Description",
            Priority = invalidPriority,
            DueDate = DateTime.UtcNow.AddDays(7),
            UserId = "user123"
        };

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<TodoItem>()), Times.Never);
    }
}