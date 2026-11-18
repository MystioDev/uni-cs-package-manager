using uni_cs_package_manager.Exceptions;
using uni_cs_package_manager.Extensions;
using uni_cs_package_manager.Models;
using uni_cs_package_manager.Models.Enums;
using uni_cs_package_manager.Services;

namespace uni_cs_package_manager.UI;

public class SearchMenu
{
    private readonly CustomerService _customerService;
    private readonly SearchService _searchService;

    public SearchMenu(CustomerService customerService, SearchService searchService)
    {
        _customerService = customerService;
        _searchService = searchService;
    }

    public void Show()
    {
        ConsoleHelper.RunMenu(
            "--- Csomagok keresése ---",
            [
                new MenuOption("1", "Keresés nyomkövetési azonosító alapján", SearchByTrackingNumber),
                new MenuOption("2", "Keresés feladó alapján", SearchBySender),
                new MenuOption("3", "Keresés címzett alapján", SearchByRecipient),
                new MenuOption("4", "Keresés állapot alapján", SearchByStatus),
                new MenuOption("5", "Keresés csomagtípus alapján", SearchByPackageType),
                new MenuOption("6", "Keresés feladási időszak alapján", SearchByDateRange)
            ],
            exitLabel: "Vissza a főmenübe");
    }

    private void SearchByTrackingNumber()
    {
        Console.WriteLine();
        string? trackingNumber = ConsoleHelper.ReadString("Nyomkövetési azonosító: ");
        if (trackingNumber is null) return;

        try
        {
            Package? package = _searchService.FindByTrackingNumber(trackingNumber);
            if (package is null)
            {
                Console.WriteLine("Nem található csomag a megadott nyomkövetési azonosítóval.");
                return;
            }

            ConsoleHelper.PrintPackageDetails(package, includeTrackingHistory: false);
        }
        catch (BusinessRuleException ex)
        {
            Console.WriteLine($"Üzleti hiba: {ex.Message}");
        }
    }

    private void SearchBySender()
    {
        int? customerId = ConsoleHelper.SelectCustomerId(_customerService.GetAllCustomers(), "Feladó azonosítója: ");
        if (customerId is null) return;

        try
        {
            Customer sender = _customerService.GetCustomerById(customerId.Value);
            IReadOnlyList<Package> packages = _searchService.SearchBySender(customerId.Value);

            Console.WriteLine();
            Console.WriteLine($"{sender.Name} által feladott csomagok:");
            ConsoleHelper.PrintPackages(packages, "Nem található csomag a megadott feladóval.");
        }
        catch (BusinessRuleException ex)
        {
            Console.WriteLine($"Üzleti hiba: {ex.Message}");
        }
    }

    private void SearchByRecipient()
    {
        int? customerId = ConsoleHelper.SelectCustomerId(_customerService.GetAllCustomers(), "Címzett azonosítója: ");
        if (customerId is null) return;

        try
        {
            Customer recipient = _customerService.GetCustomerById(customerId.Value);
            IReadOnlyList<Package> packages = _searchService.SearchByRecipient(customerId.Value);

            Console.WriteLine();
            Console.WriteLine($"{recipient.Name} részére címzett csomagok:");
            ConsoleHelper.PrintPackages(packages, "Nem található csomag a megadott címzettel.");
        }
        catch (BusinessRuleException ex)
        {
            Console.WriteLine($"Üzleti hiba: {ex.Message}");
        }
    }

    private void SearchByStatus()
    {
        var statuses = Enum.GetValues<PackageStatus>()
            .Select(s => ($"{s} ({s.ToHungarianLabel()})", s))
            .ToList();

        if (!ConsoleHelper.TrySelectOption("Válassz csomagállapotot:", statuses, out PackageStatus status))
        {
            return;
        }

        try
        {
            IReadOnlyList<Package> packages = _searchService.SearchByStatus(status);

            Console.WriteLine();
            Console.WriteLine($"Csomagok '{status} ({status.ToHungarianLabel()})' állapotban:");
            ConsoleHelper.PrintPackages(packages, "Nincs a megadott állapotban lévő csomag.");
        }
        catch (BusinessRuleException ex)
        {
            Console.WriteLine($"Üzleti hiba: {ex.Message}");
        }
    }

    private void SearchByPackageType()
    {
        (string Label, PackageTypeFilter Value)[] typeOptions =
        [
            ("Normál csomag", PackageTypeFilter.Normal),
            ("Törékeny csomag", PackageTypeFilter.Fragile),
            ("Hűtést igénylő csomag", PackageTypeFilter.Refrigerated)
        ];

        if (!ConsoleHelper.TrySelectOption("Válassz csomagtípust:", typeOptions, out PackageTypeFilter packageType))
        {
            return;
        }

        try
        {
            IReadOnlyList<Package> packages = _searchService.SearchByPackageType(packageType);

            string typeLabel = packageType switch
            {
                PackageTypeFilter.Normal => "Normál",
                PackageTypeFilter.Fragile => "Törékeny",
                PackageTypeFilter.Refrigerated => "Hűtést igénylő",
                _ => packageType.ToString()
            };

            Console.WriteLine();
            Console.WriteLine($"{typeLabel} csomagok:");
            ConsoleHelper.PrintPackages(packages, "Nincs a megadott típusú csomag a rendszerben.");
        }
        catch (BusinessRuleException ex)
        {
            Console.WriteLine($"Üzleti hiba: {ex.Message}");
        }
    }

    private void SearchByDateRange()
    {
        Console.WriteLine();
        DateTime? startDate = ConsoleHelper.ReadDate("Kezdő dátum (pl. 2026-11-01): ");
        if (startDate is null) return;

        DateTime? endDate = ConsoleHelper.ReadDate("Záró dátum (pl. 2026-11-30): ");
        if (endDate is null) return;

        try
        {
            IReadOnlyList<Package> packages = _searchService.SearchByDateRange(startDate.Value, endDate.Value);

            Console.WriteLine();
            Console.WriteLine(
                $"Csomagok a {startDate.Value:yyyy.MM.dd.} – {endDate.Value:yyyy.MM.dd.} időszakban:");
            ConsoleHelper.PrintPackages(packages, "Nem található csomag a megadott időszakban.");
        }
        catch (BusinessRuleException ex)
        {
            Console.WriteLine($"Üzleti hiba: {ex.Message}");
        }
    }
}
