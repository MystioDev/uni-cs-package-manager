using uni_cs_package_manager.Models.Enums;

namespace uni_cs_package_manager.Models;

public class TrackingEntry
{
    public int Id { get; set; }

    public int PackageId { get; set; }
    public Package Package { get; set; } = null!;

    public PackageStatus Status { get; set; }
    public DateTime Timestamp { get; set; }
    public string? Note { get; set; }
    public DeliveryFailureReason? FailureReason { get; set; }
}
