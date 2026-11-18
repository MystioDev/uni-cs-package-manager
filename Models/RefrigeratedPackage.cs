namespace uni_cs_package_manager.Models;

public class RefrigeratedPackage : Package
{
    public const double MaxWeightKg = 20.0;
    public const double MinAllowedTemperatureCelsius = -30.0;
    public const double MaxAllowedTemperatureCelsius = 20.0;

    public double MinTemperatureCelsius { get; set; }
    public double MaxTemperatureCelsius { get; set; }

    public override string PackageTypeLabel => "Hűtést igénylő";
    public override string SpecialDetails =>
        $"Tárolási hőmérséklet: {MinTemperatureCelsius:0.##} °C .. {MaxTemperatureCelsius:0.##} °C";
}
