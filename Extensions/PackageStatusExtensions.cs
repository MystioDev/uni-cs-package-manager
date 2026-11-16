using uni_cs_package_manager.Models.Enums;

namespace uni_cs_package_manager.Extensions;

public static class PackageStatusExtensions
{
    public static bool IsTerminal(this PackageStatus status) =>
        status is PackageStatus.Delivered or PackageStatus.Returned;

    public static string ToHungarianLabel(this PackageStatus status) => status switch
    {
        PackageStatus.Registered => "Feladva",
        PackageStatus.Accepted => "Átvéve",
        PackageStatus.AtDepot => "Elosztóközpontban",
        PackageStatus.OutForDelivery => "Kiszállítás alatt",
        PackageStatus.DeliveryFailed => "Sikertelen kézbesítés",
        PackageStatus.Delivered => "Kézbesítve",
        PackageStatus.Returning => "Visszaküldés alatt",
        PackageStatus.Returned => "Visszaküldve",
        _ => status.ToString()
    };
}
