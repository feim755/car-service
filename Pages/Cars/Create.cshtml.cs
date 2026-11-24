using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Cars;

[Authorize(Roles = SeedData.AdminRole)]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public CreateModel(ApplicationDbContext db) => _db = db;

    [BindProperty]
    public Car Car { get; set; } = new();

    /// <summary>Opened from a customer's page: the owner is preselected.</summary>
    public async Task OnGetAsync(int? customerId)
    {
        if (customerId.HasValue) Car.CustomerId = customerId.Value;
        await LoadOwnersAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Remove("Car.Repairs");
        Car.LicensePlate = CarRules.NormalizePlate(Car.LicensePlate);
        if (await _db.Cars.AnyAsync(c => c.LicensePlate == Car.LicensePlate))
            ModelState.AddModelError("Car.LicensePlate", "A car with this license plate already exists.");
        if (!await _db.Customers.AnyAsync(c => c.Id == Car.CustomerId))
            ModelState.AddModelError("Car.CustomerId", "Choose the owner.");
        if (!ModelState.IsValid)
        {
            await LoadOwnersAsync();
            return Page();
        }

        _db.Cars.Add(Car);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"{Car.Make} {Car.Model} ({Car.LicensePlate}) was added.";
        return RedirectToPage("./Details", new { id = Car.Id });
    }

    private async Task LoadOwnersAsync() =>
        ViewData["Owners"] = await CarRules.OwnersAsync(_db, Car.CustomerId);
}

/// <summary>Helpers shared by the car pages.</summary>
public static class CarRules
{
    /// <summary>"ca1234ab" -> "CA 1234 AB".</summary>
    public static string NormalizePlate(string? plate)
    {
        var s = new string((plate ?? "").ToUpperInvariant().Where(char.IsLetterOrDigit).ToArray());
        var digits = s.IndexOfAny("0123456789".ToCharArray());
        if (digits <= 0 || s.Length < digits + 6) return (plate ?? "").Trim().ToUpperInvariant();
        return $"{s[..digits]} {s.Substring(digits, 4)} {s[(digits + 4)..]}";
    }

    public static async Task<SelectList> OwnersAsync(ApplicationDbContext db, int? selected)
    {
        var owners = await db.Customers.OrderBy(c => c.LastName).ThenBy(c => c.FirstName)
            .Select(c => new { c.Id, Name = c.FirstName + " " + c.LastName + " · " + c.Phone }).ToListAsync();
        return new SelectList(owners, "Id", "Name", selected);
    }
}
