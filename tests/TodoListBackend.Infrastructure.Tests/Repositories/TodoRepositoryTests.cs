using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TodoListBackend.Domain.Entities;
using TodoListBackend.Infrastructure.Data;
using TodoListBackend.Infrastructure.Repositories;

namespace TodoListBackend.Infrastructure.Tests.Repositories;

public class TodoRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly TodoRepository _repository;

    public TodoRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new TodoRepository(_context);
    }

    [Fact]
    public async Task GetAllAsync_WithUserId_ShouldReturnUserTodos()
    {
        var userId = "user123";
        var otherUserId = "user456";

        var userTodos = new List<TodoItem>
        {
            new() { Id = Guid.NewGuid(), Title = "User Todo 1", UserId = userId },
            new() { Id = Guid.NewGuid(), Title = "User Todo 2", UserId = userId }
        };

        var otherUserTodos = new List<TodoItem>
        {
            new() { Id = Guid.NewGuid(), Title = "Other User Todo", UserId = otherUserId }
        };

        await _context.TodoItems.AddRangeAsync(userTodos);
        await _context.TodoItems.AddRangeAsync(otherUserTodos);
        await _context.SaveChangesAsync();

        var result = await _repository.GetAllAsync(userId);

        result.Should().HaveCount(2);
        result.Should().OnlyContain(t => t.UserId == userId);
        result.Should().Contain(t => t.Title == "User Todo 1");
        result.Should().Contain(t => t.Title == "User Todo 2");
    }

    [Fact]
    public async Task GetAllAsync_WithFilters_ShouldReturnFilteredTodos()
    {
        var userId = "user123";
        var todos = new List<TodoItem>
        {
            new() { Id = Guid.NewGuid(), Title = "Important Task", Priority = 1, IsCompleted = false, UserId = userId },
            new() { Id = Guid.NewGuid(), Title = "Normal Task", Priority = 2, IsCompleted = true, UserId = userId },
            new() { Id = Guid.NewGuid(), Title = "Low Priority Task", Priority = 3, IsCompleted = false, UserId = userId }
        };

        await _context.TodoItems.AddRangeAsync(todos);
        await _context.SaveChangesAsync();

        var result = await _repository.GetAllAsync(userId, priority: 1, isCompleted: false);

        result.Should().HaveCount(1);
        result.First().Title.Should().Be("Important Task");
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ShouldReturnTodo()
    {
        var todo = new TodoItem { Id = Guid.NewGuid(), Title = "Test Todo", UserId = "user123" };
        await _context.TodoItems.AddAsync(todo);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(todo.Id, "user123");

        result.Should().NotBeNull();
        result!.Id.Should().Be(todo.Id);
        result.Title.Should().Be("Test Todo");
    }

    [Fact]
    public async Task CreateAsync_ValidTodo_ShouldAddToDatabase()
    {
        var todo = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = "New Todo",
            Description = "Test Description",
            Priority = 1,
            DueDate = DateTime.UtcNow.AddDays(1),
            IsCompleted = false,
            UserId = "user123",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var result = await _repository.CreateAsync(todo);

        result.Should().NotBeNull();
        result.Id.Should().Be(todo.Id);
        result.Title.Should().Be("New Todo");

        var savedTodo = await _context.TodoItems.FindAsync(todo.Id);
        savedTodo.Should().NotBeNull();
        savedTodo!.Title.Should().Be("New Todo");
    }

    [Fact]
    public async Task UpdateAsync_ExistingTodo_ShouldUpdateInDatabase()
    {
        var todo = new TodoItem { Id = Guid.NewGuid(), Title = "Original Title", UserId = "user123" };
        await _context.TodoItems.AddAsync(todo);
        await _context.SaveChangesAsync();

        todo.Title = "Updated Title";
        todo.IsCompleted = true;
        todo.UpdatedAt = DateTime.UtcNow;

        var result = await _repository.UpdateAsync(todo);

        result.Should().NotBeNull();
        result.Title.Should().Be("Updated Title");
        result.IsCompleted.Should().BeTrue();

        var updatedTodo = await _context.TodoItems.FindAsync(todo.Id);
        updatedTodo!.Title.Should().Be("Updated Title");
        updatedTodo.IsCompleted.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteAsync_ExistingTodo_ShouldRemoveFromDatabase()
    {
        var todo = new TodoItem { Id = Guid.NewGuid(), Title = "To Delete", UserId = "user123" };
        await _context.TodoItems.AddAsync(todo);
        await _context.SaveChangesAsync();

        await _repository.DeleteAsync(todo.Id);

        var deletedTodo = await _context.TodoItems.FindAsync(todo.Id);
        deletedTodo.Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_NonExistingTodo_ShouldNotThrow()
    {
        var nonExistingId = Guid.NewGuid();

        var act = async () => await _repository.DeleteAsync(nonExistingId);

        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task GetAllAsync_WithComplexFilters_ShouldReturnCorrectTodos()
    {
        var userId = "user123";
        var dueDate = DateTime.UtcNow.AddDays(1);
        
        var todos = new List<TodoItem>
        {
            new() 
            { 
                Id = Guid.NewGuid(), 
                Title = "Matching Todo", 
                Priority = 1, 
                IsCompleted = false, 
                DueDate = dueDate,
                UserId = userId 
            },
            new() 
            { 
                Id = Guid.NewGuid(), 
                Title = "Different Priority", 
                Priority = 2, 
                IsCompleted = false, 
                DueDate = dueDate,
                UserId = userId 
            },
            new() 
            { 
                Id = Guid.NewGuid(), 
                Title = "Completed Task", 
                Priority = 1, 
                IsCompleted = true, 
                DueDate = dueDate,
                UserId = userId 
            }
        };

        await _context.TodoItems.AddRangeAsync(todos);
        await _context.SaveChangesAsync();

        var result = await _repository.GetAllAsync(userId, isCompleted: false, priority: 1);

        result.Should().HaveCount(1);
        result.First().Title.Should().Be("Matching Todo");
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}