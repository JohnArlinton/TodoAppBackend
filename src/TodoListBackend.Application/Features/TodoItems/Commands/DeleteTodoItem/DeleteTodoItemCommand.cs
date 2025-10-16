using MediatR;

namespace TodoListBackend.Application.Features.TodoItems.Commands.DeleteTodoItem;

public class DeleteTodoItemCommand : IRequest<bool>
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
}