using AutoMapper;
using FluentAssertions;
using Moq;
using TodoListBackend.Application.Features.TodoItems.Queries.GetTodoItems;
using TodoListBackend.Application.IRepositories;
using TodoListBackend.Application.dtos;
using TodoListBackend.Domain.Entities;
using Xunit;

namespace TodoListBackend.Application.Tests.Features.TodoItems;

public class GetTodoItemsQueryHandlerTests
{
    private readonly Mock<ITodoRepository> _mockRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly GetTodoItemsQueryHandler _handler;

    public GetTodoItemsQueryHandlerTests()
    {
        _mockRepository = new Mock<ITodoRepository>();
        _mockMapper = new Mock<IMapper>();
        _handler = new GetTodoItemsQueryHandler(_mockRepository.Object, _mockMapper.Object);
    }

    [Fact]
    public async Task Handle_ValidQuery_ShouldReturnTodoItems()
    {
        var query = new GetTodoItemsQuery
        {
            UserId = "user123"
        };

        var todoItems = new List<TodoItem>
        {
            new TodoItem
            {
                Id = Guid.NewGuid(),
                Title = "Todo 1",
                Description = "Description 1",
                Priority = 1,
                UserId = "user123",
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            },
            new TodoItem
            {
                Id = Guid.NewGuid(),
                Title = "Todo 2",
                Description = "Description 2",
                Priority = 2,
                UserId = "user123",
                IsCompleted = true,
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                UpdatedAt = DateTime.UtcNow.AddDays(-2),
                CompletedAt = DateTime.UtcNow.AddDays(-2)
            }
        };

        var totalCount = 2;

        _mockRepository.Setup(r => r.GetAllAsync(
                query.UserId, 
                query.IsCompleted, 
                query.Priority))
            .ReturnsAsync(todoItems);

        var expectedDtos = todoItems.Select(item => new TodoItemDto
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            Priority = item.Priority,
            DueDate = item.DueDate,
            IsCompleted = item.IsCompleted,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            CompletedAt = item.CompletedAt
        }).ToList();

        _mockMapper.Setup(m => m.Map<List<TodoItemDto>>(todoItems))
            .Returns(expectedDtos);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result[0].Id.Should().Be(expectedDtos[0].Id);
        result[1].Id.Should().Be(expectedDtos[1].Id);

        _mockRepository.Verify(r => r.GetAllAsync(
            query.UserId, 
            query.IsCompleted, 
            query.Priority), Times.Once);
    }

    [Fact]
    public async Task Handle_EmptyUserId_ShouldThrowArgumentException()
    {
        var query = new GetTodoItemsQuery { UserId = "" };

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _handler.Handle(query, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ValidQueryWithFilters_ShouldReturnFilteredResults()
    {
        var query = new GetTodoItemsQuery
        {
            UserId = "user123",
            IsCompleted = true,
            Priority = 2
        };

        var filteredTodoItems = new List<TodoItem>
        {
            new TodoItem
            {
                Id = Guid.NewGuid(),
                Title = "Completed Todo",
                Priority = 2,
                UserId = "user123",
                IsCompleted = true,
                CompletedAt = DateTime.UtcNow.AddDays(-1)
            }
        };

        _mockRepository.Setup(r => r.GetAllAsync(
                query.UserId, 
                query.IsCompleted, 
                query.Priority))
            .ReturnsAsync(filteredTodoItems);

        _mockMapper.Setup(m => m.Map<List<TodoItemDto>>(filteredTodoItems))
            .Returns(new List<TodoItemDto>
            {
                new TodoItemDto
                {
                    Id = filteredTodoItems[0].Id,
                    Title = "Completed Todo",
                    Priority = 2,
                    IsCompleted = true,
                    CompletedAt = DateTime.UtcNow.AddDays(-1)
                }
            });

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().HaveCount(1);
    }

    [Fact]
    public async Task Handle_NullUserId_ShouldThrowArgumentException()
    {
        var query = new GetTodoItemsQuery { UserId = null };

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _handler.Handle(query, CancellationToken.None));
    }
}