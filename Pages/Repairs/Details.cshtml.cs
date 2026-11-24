using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Repairs;

/// <summary>Repair with its parts (master-detail); the admin adds, edits and removes parts here.</summary>
public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public DetailsModel(ApplicationDbContext db) => _db = db;

    public Repair Repair { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        var repair = await _db.Repairs.AsNoTracking()
            .Include(r => r.Car).ThenInclude(c => c!.Customer)
            .Include(r => r.Mechanic)
            .Include(r => r.Parts)
            .AsSplitQuery()
            .FirstOrDefaultAsync(r => r.Id == id);
        if (repair == null) return NotFound();
        Repair = repair;
        return Page();
    }
}
