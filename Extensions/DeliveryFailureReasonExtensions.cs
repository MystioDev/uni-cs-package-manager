using uni_cs_package_manager.Models.Enums;

namespace uni_cs_package_manager.Extensions;

public static class DeliveryFailureReasonExtensions
{
    public static string ToHungarianLabel(this DeliveryFailureReason reason) => reason switch
    {
        DeliveryFailureReason.RecipientNotAvailable => "A címzett nem volt elérhető",
        DeliveryFailureReason.AddressNotFound => "A cím nem volt megtalálható",
        DeliveryFailureReason.RecipientRefused => "A címzett megtagadta az átvételt",
        _ => reason.ToString()
    };
}
