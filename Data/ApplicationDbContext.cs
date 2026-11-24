using CarService.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CarService.Data;

/// <summary>Entity model: Identity tables + the 5 tables of the car service.</summary>
public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<Mechanic> Mechanics => Set<Mechanic>();
    public DbSet<Repair> Repairs => Set<Repair>();
    public DbSet<Part> Parts => Set<Part>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Customer>().HasIndex(c => c.Email).IsUnique();
        builder.Entity<Car>().HasIndex(c => c.LicensePlate).IsUnique();

        // Customer 1 - N Car: a customer with cars cannot be deleted.
        builder.Entity<Car>()
            .HasOne(c => c.Customer).WithMany(c => c.Cars)
            .HasForeignKey(c => c.CustomerId).OnDelete(DeleteBehavior.Restrict);

        // Car 1 - N Repair: a car with repairs cannot be deleted.
        builder.Entity<Repair>()
            .HasOne(r => r.Car).WithMany(c => c.Repairs)
            .HasForeignKey(r => r.CarId).OnDelete(DeleteBehavior.Restrict);

        // Mechanic 1 - N Repair: a mechanic with repairs cannot be deleted.
        builder.Entity<Repair>()
            .HasOne(r => r.Mechanic).WithMany(m => m.Repairs)
            .HasForeignKey(r => r.MechanicId).OnDelete(DeleteBehavior.Restrict);

        // Repair 1 - N Part: parts are deleted together with their repair.
        builder.Entity<Part>()
            .HasOne(p => p.Repair).WithMany(r => r.Parts)
            .HasForeignKey(p => p.RepairId).OnDelete(DeleteBehavior.Cascade);

        // Enums are stored as text, so the database is readable.
        builder.Entity<Car>().Property(c => c.FuelType).HasConversion<string>().HasMaxLength(20);
        builder.Entity<Mechanic>().Property(m => m.Specialty).HasConversion<string>().HasMaxLength(20);
        builder.Entity<Repair>().Property(r => r.Status).HasConversion<string>().HasMaxLength(20);

        // SQLite cannot sort by decimal, so money is stored as REAL.
        builder.Entity<Mechanic>().Property(m => m.HourlyRate).HasConversion<double>();
        builder.Entity<Repair>().Property(r => r.LaborHours).HasConversion<double>();
        builder.Entity<Part>().Property(p => p.UnitPrice).HasConversion<double>();
    }
}
