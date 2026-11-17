namespace uni_cs_package_manager.Models;

public class DeliveryAddress
{
    public string PostalCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string StreetName { get; set; } = string.Empty;
    public string StreetType { get; set; } = string.Empty;
    public string HouseNumber { get; set; } = string.Empty;
    public string? AdditionalInfo { get; set; }

    public override string ToString()
    {
        string baseAddress = $"{PostalCode} {City}, {StreetName} {StreetType} {HouseNumber}";
        return string.IsNullOrWhiteSpace(AdditionalInfo)
            ? baseAddress
            : $"{baseAddress} ({AdditionalInfo})";
    }
}
