using uni_cs_package_manager.Data;
using uni_cs_package_manager.Models.Enums;

namespace uni_cs_package_manager.Services;

public class PackageService
{
    public const int MaxDeliveryAttempts = 3;

    private static readonly IReadOnlyDictionary<PackageStatus, PackageStatus[]> AllowedTransitions =
        new Dictionary<PackageStatus, PackageStatus[]>
        {
            [PackageStatus.Registered] = [PackageStatus.Accepted],
            [PackageStatus.Accepted] = [PackageStatus.AtDepot],
            [PackageStatus.AtDepot] = [PackageStatus.OutForDelivery],
            [PackageStatus.OutForDelivery] = [PackageStatus.Delivered, PackageStatus.DeliveryFailed],
            [PackageStatus.DeliveryFailed] = [PackageStatus.OutForDelivery, PackageStatus.Returning],
            [PackageStatus.Returning] = [PackageStatus.Returned],
            [PackageStatus.Delivered] = [],
            [PackageStatus.Returned] = []
        };

    private readonly AppDbContext _dbContext;

    public PackageService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public static IReadOnlyCollection<PackageStatus> GetAllowedNextStatuses(PackageStatus currentStatus) =>
        AllowedTransitions.TryGetValue(currentStatus, out var next) ? next : [];
}
