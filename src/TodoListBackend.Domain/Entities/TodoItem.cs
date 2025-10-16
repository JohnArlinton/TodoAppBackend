using System.ComponentModel.DataAnnotations;

namespace TodoListBackend.Domain.Entities;

public class TodoItem
{
    public TodoItem()
    {
        Id = Guid.NewGuid();
    }

    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int Priority { get; set; } = 1; // 1 = Low, 2 = Medium, 3 = High
    public DateTime? DueDate { get; set; }
}