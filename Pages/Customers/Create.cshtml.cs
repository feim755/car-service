using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Customers;

[Authorize(Roles = SeedData.AdminRole)]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public CreateModel(ApplicationDbContext db) => _db = db;

    [BindProperty]
    public Customer Customer { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Remove("Customer.Cars");
        if (await _db.Customers.AnyAsync(c => c.Email == Customer.Email))
            ModelState.AddModelError("Customer.Email", "A customer with this email already exists.");
        if (!ModelState.IsValid) return Page();

        _db.Customers.Add(Customer);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Customer {Customer.FullName} was added. Now add the customer's car.";
        return RedirectToPage("./Details", new { id = Customer.Id });
    }
}
