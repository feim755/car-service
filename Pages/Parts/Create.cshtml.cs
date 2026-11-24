using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Parts;

/// <summary>Adds a part to a repair (opened from the repair's page).</summary>
[Authorize(Roles = SeedData.AdminRole)]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public CreateModel(ApplicationDbContext db) => _db = db;

    [BindProperty]
    public Part Part { get; set; } = new();
    public Repair Repair { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? repairId)
    {
        if (repairId == null) return NotFound();
        var repair = await LoadRepairAsync(repairId.Value);
        if (repair == null) return NotFound();
        Repair = repair;
        Part.RepairId = repair.Id;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string? next)
    {
        var repair = await LoadRepairAsync(Part.RepairId);
        if (repair == null) return NotFound();
        Repair = repair;

        ModelState.Remove("Part.Repair");
        if (!ModelState.IsValid) return Page();

        _db.Parts.Add(Part);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"{Part.Quantity} × {Part.Name} added to repair #{Part.RepairId}.";

        // "Save and add another" stays on this page with an empty form.
        if (next == "another") return RedirectToPage("./Create", new { repairId = Part.RepairId });
        return RedirectToPage("/Repairs/Details", new { id = Part.RepairId });
    }

    private Task<Repair?> LoadRepairAsync(int id) =>
        _db.Repairs.AsNoTracking().Include(r => r.Car).FirstOrDefaultAsync(r => r.Id == id);
}
