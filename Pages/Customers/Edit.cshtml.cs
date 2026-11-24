using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Customers;

[Authorize(Roles = SeedData.AdminRole)]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public EditModel(ApplicationDbContext db) => _db = db;

    [BindProperty]
    public Customer Customer { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        var customer = await _db.Customers.FindAsync(id);
        if (customer == null) return NotFound();
        Customer = customer;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Remove("Customer.Cars");
        if (await _db.Customers.AnyAsync(c => c.Email == Customer.Email && c.Id != Customer.Id))
            ModelState.AddModelError("Customer.Email", "Another customer already has this email.");
        if (!ModelState.IsValid) return Page();

        _db.Attach(Customer).State = EntityState.Modified;
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _db.Customers.AnyAsync(c => c.Id == Customer.Id)) return NotFound();
            throw;
        }
        TempData["Message"] = $"Customer {Customer.FullName} was saved.";
        return RedirectToPage("./Details", new { id = Customer.Id });
    }
}
