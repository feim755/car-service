using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarService.Models;

/// <summary>A mechanic who carries out repairs.</summary>
public class Mechanic
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    [Display(Name = "First name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    [Display(Name = "Last name")]
    public string LastName { get; set; } = string.Empty;

    public Specialty Specialty { get; set; }

    [Required, StringLength(20)]
    [RegularExpression(@"^\+?[0-9 ]{6,20}$", ErrorMessage = "Enter a valid phone number.")]
    public string Phone { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Hired on")]
    public DateTime HireDate { get; set; } = DateTime.Today;

    [Range(1, 500)]
    [DataType(DataType.Currency)]
    [Display(Name = "Hourly rate")]
    public decimal HourlyRate { get; set; }

    public ICollection<Repair> Repairs { get; set; } = new List<Repair>();

    [Display(Name = "Name")]
    public string FullName => $"{FirstName} {LastName}";
}
