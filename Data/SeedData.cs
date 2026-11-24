using CarService.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CarService.Data;

/// <summary>Creates the database, the two roles, two users and test data.</summary>
public static class SeedData
{
    public const string AdminRole = "Admin";
    public const string UserRole = "User";

    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();

        // Use migrations when the project has them, otherwise create the tables from the model.
        if (db.Database.GetMigrations().Any())
            await db.Database.MigrateAsync();
        else
            await db.Database.EnsureCreatedAsync();

        await SeedUsersAsync(services);

        if (await db.Customers.AnyAsync()) return;

        var customers = new[]
        {
            new Customer { FirstName = "Ivan", LastName = "Petrov", Phone = "0888123456", Email = "ivan.petrov@mail.bg", City = "Sofia", RegisteredOn = new DateTime(2023, 3, 14) },
            new Customer { FirstName = "Maria", LastName = "Georgieva", Phone = "0899765432", Email = "maria.georgieva@abv.bg", City = "Plovdiv", RegisteredOn = new DateTime(2023, 9, 2) },
            new Customer { FirstName = "Georgi", LastName = "Dimitrov", Phone = "0877554433", Email = "g.dimitrov@gmail.com", City = "Varna", RegisteredOn = new DateTime(2024, 1, 20) },
            new Customer { FirstName = "Elena", LastName = "Koleva", Phone = "0886112233", Email = "elena.koleva@mail.bg", City = "Sofia", RegisteredOn = new DateTime(2024, 6, 5) },
            new Customer { FirstName = "Petar", LastName = "Marinov", Phone = "0895001122", Email = "p.marinov@abv.bg", City = "Burgas", RegisteredOn = new DateTime(2024, 11, 11) },
            new Customer { FirstName = "Nikolay", LastName = "Stoyanov", Phone = "0878909090", Email = "n.stoyanov@gmail.com", City = "Ruse", RegisteredOn = new DateTime(2025, 2, 17) },
            new Customer { FirstName = "Desislava", LastName = "Ivanova", Phone = "0884445566", Email = "desi.ivanova@mail.bg", City = "Sofia", RegisteredOn = new DateTime(2025, 5, 30) },
        };
        db.Customers.AddRange(customers);

        var mechanics = new[]
        {
            new Mechanic { FirstName = "Stefan", LastName = "Todorov", Specialty = Specialty.Engine, Phone = "0888300100", HireDate = new DateTime(2015, 4, 1), HourlyRate = 45 },
            new Mechanic { FirstName = "Hristo", LastName = "Angelov", Specialty = Specialty.Electrical, Phone = "0888300200", HireDate = new DateTime(2018, 9, 15), HourlyRate = 50 },
            new Mechanic { FirstName = "Dimitar", LastName = "Nikolov", Specialty = Specialty.Suspension, Phone = "0888300300", HireDate = new DateTime(2020, 2, 10), HourlyRate = 40 },
            new Mechanic { FirstName = "Viktor", LastName = "Popov", Specialty = Specialty.Bodywork, Phone = "0888300400", HireDate = new DateTime(2019, 6, 3), HourlyRate = 42 },
            new Mechanic { FirstName = "Kalina", LastName = "Hristova", Specialty = Specialty.Diagnostics, Phone = "0888300500", HireDate = new DateTime(2022, 1, 17), HourlyRate = 55 },
            new Mechanic { FirstName = "Ognyan", LastName = "Yordanov", Specialty = Specialty.Tyres, Phone = "0888300600", HireDate = new DateTime(2023, 5, 8), HourlyRate = 35 },
        };
        db.Mechanics.AddRange(mechanics);

        Car C(int owner, string make, string model, int year, string plate, FuelType fuel, int km) =>
            new() { Customer = customers[owner], Make = make, Model = model, Year = year, LicensePlate = plate, FuelType = fuel, Mileage = km };

        var cars = new[]
        {
            C(0, "Volkswagen", "Golf", 2016, "CA 1234 AB", FuelType.Diesel, 184000),
            C(0, "Toyota", "Yaris", 2021, "CA 7781 KM", FuelType.Hybrid, 42000),
            C(1, "Opel", "Astra", 2014, "PB 4521 TT", FuelType.Petrol, 211000),
            C(2, "BMW", "320d", 2018, "B 9090 HX", FuelType.Diesel, 156000),
            C(3, "Skoda", "Octavia", 2019, "CB 3344 PA", FuelType.Lpg, 128500),
            C(3, "Tesla", "Model 3", 2022, "CB 0022 EE", FuelType.Electric, 35000),
            C(4, "Renault", "Clio", 2017, "A 5566 KB", FuelType.Petrol, 98000),
            C(5, "Ford", "Focus", 2015, "P 1212 AC", FuelType.Diesel, 230400),
            C(6, "Hyundai", "Tucson", 2023, "CA 9001 HB", FuelType.Hybrid, 21000),
            C(1, "Dacia", "Duster", 2020, "PB 8800 MB", FuelType.Lpg, 87600),
        };
        db.Cars.AddRange(cars);

