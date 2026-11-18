using uni_cs_package_manager.Models.Enums;

namespace uni_cs_package_manager.Models;

public class FragilePackage : Package
{
    public const double MaxWeightKg = 10.0;

    public FragilityLevel FragilityLevel { get; set; }
    public string HandlingInstructions { get; set; } = string.Empty;

    public override string PackageTypeLabel => "Törékeny";
    public override string SpecialDetails =>
        $"Törékenység: { FragilityLevel } | Kezelési utasítás: { HandlingInstructions }";
}
