using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Mechanics;

[Authorize(Roles = SeedData.AdminRole)]
public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public DeleteModel(ApplicationDbContext db) => _db = db;

    public Mechanic Mechanic { get; set; } = default!;
    public int RepairCount { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        var mechanic = await _db.Mechanics.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        if (mechanic == null) return NotFound();
        Mechanic = mechanic;
        RepairCount = await _db.Repairs.CountAsync(r => r.MechanicId == id);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id == null) return NotFound();
        var mechanic = await _db.Mechanics.FindAsync(id);
        if (mechanic == null) return NotFound();

        if (await _db.Repairs.AnyAsync(r => r.MechanicId == id))
        {
            TempData["Error"] = $"{mechanic.FullName} has repairs and cannot be deleted.";
            return RedirectToPage("./Details", new { id });
        }

        _db.Mechanics.Remove(mechanic);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Mechanic {mechanic.FullName} was deleted.";
        return RedirectToPage("./Index");
    }
}
