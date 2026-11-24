using CarService.Data;
using CarService.Helpers;
using CarService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Mechanics;

/// <summary>Public list of mechanics: search, filter by specialty, sort, page.</summary>
[AllowAnonymous]
public class IndexModel : PageModel
{
    private const int PageSize = 5;
    private readonly ApplicationDbContext _db;

    public IndexModel(ApplicationDbContext db) => _db = db;

    public class Row
    {
        public Mechanic Mechanic { get; init; } = default!;
        public int RepairCount { get; init; }
        public int OpenRepairs { get; init; }
    }

    public PaginatedList<Row> Mechanics { get; set; } = default!;

    [BindProperty(SupportsGet = true)] public string? SortOrder { get; set; }
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    [BindProperty(SupportsGet = true)] public Specialty? Specialty { get; set; }
    [BindProperty(SupportsGet = true)] public int PageIndex { get; set; } = 1;

    public Dictionary<string, string?> Filters => new()
    {
        ["search"] = Search,
        ["specialty"] = Specialty?.ToString(),
    };

    public async Task OnGetAsync()
    {
        var query = _db.Mechanics.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var s = $"%{Search.Trim()}%";
            query = query.Where(m => EF.Functions.Like(m.FirstName, s) || EF.Functions.Like(m.LastName, s) || EF.Functions.Like(m.Phone, s));
        }
        if (Specialty.HasValue)
            query = query.Where(m => m.Specialty == Specialty.Value);

        var rows = query.Select(m => new Row
        {
            Mechanic = m,
            RepairCount = m.Repairs.Count(),
            OpenRepairs = m.Repairs.Count(r => r.Status == RepairStatus.Pending || r.Status == RepairStatus.InProgress),
        });

        rows = SortOrder switch
        {
            "name_desc" => rows.OrderByDescending(r => r.Mechanic.LastName).ThenByDescending(r => r.Mechanic.FirstName),
            "specialty" => rows.OrderBy(r => r.Mechanic.Specialty).ThenBy(r => r.Mechanic.LastName),
            "specialty_desc" => rows.OrderByDescending(r => r.Mechanic.Specialty).ThenBy(r => r.Mechanic.LastName),
            "hired" => rows.OrderBy(r => r.Mechanic.HireDate),
            "hired_desc" => rows.OrderByDescending(r => r.Mechanic.HireDate),
            "rate" => rows.OrderBy(r => r.Mechanic.HourlyRate),
            "rate_desc" => rows.OrderByDescending(r => r.Mechanic.HourlyRate),
            "repairs" => rows.OrderBy(r => r.RepairCount),
            "repairs_desc" => rows.OrderByDescending(r => r.RepairCount),
            _ => rows.OrderBy(r => r.Mechanic.LastName).ThenBy(r => r.Mechanic.FirstName),
        };
        SortOrder ??= "name";

        Mechanics = await PaginatedList<Row>.CreateAsync(rows, PageIndex, PageSize);
    }
}
