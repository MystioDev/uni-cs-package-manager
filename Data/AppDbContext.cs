using Microsoft.EntityFrameworkCore;
using uni_cs_package_manager.Models;

namespace uni_cs_package_manager.Data;

public class AppDbContext : DbContext
{
    public const string DefaultConnectionString = "Data Source=packages.db";

    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Package> Packages => Set<Package>();
    public DbSet<NormalPackage> NormalPackages => Set<NormalPackage>();
    public DbSet<FragilePackage> FragilePackages => Set<FragilePackage>();
    public DbSet<RefrigeratedPackage> RefrigeratedPackages => Set<RefrigeratedPackage>();
    public DbSet<TrackingEntry> TrackingEntries => Set<TrackingEntry>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite(DefaultConnectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(200);
            entity.Property(c => c.Email).IsRequired().HasMaxLength(255);
            entity.Property(c => c.PhoneNumber).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<Package>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.TrackingNumber)
                .IsRequired()
                .HasMaxLength(32);

            entity.HasIndex(p => p.TrackingNumber)
                .IsUnique();

            entity.HasDiscriminator<string>("PackageType")
                .HasValue<NormalPackage>("Normal")
                .HasValue<FragilePackage>("Fragile")
                .HasValue<RefrigeratedPackage>("Refrigerated");

            entity.OwnsOne(p => p.DeliveryAddress, address =>
            {
                address.Property(a => a.PostalCode).IsRequired().HasMaxLength(20);
                address.Property(a => a.City).IsRequired().HasMaxLength(100);
                address.Property(a => a.StreetName).IsRequired().HasMaxLength(150);
                address.Property(a => a.StreetType).IsRequired().HasMaxLength(50);
                address.Property(a => a.HouseNumber).IsRequired().HasMaxLength(30);
                address.Property(a => a.AdditionalInfo).HasMaxLength(200);
            });

            entity.HasOne(p => p.Sender)
                .WithMany(c => c.SentPackages)
                .HasForeignKey(p => p.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.Recipient)
                .WithMany(c => c.ReceivedPackages)
                .HasForeignKey(p => p.RecipientId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<FragilePackage>(entity =>
        {
            entity.Property(p => p.HandlingInstructions)
                .IsRequired()
                .HasMaxLength(500);
        });

        modelBuilder.Entity<TrackingEntry>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Note).HasMaxLength(500);

            entity.HasOne(t => t.Package)
                .WithMany(p => p.TrackingHistory)
                .HasForeignKey(t => t.PackageId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
