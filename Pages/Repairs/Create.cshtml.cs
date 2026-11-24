using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Repairs;

[Authorize(Roles = SeedData.AdminRole)]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public CreateModel(ApplicationDbContext db) => _db = db;

    [BindProperty]
    public Repair Repair { get; set; } = new();

    /// <summary>Opened from a car's page: the car is preselected.</summary>
    public async Task OnGetAsync(int? carId)
    {
        if (carId.HasValue) Repair.CarId = carId.Value;
        await RepairLists.LoadAsync(_db, ViewData, Repair);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Remove("Repair.Parts");
        if (!ModelState.IsValid)
        {
            await RepairLists.LoadAsync(_db, ViewData, Repair);
            return Page();
        }

        _db.Repairs.Add(Repair);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Repair #{Repair.Id} was created. Add the parts used below.";
        return RedirectToPage("./Details", new { id = Repair.Id });
    }
}

/// <summary>Select lists for the repair form.</summary>
public static class RepairLists
{
    public static async Task LoadAsync(ApplicationDbContext db, ViewDataDictionary viewData, Repair repair)
    {
        var cars = await db.Cars.OrderBy(c => c.Make).ThenBy(c => c.Model)
            .Select(c => new { c.Id, Name = c.Make + " " + c.Model + " · " + c.LicensePlate + " · " + c.Customer!.LastName })
            .ToListAsync();
        viewData["Cars"] = new SelectList(cars, "Id", "Name", repair.CarId);

        var mechanics = await db.Mechanics.OrderBy(m => m.LastName).ToListAsync();
        viewData["Mechanics"] = new SelectList(
            mechanics.Select(m => new { m.Id, Name = $"{m.FullName} · {m.Specialty} · {m.HourlyRate:0.00} €/h" }),
            "Id", "Name", repair.MechanicId);
    }
}
