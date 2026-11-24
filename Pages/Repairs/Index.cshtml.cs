using CarService.Data;
using CarService.Helpers;
using CarService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Repairs;

/// <summary>Repairs list: search, filter by status, mechanic and dates, sort, page.</summary>
public class IndexModel : PageModel
{
    private const int PageSize = 8;
    private readonly ApplicationDbContext _db;
    public IndexModel(ApplicationDbContext db) => _db = db;

    public PaginatedList<Repair> Repairs { get; set; } = default!;
    public SelectList Mechanics { get; set; } = default!;
    public Dictionary<RepairStatus, int> StatusCounts { get; set; } = new();

    [BindProperty(SupportsGet = true)] public string? SortOrder { get; set; }
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    [BindProperty(SupportsGet = true)] public RepairStatus? Status { get; set; }
    [BindProperty(SupportsGet = true)] public int? MechanicId { get; set; }
    [BindProperty(SupportsGet = true)] public DateTime? From { get; set; }
    [BindProperty(SupportsGet = true)] public DateTime? To { get; set; }
    [BindProperty(SupportsGet = true)] public int PageIndex { get; set; } = 1;

    public Dictionary<string, string?> Filters => new()
    {
        ["search"] = Search,
        ["status"] = Status?.ToString(),
        ["mechanicId"] = MechanicId?.ToString(),
        ["from"] = From?.ToString("yyyy-MM-dd"),
        ["to"] = To?.ToString("yyyy-MM-dd"),
    };

    public async Task OnGetAsync()
    {
        var mechanics = await _db.Mechanics.OrderBy(m => m.LastName)
            .Select(m => new { m.Id, Name = m.FirstName + " " + m.LastName }).ToListAsync();
        Mechanics = new SelectList(mechanics, "Id", "Name", MechanicId);

        var statusRows = await _db.Repairs.GroupBy(r => r.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() }).ToListAsync();
        StatusCounts = statusRows.ToDictionary(x => x.Status, x => x.Count);

        var query = _db.Repairs.AsNoTracking()
            .Include(r => r.Car).ThenInclude(c => c!.Customer)
            .Include(r => r.Mechanic)
            .Include(r => r.Parts)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var s = $"%{Search.Trim()}%";
            query = query.Where(r => EF.Functions.Like(r.Description, s) || EF.Functions.Like(r.Car!.LicensePlate, s)
                || EF.Functions.Like(r.Car.Make, s) || EF.Functions.Like(r.Car.Model, s));
        }
        if (Status.HasValue) query = query.Where(r => r.Status == Status.Value);
        if (MechanicId.HasValue) query = query.Where(r => r.MechanicId == MechanicId.Value);
        if (From.HasValue) query = query.Where(r => r.DateIn >= From.Value.Date);
        if (To.HasValue) query = query.Where(r => r.DateIn <= To.Value.Date);

        query = SortOrder switch
        {
            "date" => query.OrderBy(r => r.DateIn).ThenBy(r => r.Id),
            "car" => query.OrderBy(r => r.Car!.Make).ThenBy(r => r.Car!.Model),
            "car_desc" => query.OrderByDescending(r => r.Car!.Make).ThenByDescending(r => r.Car!.Model),
            "mechanic" => query.OrderBy(r => r.Mechanic!.LastName),
            "mechanic_desc" => query.OrderByDescending(r => r.Mechanic!.LastName),
            "status" => query.OrderBy(r => r.Status).ThenByDescending(r => r.DateIn),
            "status_desc" => query.OrderByDescending(r => r.Status).ThenByDescending(r => r.DateIn),
            "hours" => query.OrderBy(r => r.LaborHours),
            "hours_desc" => query.OrderByDescending(r => r.LaborHours),
            _ => query.OrderByDescending(r => r.DateIn).ThenByDescending(r => r.Id),
        };
        SortOrder ??= "date_desc";

        Repairs = await PaginatedList<Repair>.CreateAsync(query.AsSplitQuery(), PageIndex, PageSize);
    }
}
