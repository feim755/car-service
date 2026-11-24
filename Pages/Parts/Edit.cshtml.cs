using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Parts;

[Authorize(Roles = SeedData.AdminRole)]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public EditModel(ApplicationDbContext db) => _db = db;

    [BindProperty]
    public Part Part { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        var part = await _db.Parts.FindAsync(id);
        if (part == null) return NotFound();
        Part = part;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Remove("Part.Repair");
        if (!ModelState.IsValid) return Page();

        // Only these three fields change; the part stays in its repair.
        var part = await _db.Parts.FindAsync(Part.Id);
        if (part == null) return NotFound();
        part.Name = Part.Name;
        part.Quantity = Part.Quantity;
        part.UnitPrice = Part.UnitPrice;
        await _db.SaveChangesAsync();

        TempData["Message"] = $"Part {part.Name} was saved.";
        return RedirectToPage("/Repairs/Details", new { id = part.RepairId });
    }
}
