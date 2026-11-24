using CarService.Data;
using CarService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarService.Pages.Repairs;

[Authorize(Roles = SeedData.AdminRole)]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public EditModel(ApplicationDbContext db) => _db = db;

    [BindProperty]
    public Repair Repair { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        var repair = await _db.Repairs.FindAsync(id);
        if (repair == null) return NotFound();
        Repair = repair;
        await RepairLists.LoadAsync(_db, ViewData, Repair);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Remove("Repair.Parts");
        if (!ModelState.IsValid)
        {
            await RepairLists.LoadAsync(_db, ViewData, Repair);
            return Page();
        }

        _db.Attach(Repair).State = EntityState.Modified;
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _db.Repairs.AnyAsync(r => r.Id == Repair.Id)) return NotFound();
            throw;
        }
        TempData["Message"] = $"Repair #{Repair.Id} was saved.";
        return RedirectToPage("./Details", new { id = Repair.Id });
    }
}
