using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Cars;

[Authorize(Roles = SeedData.AdminRole)]
public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public DeleteModel(ApplicationDbContext db) => _db = db;

    public Car Car { get; set; } = default!;
    public int RepairCount { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        var car = await _db.Cars.AsNoTracking().Include(c => c.Customer).FirstOrDefaultAsync(c => c.Id == id);
        if (car == null) return NotFound();
        Car = car;
        RepairCount = await _db.Repairs.CountAsync(r => r.CarId == id);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id == null) return NotFound();
        var car = await _db.Cars.FindAsync(id);
        if (car == null) return NotFound();

        if (await _db.Repairs.AnyAsync(r => r.CarId == id))
        {
            TempData["Error"] = $"{car.Make} {car.Model} has repairs and cannot be deleted.";
            return RedirectToPage("./Details", new { id });
        }

        var customerId = car.CustomerId;
        _db.Cars.Remove(car);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"{car.Make} {car.Model} ({car.LicensePlate}) was deleted.";
        return RedirectToPage("/Customers/Details", new { id = customerId });
    }
}
