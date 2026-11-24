using System.ComponentModel.DataAnnotations;

namespace CarService.Models;

/// <summary>A repair order: one car, one responsible mechanic, the parts used.</summary>
public class Repair : IValidatableObject
{
    public int Id { get; set; }

    [Display(Name = "Car")]
    public int CarId { get; set; }
    public Car? Car { get; set; }

    [Display(Name = "Mechanic")]
    public int MechanicId { get; set; }
    public Mechanic? Mechanic { get; set; }

    [Required, StringLength(300)]
    [Display(Name = "Problem / work")]
    public string Description { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Date in")]
    public DateTime DateIn { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Date out")]
    public DateTime? DateOut { get; set; }

    public RepairStatus Status { get; set; } = RepairStatus.Pending;

    [Range(0, 200)]
    [Display(Name = "Labour hours")]
    public decimal LaborHours { get; set; }

    public ICollection<Part> Parts { get; set; } = new List<Part>();

    /// <summary>Labour hours x the mechanic's hourly rate (needs Mechanic loaded).</summary>
    [Display(Name = "Labour")]
    public decimal LaborCost => LaborHours * (Mechanic?.HourlyRate ?? 0);

    [Display(Name = "Parts")]
    public decimal PartsCost => Parts.Sum(p => p.Total);

    [Display(Name = "Total")]
    public decimal TotalCost => LaborCost + PartsCost;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DateOut.HasValue && DateOut.Value.Date < DateIn.Date)
            yield return new ValidationResult("Date out cannot be before date in.", new[] { nameof(DateOut) });
        if (Status == RepairStatus.Completed && !DateOut.HasValue)
            yield return new ValidationResult("A completed repair needs a date out.", new[] { nameof(DateOut) });
    }
}
