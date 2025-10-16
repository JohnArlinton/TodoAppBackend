using AutoMapper;
using MediatR;
using TodoListBackend.Application.IRepositories;
using TodoListBackend.Application.dtos;

namespace TodoListBackend.Application.Features.TodoItems.Commands.UpdateTodoItem;

public class UpdateTodoItemCommandHandler : IRequestHandler<UpdateTodoItemCommand, TodoItemDto>
{
    private readonly ITodoRepository _todoRepository;
    private readonly IMapper _mapper;

    public UpdateTodoItemCommandHandler(ITodoRepository todoRepository, IMapper mapper)
    {
        _todoRepository = todoRepository;
        _mapper = mapper;
    }

    public async Task<TodoItemDto> Handle(UpdateTodoItemCommand request, CancellationToken cancellationToken)
    {
        var todoItem = await _todoRepository.GetByIdAsync(request.Id, request.UserId);
        
        if (todoItem == null)
            throw new KeyNotFoundException($"Todo item with ID {request.Id} not found.");

        if (todoItem.UserId != request.UserId)
            throw new UnauthorizedAccessException("You are not authorized to update this todo item.");

        var wasCompleted = todoItem.IsCompleted;
        
        todoItem.Title = request.Title;
        todoItem.Description = request.Description;
        todoItem.IsCompleted = request.IsCompleted;
        todoItem.Priority = request.Priority;
        todoItem.DueDate = request.DueDate;
        todoItem.UpdatedAt = DateTime.UtcNow;

        if (request.IsCompleted && !wasCompleted)
            todoItem.CompletedAt = DateTime.UtcNow;
        else if (!request.IsCompleted && wasCompleted)
            todoItem.CompletedAt = null;

        var updatedItem = await _todoRepository.UpdateAsync(todoItem);
        return _mapper.Map<TodoItemDto>(updatedItem);
    }
}