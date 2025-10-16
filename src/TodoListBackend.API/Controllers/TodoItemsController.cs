using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListBackend.Application.Features.TodoItems.Commands.CreateTodoItem;
using TodoListBackend.Application.Features.TodoItems.Commands.DeleteTodoItem;
using TodoListBackend.Application.Features.TodoItems.Commands.UpdateTodoItem;
using TodoListBackend.Application.Features.TodoItems.Queries.GetTodoItemById;
using TodoListBackend.Application.Features.TodoItems.Queries.GetTodoItems;
using TodoListBackend.API.Common;
using TodoListBackend.Application.dtos;

namespace TodoListBackend.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TodoItemsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TodoItemsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private string GetUserId() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<TodoItemDto>>>> GetTodoItems(
        [FromQuery] bool? isCompleted = null,
        [FromQuery] int? priority = null)
    {
        try
        {
            var query = new GetTodoItemsQuery
            {
                UserId = GetUserId(),
                IsCompleted = isCompleted,
                Priority = priority
            };

            var result = await _mediator.Send(query);
            return Ok(ApiResponse<List<TodoItemDto>>.SuccessResponse(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<List<TodoItemDto>>.ErrorResponse(ex.Message));
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<TodoItemDto>>> GetTodoItem(Guid id)
    {
        try
        {
            var query = new GetTodoItemByIdQuery { Id = id, UserId = GetUserId() };
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound(ApiResponse<TodoItemDto>.ErrorResponse("Todo item not found"));

            return Ok(ApiResponse<TodoItemDto>.SuccessResponse(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<TodoItemDto>.ErrorResponse(ex.Message));
        }
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<TodoItemDto>>> CreateTodoItem([FromBody] CreateTodoItemDto createDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<TodoItemDto>.ErrorResponse("Invalid model state"));
        }

        try
        {
            var command = new CreateTodoItemCommand
            {
                Title = createDto.Title,
                Description = createDto.Description,
                Priority = createDto.Priority,
                DueDate = createDto.DueDate,
                UserId = GetUserId()
            };

            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetTodoItem), new { id = result.Id }, 
                ApiResponse<TodoItemDto>.SuccessResponse(result, "Todo item created successfully"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<TodoItemDto>.ErrorResponse(ex.Message));
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<TodoItemDto>>> UpdateTodoItem(Guid id, [FromBody] UpdateTodoItemDto updateDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<TodoItemDto>.ErrorResponse("Invalid model state"));
        }

        try
        {
            var command = new UpdateTodoItemCommand
            {
                Id = id,
                Title = updateDto.Title,
                Description = updateDto.Description,
                IsCompleted = updateDto.IsCompleted,
                Priority = updateDto.Priority,
                DueDate = updateDto.DueDate,
                UserId = GetUserId()
            };

            var result = await _mediator.Send(command);
            return Ok(ApiResponse<TodoItemDto>.SuccessResponse(result, "Todo item updated successfully"));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<TodoItemDto>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<TodoItemDto>.ErrorResponse(ex.Message));
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<string>>> DeleteTodoItem(Guid id)
    {
        try
        {
            var command = new DeleteTodoItemCommand { Id = id, UserId = GetUserId() };
            var result = await _mediator.Send(command);

            if (!result)
                return NotFound(ApiResponse<string>.ErrorResponse("Todo item not found"));

            return Ok(ApiResponse<string>.SuccessResponse("Todo item deleted successfully"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.ErrorResponse(ex.Message));
        }
    }
}