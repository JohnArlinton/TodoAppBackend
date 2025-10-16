using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using TodoListBackend.API.Controllers;
using TodoListBackend.Application.Features.TodoItems.Commands.CreateTodoItem;
using TodoListBackend.Application.Features.TodoItems.Commands.UpdateTodoItem;
using TodoListBackend.Application.Features.TodoItems.Commands.DeleteTodoItem;
using TodoListBackend.Application.Features.TodoItems.Queries.GetTodoItems;
using TodoListBackend.Application.Features.TodoItems.Queries.GetTodoItemById;
using TodoListBackend.API.Common;
using TodoListBackend.Application.dtos;
using Xunit;

namespace TodoListBackend.API.Tests.Controllers;

public class TodoItemsControllerTests
{
    private readonly Mock<IMediator> _mockMediator;
    private readonly TodoItemsController _controller;
    private readonly string _userId = "test-user-123";

    public TodoItemsControllerTests()
    {
        _mockMediator = new Mock<IMediator>();
        _controller = new TodoItemsController(_mockMediator.Object);

        // Setup user context
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, _userId)
        };
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = principal
            }
        };
    }

    [Fact]
    public async Task Get_ShouldReturnOkWithTodoItems()
    {
        // Arrange
        var todoItems = new List<TodoItemDto>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Title = "Test Todo 1",
                Description = "Description 1",
                Priority = 3,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = Guid.NewGuid(),
                Title = "Test Todo 2",
                Description = "Description 2",
                Priority = 2,
                IsCompleted = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        _mockMediator.Setup(m => m.Send(It.Is<GetTodoItemsQuery>(q => q.UserId == _userId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(todoItems);

        // Act
        var result = await _controller.GetTodoItems();

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var apiResponse = okResult!.Value as ApiResponse<List<TodoItemDto>>;
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().BeEquivalentTo(todoItems);

        _mockMediator.Verify(m => m.Send(It.Is<GetTodoItemsQuery>(q => q.UserId == _userId), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetById_ExistingTodoItem_ShouldReturnOkWithTodoItem()
    {
        // Arrange
        var todoItemId = Guid.NewGuid();
        var todoItem = new TodoItemDto
        {
            Id = todoItemId,
            Title = "Test Todo",
            Description = "Test Description",
            Priority = 3,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _mockMediator.Setup(m => m.Send(It.Is<GetTodoItemByIdQuery>(q => q.Id == todoItemId && q.UserId == _userId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(todoItem);

        // Act
        var result = await _controller.GetTodoItem(todoItemId);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var apiResponse = okResult!.Value as ApiResponse<TodoItemDto>;
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().BeEquivalentTo(todoItem);

        _mockMediator.Verify(m => m.Send(It.Is<GetTodoItemByIdQuery>(q => q.Id == todoItemId && q.UserId == _userId), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_ValidTodoItem_ShouldReturnCreatedAtAction()
    {
        // Arrange
        var createDto = new CreateTodoItemDto
        {
            Title = "New Todo",
            Description = "New Description",
            Priority = 2,
            DueDate = DateTime.UtcNow.AddDays(1)
        };

        var createdTodoItem = new TodoItemDto
        {
            Id = Guid.NewGuid(),
            Title = createDto.Title,
            Description = createDto.Description,
            Priority = createDto.Priority,
            DueDate = createDto.DueDate,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _mockMediator.Setup(m => m.Send(It.Is<CreateTodoItemCommand>(c => 
            c.Title == createDto.Title && 
            c.Description == createDto.Description && 
            c.Priority == createDto.Priority && 
            c.DueDate == createDto.DueDate && 
            c.UserId == _userId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdTodoItem);

        // Act
        var result = await _controller.CreateTodoItem(createDto);

        // Assert
        result.Result.Should().BeOfType<CreatedAtActionResult>();
        var createdResult = result.Result as CreatedAtActionResult;
        createdResult!.ActionName.Should().Be(nameof(_controller.GetTodoItem));
        createdResult.RouteValues!["id"].Should().Be(createdTodoItem.Id);
        var apiResponse = createdResult.Value as ApiResponse<TodoItemDto>;
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().BeEquivalentTo(createdTodoItem);

        _mockMediator.Verify(m => m.Send(It.IsAny<CreateTodoItemCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_ValidTodoItem_ShouldReturnOk()
    {
        // Arrange
        var todoItemId = Guid.NewGuid();
        var updateDto = new UpdateTodoItemDto
        {
            Title = "Updated Todo",
            Description = "Updated Description",
            Priority = 3,
            IsCompleted = true,
            DueDate = DateTime.UtcNow.AddDays(2)
        };

        var updatedTodoItem = new TodoItemDto
        {
            Id = todoItemId,
            Title = updateDto.Title,
            Description = updateDto.Description,
            Priority = updateDto.Priority,
            IsCompleted = updateDto.IsCompleted,
            DueDate = updateDto.DueDate,
            CompletedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            UpdatedAt = DateTime.UtcNow
        };

        _mockMediator.Setup(m => m.Send(It.Is<UpdateTodoItemCommand>(c => 
            c.Id == todoItemId && 
            c.Title == updateDto.Title && 
            c.Description == updateDto.Description && 
            c.Priority == updateDto.Priority && 
            c.IsCompleted == updateDto.IsCompleted && 
            c.DueDate == updateDto.DueDate && 
            c.UserId == _userId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedTodoItem);

        // Act
        var result = await _controller.UpdateTodoItem(todoItemId, updateDto);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var apiResponse = okResult!.Value as ApiResponse<TodoItemDto>;
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().BeEquivalentTo(updatedTodoItem);

        _mockMediator.Verify(m => m.Send(It.IsAny<UpdateTodoItemCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_ExistingTodoItem_ShouldReturnOk()
    {
        // Arrange
        var todoItemId = Guid.NewGuid();
        _mockMediator.Setup(m => m.Send(It.Is<DeleteTodoItemCommand>(c => c.Id == todoItemId && c.UserId == _userId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.DeleteTodoItem(todoItemId);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var apiResponse = okResult!.Value as ApiResponse<string>;
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();

        _mockMediator.Verify(m => m.Send(It.Is<DeleteTodoItemCommand>(c => c.Id == todoItemId && c.UserId == _userId), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_InvalidModelState_ShouldReturnBadRequest()
    {
        // Arrange
        _controller.ModelState.AddModelError("Title", "Title is required");
        var createDto = new CreateTodoItemDto();

        // Act
        var result = await _controller.CreateTodoItem(createDto);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
        _mockMediator.Verify(m => m.Send(It.IsAny<CreateTodoItemCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_InvalidModelState_ShouldReturnBadRequest()
    {
        // Arrange
        _controller.ModelState.AddModelError("Title", "Title is required");
        var updateDto = new UpdateTodoItemDto();

        // Act
        var result = await _controller.UpdateTodoItem(Guid.NewGuid(), updateDto);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
        _mockMediator.Verify(m => m.Send(It.IsAny<UpdateTodoItemCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetById_WithEmptyId_ShouldStillCallMediator()
    {
        // Arrange
        var emptyId = Guid.Empty;
        _mockMediator.Setup(m => m.Send(It.Is<GetTodoItemByIdQuery>(q => q.Id == emptyId && q.UserId == _userId), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TodoItemDto?)null);

        // Act
        var result = await _controller.GetTodoItem(emptyId);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
        _mockMediator.Verify(m => m.Send(It.Is<GetTodoItemByIdQuery>(q => q.Id == emptyId && q.UserId == _userId), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_WithEmptyId_ShouldStillCallMediator()
    {
        // Arrange
        var emptyId = Guid.Empty;
        _mockMediator.Setup(m => m.Send(It.Is<DeleteTodoItemCommand>(c => c.Id == emptyId && c.UserId == _userId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.DeleteTodoItem(emptyId);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
        _mockMediator.Verify(m => m.Send(It.Is<DeleteTodoItemCommand>(c => c.Id == emptyId && c.UserId == _userId), It.IsAny<CancellationToken>()), Times.Once);
    }
}