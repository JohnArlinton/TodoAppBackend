using AutoMapper;
using MediatR;
using TodoListBackend.Application.IRepositories;
using TodoListBackend.Application.dtos;

namespace TodoListBackend.Application.Features.TodoItems.Queries.GetTodoItemById;

public class GetTodoItemByIdQueryHandler : IRequestHandler<GetTodoItemByIdQuery, TodoItemDto?>
{
    private readonly ITodoRepository _todoRepository;
    private readonly IMapper _mapper;

    public GetTodoItemByIdQueryHandler(ITodoRepository todoRepository, IMapper mapper)
    {
        _todoRepository = todoRepository;
        _mapper = mapper;
    }

    public async Task<TodoItemDto?> Handle(GetTodoItemByIdQuery request, CancellationToken cancellationToken)
    {
        var todoItem = await _todoRepository.GetByIdAsync(request.Id, request.UserId);
        return todoItem != null ? _mapper.Map<TodoItemDto>(todoItem) : null;
    }
}