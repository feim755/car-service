using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Parts;

[Authorize(Roles = SeedData.AdminRole)]
public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public DeleteModel(ApplicationDbContext db) => _db = db;

    public Part Part { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        var part = await _db.Parts.AsNoTracking().Include(p => p.Repair).ThenInclude(r => r!.Car)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (part == null) return NotFound();
        Part = part;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id == null) return NotFound();
        var part = await _db.Parts.FindAsync(id);
        if (part == null) return NotFound();

        _db.Parts.Remove(part);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Part {part.Name} was removed from repair #{part.RepairId}.";
        return RedirectToPage("/Repairs/Details", new { id = part.RepairId });
    }
}
