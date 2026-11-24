using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Repairs;

/// <summary>Deleting a repair also deletes its parts (cascade).</summary>
[Authorize(Roles = SeedData.AdminRole)]
public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public DeleteModel(ApplicationDbContext db) => _db = db;

    public Repair Repair { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        var repair = await _db.Repairs.AsNoTracking()
            .Include(r => r.Car).Include(r => r.Mechanic).Include(r => r.Parts)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (repair == null) return NotFound();
        Repair = repair;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id == null) return NotFound();
        var repair = await _db.Repairs.Include(r => r.Parts).FirstOrDefaultAsync(r => r.Id == id);
        if (repair == null) return NotFound();

        var carId = repair.CarId;
        _db.Repairs.Remove(repair);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Repair #{id} and its parts were deleted.";
        return RedirectToPage("/Cars/Details", new { id = carId });
    }
}
