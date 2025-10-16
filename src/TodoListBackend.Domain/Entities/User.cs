using Microsoft.AspNetCore.Identity;
using System;

namespace TodoListBackend.Domain.Entities;

public class User : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public ICollection<TodoItem> TodoItems { get; set; } = new List<TodoItem>();
}