using MediatR;
using TodoListBackend.Application.IRepositories;

namespace TodoListBackend.Application.Features.TodoItems.Commands.DeleteTodoItem;

public class DeleteTodoItemCommandHandler : IRequestHandler<DeleteTodoItemCommand, bool>
{
    private readonly ITodoRepository _todoRepository;

    public DeleteTodoItemCommandHandler(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task<bool> Handle(DeleteTodoItemCommand request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
            throw new ArgumentException("Id cannot be empty", nameof(request.Id));
        
        if (string.IsNullOrEmpty(request.UserId))
            throw new ArgumentException("UserId is required", nameof(request.UserId));

        var todoItem = await _todoRepository.GetByIdAsync(request.Id, request.UserId);
        
        if (todoItem == null)
            return false;

        if (todoItem.UserId != request.UserId)
            throw new UnauthorizedAccessException("You are not authorized to delete this todo item.");

        return await _todoRepository.DeleteAsync(request.Id);
    }
}