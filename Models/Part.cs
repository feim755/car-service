using System.ComponentModel.DataAnnotations;

namespace CarService.Models;

/// <summary>A spare part used in a repair (detail of Repair).</summary>
public class Part
{
    public int Id { get; set; }

    public int RepairId { get; set; }
    public Repair? Repair { get; set; }

    [Required, StringLength(80)]
    [Display(Name = "Part")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 100)]
    public int Quantity { get; set; } = 1;

    [Range(0.01, 100000)]
    [DataType(DataType.Currency)]
    [Display(Name = "Unit price")]
    public decimal UnitPrice { get; set; }

    [Display(Name = "Total")]
    public decimal Total => Quantity * UnitPrice;
}
