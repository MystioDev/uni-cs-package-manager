namespace uni_cs_package_manager.Models;

public class NormalPackage : Package
{
    public const double MaxWeightKg = 30.0;

    public override string PackageTypeLabel => "Normál";
}
