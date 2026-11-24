using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarService.Pages.Mechanics;

[Authorize(Roles = SeedData.AdminRole)]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public CreateModel(ApplicationDbContext db) => _db = db;

    [BindProperty]
    public Mechanic Mechanic { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Remove("Mechanic.Repairs");
        if (!ModelState.IsValid) return Page();

        _db.Mechanics.Add(Mechanic);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Mechanic {Mechanic.FullName} was added.";
        return RedirectToPage("./Details", new { id = Mechanic.Id });
    }
}
