using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Cars;

[Authorize(Roles = SeedData.AdminRole)]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public EditModel(ApplicationDbContext db) => _db = db;

    [BindProperty]
    public Car Car { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        var car = await _db.Cars.FindAsync(id);
        if (car == null) return NotFound();
        Car = car;
        ViewData["Owners"] = await CarRules.OwnersAsync(_db, Car.CustomerId);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Remove("Car.Repairs");
        Car.LicensePlate = CarRules.NormalizePlate(Car.LicensePlate);
        if (await _db.Cars.AnyAsync(c => c.LicensePlate == Car.LicensePlate && c.Id != Car.Id))
            ModelState.AddModelError("Car.LicensePlate", "Another car already has this license plate.");
        if (!ModelState.IsValid)
        {
            ViewData["Owners"] = await CarRules.OwnersAsync(_db, Car.CustomerId);
            return Page();
        }

        _db.Attach(Car).State = EntityState.Modified;
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _db.Cars.AnyAsync(c => c.Id == Car.Id)) return NotFound();
            throw;
        }
        TempData["Message"] = $"{Car.Make} {Car.Model} ({Car.LicensePlate}) was saved.";
        return RedirectToPage("./Details", new { id = Car.Id });
    }
}
