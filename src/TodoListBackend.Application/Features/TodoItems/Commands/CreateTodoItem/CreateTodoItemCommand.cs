using MediatR;
using TodoListBackend.Application.dtos;

namespace TodoListBackend.Application.Features.TodoItems.Commands.CreateTodoItem;

public class CreateTodoItemCommand : IRequest<TodoItemDto>
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Priority { get; set; } = 1;
    public DateTime? DueDate { get; set; }
    public string UserId { get; set; } = string.Empty;
}