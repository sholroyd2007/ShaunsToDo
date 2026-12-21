using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShaunsToDo.Data;

namespace ShaunsToDo.Pages;

[Authorize]
public class EditTodoModel(
    ApplicationDbContext context,
    UserManager<IdentityUser> userManager) : PageModel
{
    [BindProperty]
    public EditInputModel Input { get; set; } = new();

    public class EditInputModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Due Date")]
        public DateTime? DueDate { get; set; }

        [Display(Name = "Completed")]
        public bool IsCompleted { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var userId = userManager.GetUserId(User);
        var item = await context.TodoItems
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (item is null)
        {
            return NotFound();
        }

        Input = new EditInputModel
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            DueDate = item.DueDate,
            IsCompleted = item.IsCompleted
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var userId = userManager.GetUserId(User);
        var item = await context.TodoItems
            .FirstOrDefaultAsync(t => t.Id == Input.Id && t.UserId == userId);

        if (item is null)
        {
            return NotFound();
        }

        item.Title = Input.Title.Trim();
        item.Description = string.IsNullOrWhiteSpace(Input.Description) ? null : Input.Description.Trim();
        item.DueDate = Input.DueDate;
        item.IsCompleted = Input.IsCompleted;

        await context.SaveChangesAsync();
        TempData["StatusMessage"] = "Task updated.";
        return RedirectToPage("/Index");
    }
}
