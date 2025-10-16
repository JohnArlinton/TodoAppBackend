using System.ComponentModel.DataAnnotations;

namespace TodoListBackend.Application.dtos;

public class UpdateTodoItemDto
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    public bool IsCompleted { get; set; }
    
    [Range(1, 3)]
    public int Priority { get; set; } = 1;
    
    public DateTime? DueDate { get; set; }
}