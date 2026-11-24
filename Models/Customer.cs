using System.ComponentModel.DataAnnotations;

namespace CarService.Models;

/// <summary>An owner of one or more cars.</summary>
public class Customer
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    [Display(Name = "First name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    [Display(Name = "Last name")]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(20)]
    [RegularExpression(@"^\+?[0-9 ]{6,20}$", ErrorMessage = "Enter a valid phone number.")]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(100), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string City { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Customer since")]
    public DateTime RegisteredOn { get; set; } = DateTime.Today;

    public ICollection<Car> Cars { get; set; } = new List<Car>();

    [Display(Name = "Name")]
    public string FullName => $"{FirstName} {LastName}";
}
