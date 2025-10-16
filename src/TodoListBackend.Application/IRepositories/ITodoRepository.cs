using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TodoListBackend.Domain.Entities;

namespace TodoListBackend.Application.IRepositories;

public interface ITodoRepository
{
    Task<TodoItem> CreateAsync(TodoItem todoItem);
    Task<TodoItem> UpdateAsync(TodoItem todoItem);
    Task<bool> DeleteAsync(Guid id);
    Task<TodoItem?> GetByIdAsync(Guid id, string userId);
    Task<List<TodoItem>> GetAllAsync(string userId, bool? isCompleted = null, int? priority = null);
}