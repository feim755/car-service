using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Cars;

/// <summary>Car with its owner and service history (master-detail).</summary>
public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public DetailsModel(ApplicationDbContext db) => _db = db;

    public Car Car { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        var car = await _db.Cars.AsNoTracking()
            .Include(c => c.Customer)
            .Include(c => c.Repairs).ThenInclude(r => r.Mechanic)
            .Include(c => c.Repairs).ThenInclude(r => r.Parts)
            .AsSplitQuery()
            .FirstOrDefaultAsync(c => c.Id == id);
        if (car == null) return NotFound();
        Car = car;
        return Page();
    }
}
