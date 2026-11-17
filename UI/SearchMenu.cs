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
        int? customerId = PromptCustomerId("Feladó azonosítója: ");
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
        int? customerId = PromptCustomerId("Címzett azonosítója: ");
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
        PackageStatus? status = PromptPackageStatus();
        if (status is null) return;

        try
        {
            IReadOnlyList<Package> packages = _searchService.SearchByStatus(status.Value);

            Console.WriteLine();
            Console.WriteLine($"Csomagok '{status.Value} ({status.Value.ToHungarianLabel()})' állapotban:");
            ConsoleHelper.PrintPackages(packages, "Nincs a megadott állapotban lévő csomag.");
        }
        catch (BusinessRuleException ex)
        {
            Console.WriteLine($"Üzleti hiba: {ex.Message}");
        }
    }

    private void SearchByPackageType()
    {
        PackageTypeFilter? packageType = PromptPackageTypeFilter();
        if (packageType is null) return;

        try
        {
            IReadOnlyList<Package> packages = _searchService.SearchByPackageType(packageType.Value);

            string typeLabel = packageType.Value switch
            {
                PackageTypeFilter.Normal => "Normál",
                PackageTypeFilter.Fragile => "Törékeny",
                PackageTypeFilter.Refrigerated => "Hűtést igénylő",
                _ => packageType.Value.ToString()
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

    private int? PromptCustomerId(string prompt)
    {
        IReadOnlyList<Customer> customers = _customerService.GetAllCustomers();
        if (customers.Count == 0)
        {
            Console.WriteLine();
            Console.WriteLine("Nincs még rögzített ügyfél a rendszerben.");
            return null;
        }

        Console.WriteLine();
        Console.WriteLine("Elérhető ügyfelek:");
        foreach (Customer customer in customers)
        {
            Console.WriteLine($"[{customer.Id}] {customer.Name}");
        }

        return ConsoleHelper.ReadInt(prompt);
    }

    private static PackageStatus? PromptPackageStatus()
    {
        PackageStatus[] statuses = Enum.GetValues<PackageStatus>();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Válassz csomagállapotot:");
            for (int i = 0; i < statuses.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {statuses[i]} ({statuses[i].ToHungarianLabel()})");
            }

            Console.WriteLine("0. Mégse");
            Console.WriteLine();

            string? choice = ConsoleHelper.ReadString("Választás: ");
            if (choice is null)
            {
                return null;
            }

            string trimmed = choice.Trim();
            if (trimmed == "0")
            {
                return null;
            }

            if (int.TryParse(trimmed, out int index) && index >= 1 && index <= statuses.Length)
            {
                return statuses[index - 1];
            }

            Console.WriteLine("Érvénytelen választás.");
        }
    }

    private static PackageTypeFilter? PromptPackageTypeFilter()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Válassz csomagtípust:");
            Console.WriteLine("1. Normál csomag");
            Console.WriteLine("2. Törékeny csomag");
            Console.WriteLine("3. Hűtést igénylő csomag");
            Console.WriteLine("0. Mégse");
            Console.WriteLine();

            string? choice = ConsoleHelper.ReadString("Választás: ");
            if (choice is null)
            {
                return null;
            }

            switch (choice.Trim())
            {
                case "0":
                    return null;
                case "1":
                    return PackageTypeFilter.Normal;
                case "2":
                    return PackageTypeFilter.Fragile;
                case "3":
                    return PackageTypeFilter.Refrigerated;
                default:
                    Console.WriteLine("Érvénytelen választás.");
                    break;
            }
        }
    }
}
