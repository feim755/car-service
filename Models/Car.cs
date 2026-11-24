using System.ComponentModel.DataAnnotations;

namespace CarService.Models;

/// <summary>A car that belongs to a customer.</summary>
public class Car
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string Make { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Model { get; set; } = string.Empty;

    [Range(1950, 2027)]
    public int Year { get; set; } = DateTime.Today.Year;

    [Required, StringLength(10)]
    [Display(Name = "License plate")]
    [RegularExpression(@"^[A-Za-z]{1,2} ?[0-9]{4} ?[A-Za-z]{2}$", ErrorMessage = "Use the format CA 1234 AB.")]
    public string LicensePlate { get; set; } = string.Empty;

    [Display(Name = "Fuel")]
    public FuelType FuelType { get; set; }

    [Range(0, 2_000_000)]
    [Display(Name = "Mileage (km)")]
    public int Mileage { get; set; }

    [Display(Name = "Owner")]
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public ICollection<Repair> Repairs { get; set; } = new List<Repair>();

    [Display(Name = "Car")]
    public string Title => $"{Make} {Model} ({LicensePlate})";
}
