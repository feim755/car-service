using CarService.Data;
using CarService.Helpers;
using CarService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Customers;

/// <summary>Customers list: search, filter by city, sort, page. Signed-in users only.</summary>
public class IndexModel : PageModel
{
    private const int PageSize = 5;
    private readonly ApplicationDbContext _db;
    public IndexModel(ApplicationDbContext db) => _db = db;

    public class Row
    {
        public Customer Customer { get; init; } = default!;
        public int CarCount { get; init; }
    }

    public PaginatedList<Row> Customers { get; set; } = default!;
    public SelectList Cities { get; set; } = default!;

    [BindProperty(SupportsGet = true)] public string? SortOrder { get; set; }
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    [BindProperty(SupportsGet = true)] public string? City { get; set; }
    [BindProperty(SupportsGet = true)] public int PageIndex { get; set; } = 1;

    public Dictionary<string, string?> Filters => new() { ["search"] = Search, ["city"] = City };

    public async Task OnGetAsync()
    {
        var cities = await _db.Customers.Select(c => c.City).Distinct().OrderBy(c => c).ToListAsync();
        Cities = new SelectList(cities, City);

        var query = _db.Customers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var s = $"%{Search.Trim()}%";
            query = query.Where(c => EF.Functions.Like(c.FirstName, s) || EF.Functions.Like(c.LastName, s)
                || EF.Functions.Like(c.Email, s) || EF.Functions.Like(c.Phone, s));
        }
        if (!string.IsNullOrEmpty(City))
            query = query.Where(c => c.City == City);

        var rows = query.Select(c => new Row { Customer = c, CarCount = c.Cars.Count() });

        rows = SortOrder switch
        {
            "name_desc" => rows.OrderByDescending(r => r.Customer.LastName).ThenByDescending(r => r.Customer.FirstName),
            "city" => rows.OrderBy(r => r.Customer.City).ThenBy(r => r.Customer.LastName),
            "city_desc" => rows.OrderByDescending(r => r.Customer.City).ThenBy(r => r.Customer.LastName),
            "since" => rows.OrderBy(r => r.Customer.RegisteredOn),
            "since_desc" => rows.OrderByDescending(r => r.Customer.RegisteredOn),
            "cars" => rows.OrderBy(r => r.CarCount).ThenBy(r => r.Customer.LastName),
            "cars_desc" => rows.OrderByDescending(r => r.CarCount).ThenBy(r => r.Customer.LastName),
            _ => rows.OrderBy(r => r.Customer.LastName).ThenBy(r => r.Customer.FirstName),
        };
        SortOrder ??= "name";

        Customers = await PaginatedList<Row>.CreateAsync(rows, PageIndex, PageSize);
    }
}
