using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Mechanics;

[Authorize(Roles = SeedData.AdminRole)]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public EditModel(ApplicationDbContext db) => _db = db;

    [BindProperty]
    public Mechanic Mechanic { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        var mechanic = await _db.Mechanics.FindAsync(id);
        if (mechanic == null) return NotFound();
        Mechanic = mechanic;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Remove("Mechanic.Repairs");
        if (!ModelState.IsValid) return Page();

        _db.Attach(Mechanic).State = EntityState.Modified;
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _db.Mechanics.AnyAsync(m => m.Id == Mechanic.Id)) return NotFound();
            throw;
        }
        TempData["Message"] = $"Mechanic {Mechanic.FullName} was saved.";
        return RedirectToPage("./Details", new { id = Mechanic.Id });
    }
}
