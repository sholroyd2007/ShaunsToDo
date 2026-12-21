using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ShaunsToDo.Models;

public class TodoItem
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public IdentityUser? User { get; set; }
}
