using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages;

/// <summary>Registered users only: the cars of the customer whose email matches the signed-in account.</summary>
public class MyGarageModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public MyGarageModel(ApplicationDbContext db) => _db = db;

    public Customer? Customer { get; set; }

    public async Task OnGetAsync()
    {
        var email = User.Identity?.Name ?? "";
        Customer = await _db.Customers.AsNoTracking()
            .Include(c => c.Cars).ThenInclude(car => car.Repairs).ThenInclude(r => r.Mechanic)
            .Include(c => c.Cars).ThenInclude(car => car.Repairs).ThenInclude(r => r.Parts)
            .AsSplitQuery()
            .FirstOrDefaultAsync(c => c.Email == email);
    }
}
