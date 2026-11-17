using uni_cs_package_manager.Exceptions;
using uni_cs_package_manager.Extensions;
using uni_cs_package_manager.Models;
using uni_cs_package_manager.Services;

namespace uni_cs_package_manager.UI;

public class ReportMenu
{
    private readonly ReportService _reportService;

    public ReportMenu(ReportService reportService)
    {
        _reportService = reportService;
    }

    public void Show()
    {
        ConsoleHelper.RunMenu(
            "--- Riportok és kimutatások ---",
            [
                new MenuOption("1", "Csomagok száma állapotonként", ShowStatusCounts),
                new MenuOption("2", "Csomagtípus-statisztika", ShowPackageTypeStats),
                new MenuOption("3", "Öt legaktívabb feladó", ShowTopActiveSenders),
                new MenuOption("4", "Sikertelen kézbesítések okai", ShowFailureReasonStats),
                new MenuOption("5", "Időszaki feladási kimutatás", ShowPeriodDispatchReport),
                new MenuOption("6", "Speciális kezelést igénylő aktív csomagok", ShowActiveSpecialHandlingPackages)
            ],
            exitLabel: "Vissza a főmenübe");
    }

    private void ShowStatusCounts()
    {
        Console.WriteLine();
        Console.WriteLine("Csomagok száma állapotonként:");

        IReadOnlyList<StatusCountReportRow> rows = _reportService.GetPackageCountsByStatus();
        if (rows.Count == 0)
        {
            Console.WriteLine("Nincs még rögzített csomag a rendszerben.");
            return;
        }

        foreach (var row in rows)
        {
            Console.WriteLine($"- {row.Status} ({row.Status.ToHungarianLabel()}): {row.Count} db");
        }
    }

    private void ShowPackageTypeStats()
    {
        Console.WriteLine();
        Console.WriteLine("Csomagtípus-statisztika:");

        IReadOnlyList<PackageTypeStatsReportRow> rows = _reportService.GetPackageTypeStatistics();
        foreach (var row in rows)
        {
            Console.WriteLine(
                $"- {row.TypeLabel}: {row.Count} db | " +
                $"Összesített tömeg: {row.TotalWeightKg:0.##} kg | " +
                $"Átlagos tömeg: {row.AverageWeightKg:0.##} kg");
        }
    }

    private void ShowTopActiveSenders()
    {
        Console.WriteLine();
        Console.WriteLine("Öt legaktívabb feladó:");

        IReadOnlyList<TopSenderReportRow> rows = _reportService.GetTopActiveSenders();
        if (rows.Count == 0)
        {
            Console.WriteLine("Még egyetlen ügyfél sem adott fel csomagot.");
            return;
        }

        for (int i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            Console.WriteLine(
                $"{i + 1}. {row.CustomerName} (#{row.CustomerId}) | " +
                $"Feladott csomagok: {row.PackageCount} db | " +
                $"Össztömeg: {row.TotalWeightKg:0.##} kg");
        }
    }

    private void ShowFailureReasonStats()
    {
        Console.WriteLine();
        Console.WriteLine("Sikertelen kézbesítések okai:");

        IReadOnlyList<FailureReasonReportRow> rows = _reportService.GetDeliveryFailureReasonStats();
        foreach (var row in rows)
        {
            Console.WriteLine($"- {row.Reason} ({row.Reason.ToHungarianLabel()}): {row.Count} db");
        }
    }

    private void ShowPeriodDispatchReport()
    {
        Console.WriteLine();
        DateTime? startDate = ConsoleHelper.ReadDate("Kezdő dátum (pl. 2026-11-01): ");
        if (startDate is null) return;

        DateTime? endDate = ConsoleHelper.ReadDate("Záró dátum (pl. 2026-11-30): ");
        if (endDate is null) return;

        try
        {
            PeriodDispatchReport report = _reportService.GetPeriodDispatchReport(startDate.Value, endDate.Value);

            Console.WriteLine();
            Console.WriteLine(
                $"Időszaki feladási kimutatás ({report.StartDate:yyyy.MM.dd.} – {report.EndDate:yyyy.MM.dd.}):");
            Console.WriteLine($"Feladott csomagok száma: {report.PackageCount} db");
            Console.WriteLine($"Össztömeg:               {report.TotalWeightKg:0.##} kg");
            Console.WriteLine($"Átlagos tömeg:           {report.AverageWeightKg:0.##} kg");
            Console.WriteLine();
            Console.WriteLine("Csomagok feladási időpont szerint növekvő sorrendben:");
            ConsoleHelper.PrintPackages(report.Packages, "Nem található csomag a megadott időszakban.");
        }
        catch (BusinessRuleException ex)
        {
            Console.WriteLine($"Üzleti hiba: {ex.Message}");
        }
    }

    private void ShowActiveSpecialHandlingPackages()
    {
        Console.WriteLine();
        Console.WriteLine("Speciális kezelést igénylő aktív csomagok:");

        IReadOnlyList<Package> packages = _reportService.GetActiveSpecialHandlingPackages();
        if (packages.Count == 0)
        {
            Console.WriteLine("Nincs speciális kezelést igénylő aktív csomag.");
            return;
        }

        foreach (var package in packages)
        {
            string specialDetails = package switch
            {
                FragilePackage fragile =>
                    $"Törékenység: {fragile.FragilityLevel} | Kezelési utasítás: {fragile.HandlingInstructions}",
                RefrigeratedPackage refrigerated =>
                    $"Tárolási hőmérséklet: {refrigerated.MinTemperatureCelsius:+0.##;-0.##;0} °C .. " +
                    $"{refrigerated.MaxTemperatureCelsius:+0.##;-0.##;0} °C",
                _ => string.Empty
            };

            Console.WriteLine(
                $"- {package.TrackingNumber} | Típus: {package.PackageTypeLabel} | " +
                $"Állapot: {package.Status} ({package.Status.ToHungarianLabel()}) | " +
                $"Feladva: {package.CreatedAt:yyyy.MM.dd. HH:mm} | " +
                $"Feladó: {package.Sender.Name} | Címzett: {package.Recipient.Name} | " +
                $"{specialDetails}");
        }
    }
}
