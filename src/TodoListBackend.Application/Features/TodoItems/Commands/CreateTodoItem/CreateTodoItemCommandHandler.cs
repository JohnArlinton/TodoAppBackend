using AutoMapper;
using MediatR;
using TodoListBackend.Application.IRepositories;
using TodoListBackend.Domain.Entities;
using TodoListBackend.Application.dtos;

namespace TodoListBackend.Application.Features.TodoItems.Commands.CreateTodoItem;

public class CreateTodoItemCommandHandler : IRequestHandler<CreateTodoItemCommand, TodoItemDto>
{
    private readonly ITodoRepository _todoRepository;
    private readonly IMapper _mapper;

    public CreateTodoItemCommandHandler(ITodoRepository todoRepository, IMapper mapper)
    {
        _todoRepository = todoRepository;
        _mapper = mapper;
    }

    public async Task<TodoItemDto> Handle(CreateTodoItemCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(request.Title))
            throw new ArgumentException("Title is required", nameof(request.Title));
        
        if (string.IsNullOrEmpty(request.UserId))
            throw new ArgumentException("UserId is required", nameof(request.UserId));

        if (request.Priority < 1 || request.Priority > 3)
            throw new ArgumentException("Priority must be between 1 and 3", nameof(request.Priority));

        var todoItem = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            UserId = request.UserId,
            CreatedAt = DateTime.UtcNow,
            IsCompleted = false
        };

        var createdItem = await _todoRepository.CreateAsync(todoItem);
        return _mapper.Map<TodoItemDto>(createdItem);
    }
}