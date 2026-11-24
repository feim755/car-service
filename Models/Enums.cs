using System.ComponentModel.DataAnnotations;

namespace CarService.Models;

public enum FuelType
{
    Petrol,
    Diesel,
    Hybrid,
    Electric,
    [Display(Name = "LPG")] Lpg
}

public enum Specialty
{
    Engine,
    Electrical,
    Suspension,
    Bodywork,
    Diagnostics,
    Tyres
}

public enum RepairStatus
{
    Pending,
    [Display(Name = "In progress")] InProgress,
    Completed,
    Cancelled
}

public static class EnumExtensions
{
    /// <summary>Returns the [Display(Name)] of an enum value, or its name.</summary>
    public static string DisplayName(this Enum value)
    {
        var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
        var attr = member?.GetCustomAttributes(typeof(DisplayAttribute), false).FirstOrDefault() as DisplayAttribute;
        return attr?.GetName() ?? value.ToString();
    }
}
