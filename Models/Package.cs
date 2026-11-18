using uni_cs_package_manager.Models.Enums;

namespace uni_cs_package_manager.Models;

public abstract class Package
{
    public int Id { get; set; }
    public string TrackingNumber { get; set; } = string.Empty;

    public int SenderId { get; set; }
    public Customer Sender { get; set; } = null!;

    public int RecipientId { get; set; }
    public Customer Recipient { get; set; } = null!;

    public DeliveryAddress DeliveryAddress { get; set; } = new();

    public double WeightKg { get; set; }
    public DateTime CreatedAt { get; set; }
    public PackageStatus Status { get; set; } = PackageStatus.Registered;

    public ICollection<TrackingEntry> TrackingHistory { get; set; } = new List<TrackingEntry>();

    public abstract string PackageTypeLabel { get; }
    public virtual string? SpecialDetails => null;
}
