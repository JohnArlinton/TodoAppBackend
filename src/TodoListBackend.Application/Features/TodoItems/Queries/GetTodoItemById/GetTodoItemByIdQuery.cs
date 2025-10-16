using MediatR;
using TodoListBackend.Application.dtos;

namespace TodoListBackend.Application.Features.TodoItems.Queries.GetTodoItemById;

public class GetTodoItemByIdQuery : IRequest<TodoItemDto?>
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
}