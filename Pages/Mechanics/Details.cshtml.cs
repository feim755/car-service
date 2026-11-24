using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Mechanics;

/// <summary>Mechanic with his/her repairs (master-detail). Repairs are shown to signed-in users only.</summary>
[AllowAnonymous]
public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public DetailsModel(ApplicationDbContext db) => _db = db;

    public Mechanic Mechanic { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();

        var mechanic = await _db.Mechanics.AsNoTracking()
            .Include(m => m.Repairs).ThenInclude(r => r.Car)
            .Include(m => m.Repairs).ThenInclude(r => r.Parts)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (mechanic == null) return NotFound();

        Mechanic = mechanic;
        return Page();
    }
}