        Repair R(int car, int mech, string text, DateTime dateIn, DateTime? dateOut, RepairStatus status, decimal hours, params (string name, int qty, decimal price)[] parts)
        {
            var r = new Repair { Car = cars[car], Mechanic = mechanics[mech], Description = text, DateIn = dateIn, DateOut = dateOut, Status = status, LaborHours = hours };
            foreach (var p in parts) r.Parts.Add(new Part { Name = p.name, Quantity = p.qty, UnitPrice = p.price });
            return r;
        }

        var today = DateTime.Today;
        db.Repairs.AddRange(
            R(0, 0, "Timing belt and water pump replacement", new DateTime(2025, 3, 10), new DateTime(2025, 3, 12), RepairStatus.Completed, 5.5m,
                ("Timing belt kit", 1, 210m), ("Water pump", 1, 95m), ("Coolant 5 l", 1, 28m)),
            R(0, 4, "Engine warning light, diagnostics", today.AddDays(-2), null, RepairStatus.InProgress, 1.5m,
                ("Lambda sensor", 1, 120m)),
            R(1, 5, "Seasonal tyre change", new DateTime(2025, 11, 3), new DateTime(2025, 11, 3), RepairStatus.Completed, 1m),
            R(2, 2, "Front shock absorbers knocking", new DateTime(2025, 6, 18), new DateTime(2025, 6, 19), RepairStatus.Completed, 3m,
                ("Shock absorber front", 2, 85m), ("Top mount", 2, 32m)),
            R(3, 1, "Battery drains overnight", new DateTime(2025, 9, 1), new DateTime(2025, 9, 2), RepairStatus.Completed, 2.5m,
                ("Battery 74 Ah", 1, 190m)),
            R(3, 0, "Oil and filters service", today.AddDays(-1), null, RepairStatus.Pending, 1m,
                ("Engine oil 5W-30, 5 l", 1, 75m), ("Oil filter", 1, 18m), ("Air filter", 1, 22m)),
            R(4, 0, "LPG system service", new DateTime(2025, 4, 22), new DateTime(2025, 4, 22), RepairStatus.Completed, 2m,
                ("LPG filter", 2, 15m)),
            R(5, 4, "Software and brake check before trip", new DateTime(2025, 7, 5), new DateTime(2025, 7, 5), RepairStatus.Completed, 1m),
            R(6, 3, "Rear bumper repair and paint", new DateTime(2025, 10, 14), new DateTime(2025, 10, 17), RepairStatus.Completed, 8m,
                ("Paint and materials", 1, 160m), ("Bumper clips", 6, 2.5m)),
            R(7, 2, "Clutch slipping", today.AddDays(-5), null, RepairStatus.InProgress, 6m,
                ("Clutch kit", 1, 340m), ("Flywheel", 1, 420m)),
            R(8, 5, "Wheel alignment", new DateTime(2025, 12, 2), new DateTime(2025, 12, 2), RepairStatus.Completed, 0.5m),
            R(9, 1, "Headlight not working", today, null, RepairStatus.Pending, 0.5m),
            R(2, 0, "Overheating, cancelled by customer", new DateTime(2025, 8, 11), null, RepairStatus.Cancelled, 0m)
        );

        await db.SaveChangesAsync();
    }

    private static async Task SeedUsersAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        foreach (var role in new[] { AdminRole, UserRole })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        await EnsureUserAsync(userManager, "admin@carservice.bg", "Admin123!", AdminRole);
        // Same email as the customer Ivan Petrov, so "My garage" shows his cars.
        await EnsureUserAsync(userManager, "ivan.petrov@mail.bg", "User123!", UserRole);
    }

    private static async Task EnsureUserAsync(UserManager<IdentityUser> userManager, string email, string password, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }
        if (!await userManager.IsInRoleAsync(user, role))
            await userManager.AddToRoleAsync(user, role);
    }
}
