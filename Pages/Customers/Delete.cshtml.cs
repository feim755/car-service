using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Customers;

[Authorize(Roles = SeedData.AdminRole)]
public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public DeleteModel(ApplicationDbContext db) => _db = db;

    public Customer Customer { get; set; } = default!;
    public int CarCount { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        var customer = await _db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        if (customer == null) return NotFound();
        Customer = customer;
        CarCount = await _db.Cars.CountAsync(c => c.CustomerId == id);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id == null) return NotFound();
        var customer = await _db.Customers.FindAsync(id);
        if (customer == null) return NotFound();

        if (await _db.Cars.AnyAsync(c => c.CustomerId == id))
        {
            TempData["Error"] = $"{customer.FullName} has cars and cannot be deleted. Delete the cars first.";
            return RedirectToPage("./Details", new { id });
        }

        _db.Customers.Remove(customer);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Customer {customer.FullName} was deleted.";
        return RedirectToPage("./Index");
    }
}
