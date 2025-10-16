using AutoMapper;
using MediatR;
using TodoListBackend.Application.IRepositories;
using TodoListBackend.Application.dtos;

namespace TodoListBackend.Application.Features.TodoItems.Queries.GetTodoItems;

public class GetTodoItemsQueryHandler : IRequestHandler<GetTodoItemsQuery, List<TodoItemDto>>
{
    private readonly ITodoRepository _todoRepository;
    private readonly IMapper _mapper;

    public GetTodoItemsQueryHandler(ITodoRepository todoRepository, IMapper mapper)
    {
        _todoRepository = todoRepository;
        _mapper = mapper;
    }

    public async Task<List<TodoItemDto>> Handle(GetTodoItemsQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(request.UserId))
            throw new ArgumentException("UserId is required", nameof(request.UserId));

        var todoItems = await _todoRepository.GetAllAsync(request.UserId, request.IsCompleted, request.Priority);
        return _mapper.Map<List<TodoItemDto>>(todoItems);
    }
}