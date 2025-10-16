using MediatR;
using TodoListBackend.Application.dtos;

namespace TodoListBackend.Application.Features.TodoItems.Queries.GetTodoItems;

public class GetTodoItemsQuery : IRequest<List<TodoItemDto>>
{
    public string UserId { get; set; } = string.Empty;
    public bool? IsCompleted { get; set; }
    public int? Priority { get; set; }
}