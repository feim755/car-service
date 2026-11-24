using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages;

/// <summary>Home page: figures, links to every part of the app, latest repairs for signed-in users.</summary>
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public IndexModel(ApplicationDbContext db) => _db = db;

    public int Customers { get; set; }
    public int Cars { get; set; }
    public int Mechanics { get; set; }
    public int OpenRepairs { get; set; }
    public decimal RevenueThisYear { get; set; }
    public List<Repair> LatestRepairs { get; set; } = new();

    public async Task OnGetAsync()
    {
        Customers = await _db.Customers.CountAsync();
        Cars = await _db.Cars.CountAsync();
        Mechanics = await _db.Mechanics.CountAsync();
        OpenRepairs = await _db.Repairs.CountAsync(r => r.Status == RepairStatus.Pending || r.Status == RepairStatus.InProgress);

        if (User.Identity?.IsAuthenticated == true)
        {
            var yearStart = new DateTime(DateTime.Today.Year, 1, 1);
            var completed = await _db.Repairs.AsNoTracking()
                .Include(r => r.Mechanic).Include(r => r.Parts)
                .Where(r => r.Status == RepairStatus.Completed && r.DateOut >= yearStart)
                .ToListAsync();
            RevenueThisYear = completed.Sum(r => r.TotalCost);

            LatestRepairs = await _db.Repairs.AsNoTracking()
                .Include(r => r.Car).Include(r => r.Mechanic)
                .OrderByDescending(r => r.DateIn).ThenByDescending(r => r.Id)
                .Take(5).ToListAsync();
        }
    }
}
