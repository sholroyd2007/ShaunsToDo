using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShaunsToDo.Data;
using ShaunsToDo.Models;

namespace ShaunsToDo.Pages;

public class IndexModel(
    ApplicationDbContext context,
    UserManager<IdentityUser> userManager) : PageModel
{
    public IList<TodoItem> Todos { get; set; } = [];
    public string CurrentFilter { get; set; } = "all";
    public int TotalCount { get; set; }
    public int ActiveCount { get; set; }
    public int CompletedCount { get; set; }

    [BindProperty]
    public NewTodoInput NewTodo { get; set; } = new();

    public class NewTodoInput
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }
    }

    public async Task OnGetAsync(string? filter = "all")
    {
        CurrentFilter = filter?.ToLowerInvariant() switch
        {
            "active" => "active",
            "completed" => "completed",
            _ => "all"
        };

        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return;
        }

        await LoadTodosAsync(userId);
    }

    public async Task<IActionResult> OnPostAddAsync(string? filter = "all")
    {
        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        CurrentFilter = filter ?? "all";

        if (!ModelState.IsValid)
        {
            await LoadTodosAsync(userId);
            return Page();
        }

        var item = new TodoItem
        {
            Title = NewTodo.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(NewTodo.Description) ? null : NewTodo.Description.Trim(),
            DueDate = NewTodo.DueDate,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        context.TodoItems.Add(item);
        await context.SaveChangesAsync();

        return RedirectToPage(new { filter = CurrentFilter });
    }

    public async Task<IActionResult> OnPostToggleAsync(int id, string? filter = "all")
    {
        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var item = await context.TodoItems
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (item is not null)
        {
            item.IsCompleted = !item.IsCompleted;
            await context.SaveChangesAsync();
        }

        return RedirectToPage(new { filter });
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id, string? filter = "all")
    {
        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var item = await context.TodoItems
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (item is not null)
        {
            context.TodoItems.Remove(item);
            await context.SaveChangesAsync();
        }

        return RedirectToPage(new { filter });
    }

    private async Task LoadTodosAsync(string userId)
    {
        var allUserTodos = await context.TodoItems
            .Where(t => t.UserId == userId)
            .OrderBy(t => t.IsCompleted)
            .ThenBy(t => t.DueDate ?? DateTime.MaxValue)
            .ThenByDescending(t => t.CreatedAt)
            .ToListAsync();

        TotalCount = allUserTodos.Count;
        CompletedCount = allUserTodos.Count(t => t.IsCompleted);
        ActiveCount = TotalCount - CompletedCount;

        Todos = CurrentFilter switch
        {
            "active" => allUserTodos.Where(t => !t.IsCompleted).ToList(),
            "completed" => allUserTodos.Where(t => t.IsCompleted).ToList(),
            _ => allUserTodos
        };
    }
}
