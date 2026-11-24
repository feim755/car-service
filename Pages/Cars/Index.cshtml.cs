using CarService.Data;
using CarService.Helpers;
using CarService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Cars;

/// <summary>Cars list: search, filter by fuel and owner, sort, page.</summary>
public class IndexModel : PageModel
{
    private const int PageSize = 6;
    private readonly ApplicationDbContext _db;
    public IndexModel(ApplicationDbContext db) => _db = db;

    public class Row
    {
        public Car Car { get; init; } = default!;
        public string OwnerName { get; init; } = string.Empty;
        public int RepairCount { get; init; }
    }

    public PaginatedList<Row> Cars { get; set; } = default!;
    public SelectList Owners { get; set; } = default!;

    [BindProperty(SupportsGet = true)] public string? SortOrder { get; set; }
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    [BindProperty(SupportsGet = true)] public FuelType? Fuel { get; set; }
    [BindProperty(SupportsGet = true)] public int? OwnerId { get; set; }
    [BindProperty(SupportsGet = true)] public int PageIndex { get; set; } = 1;

    public Dictionary<string, string?> Filters => new()
    {
        ["search"] = Search,
        ["fuel"] = Fuel?.ToString(),
        ["ownerId"] = OwnerId?.ToString(),
    };

    public async Task OnGetAsync()
    {
        var owners = await _db.Customers.OrderBy(c => c.LastName).ThenBy(c => c.FirstName)
            .Select(c => new { c.Id, Name = c.FirstName + " " + c.LastName }).ToListAsync();
        Owners = new SelectList(owners, "Id", "Name", OwnerId);

        var query = _db.Cars.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var s = $"%{Search.Trim()}%";
            query = query.Where(c => EF.Functions.Like(c.Make, s) || EF.Functions.Like(c.Model, s)
                || EF.Functions.Like(c.LicensePlate, s));
        }
        if (Fuel.HasValue) query = query.Where(c => c.FuelType == Fuel.Value);
        if (OwnerId.HasValue) query = query.Where(c => c.CustomerId == OwnerId.Value);

        var rows = query.Select(c => new Row
        {
            Car = c,
            OwnerName = c.Customer!.FirstName + " " + c.Customer.LastName,
            RepairCount = c.Repairs.Count(),
        });

        rows = SortOrder switch
        {
            "car_desc" => rows.OrderByDescending(r => r.Car.Make).ThenByDescending(r => r.Car.Model),
            "plate" => rows.OrderBy(r => r.Car.LicensePlate),
            "plate_desc" => rows.OrderByDescending(r => r.Car.LicensePlate),
            "year" => rows.OrderBy(r => r.Car.Year),
            "year_desc" => rows.OrderByDescending(r => r.Car.Year),
            "mileage" => rows.OrderBy(r => r.Car.Mileage),
            "mileage_desc" => rows.OrderByDescending(r => r.Car.Mileage),
            "owner" => rows.OrderBy(r => r.OwnerName),
            "owner_desc" => rows.OrderByDescending(r => r.OwnerName),
            _ => rows.OrderBy(r => r.Car.Make).ThenBy(r => r.Car.Model),
        };
        SortOrder ??= "car";

        Cars = await PaginatedList<Row>.CreateAsync(rows, PageIndex, PageSize);
    }
}
