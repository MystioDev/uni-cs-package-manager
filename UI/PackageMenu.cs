using uni_cs_package_manager.Exceptions;
using uni_cs_package_manager.Extensions;
using uni_cs_package_manager.Models;
using uni_cs_package_manager.Models.Enums;
using uni_cs_package_manager.Services;

namespace uni_cs_package_manager.UI;

public class PackageMenu
{
    private readonly CustomerService _customerService;
    private readonly PackageService _packageService;

    public PackageMenu(CustomerService customerService, PackageService packageService)
    {
        _customerService = customerService;
        _packageService = packageService;
    }

    public void DispatchNewPackage()
    {
        Console.WriteLine();
        Console.WriteLine("--- Új csomag feladása ---");

        IReadOnlyList<Customer> customers = _customerService.GetAllCustomers();
        if (customers.Count < 2)
        {
            Console.WriteLine("Új csomag feladásához legalább két rögzített ügyfélre van szükség.");
            return;
        }

        ConsoleHelper.PrintCustomerList(customers);

        int? senderId = ConsoleHelper.ReadInt("Feladó azonosítója: ");
        if (senderId is null) return;

        int? recipientId = ConsoleHelper.ReadInt("Címzett azonosítója: ");
        if (recipientId is null) return;

        try
        {
            _packageService.ValidateParticipants(senderId.Value, recipientId.Value);
        }
        catch (BusinessRuleException ex)
        {
            Console.WriteLine($"Üzleti hiba: {ex.Message}");
            return;
        }

        DeliveryAddress? address = PromptDeliveryAddress();
        if (address is null) return;

        int? packageTypeChoice = SelectPackageType();
        if (packageTypeChoice is null) return;

        double? weightKg = ConsoleHelper.ReadDouble("Csomag tömege (kg): ");
        if (weightKg is null) return;

        try
        {
            Package? created = CreatePackageByChoice(
                packageTypeChoice.Value, senderId.Value, recipientId.Value, address, weightKg.Value);

            if (created is not null)
            {
                ConsoleHelper.PrintPackageDetails(created, title: "Csomag sikeresen feladva!");
            }
        }
        catch (BusinessRuleException ex)
        {
            Console.WriteLine($"Üzleti hiba: {ex.Message}");
        }
    }

    public void ProcessPackage()
    {
        Console.WriteLine();
        Console.WriteLine("--- Csomag feldolgozása ---");

        IReadOnlyList<Package> packages = _packageService.GetAllPackages();
        if (packages.Count == 0)
        {
            Console.WriteLine("Nincs még rögzített csomag a rendszerben.");
            return;
        }

        Console.WriteLine("Rögzített csomagok:");
        ConsoleHelper.PrintPackages(packages, "Nincs még rögzített csomag a rendszerben.");
        Console.WriteLine();

        string? trackingNumber = ConsoleHelper.ReadString("Feldolgozandó csomag nyomkövetési azonosítója: ");
        if (trackingNumber is null) return;

        try
        {
            Package package = _packageService.GetPackageForProcessing(trackingNumber);
            IReadOnlyList<PackageStatus> availableStatuses = _packageService.GetAvailableNextStatuses(package);
            int failedAttempts = PackageService.GetFailedDeliveryCount(package);

            Console.WriteLine();
            Console.WriteLine(
                $"Kiválasztott csomag: {package.TrackingNumber} | Jelenlegi állapot: {package.Status} ({package.Status.ToHungarianLabel()})");

            if (failedAttempts > 0)
            {
                Console.WriteLine(
                    $"Korábbi sikertelen kézbesítések száma: {failedAttempts} / {PackageService.MaxDeliveryAttempts}");
            }

            if (availableStatuses.Count == 0)
            {
                Console.WriteLine(
                    $"A csomag már végállapotban van ({package.Status} – {package.Status.ToHungarianLabel()}), további állapotváltás nem lehetséges.");
                return;
            }

            var statusLabels = availableStatuses
                .Select(s => GetActionLabel(package.Status, s))
                .ToList();

            int? statusIndex = ConsoleHelper.SelectOption("Elérhető következő műveletek:", statusLabels);
            if (statusIndex is null) return;

            PackageStatus chosenStatus = availableStatuses[statusIndex.Value];

            DeliveryFailureReason? failureReason = null;
            if (chosenStatus == PackageStatus.DeliveryFailed)
            {
                DeliveryFailureReason[] reasons = Enum.GetValues<DeliveryFailureReason>();
                var reasonLabels = reasons
                    .Select(r => $"{r} ({r.ToHungarianLabel()})")
                    .ToList();

                int? reasonIndex = ConsoleHelper.SelectOption("Sikertelenség oka:", reasonLabels);
                if (reasonIndex is null) return;

                failureReason = reasons[reasonIndex.Value];
            }

            string? note = ConsoleHelper.ReadString("Megjegyzés (opcionális, Enter = nincs): ");
            if (note is null) return;

            if (failureReason is not null)
            {
                TrackingEntry entry = _packageService.RecordFailedDelivery(package.TrackingNumber, failureReason.Value, note);
                int totalFailures = PackageService.GetFailedDeliveryCount(package);

                Console.WriteLine();
                Console.WriteLine(
                    $"Sikertelen kézbesítés rögzítve ({entry.Timestamp:yyyy.MM.dd. HH:mm}): " +
                    $"{failureReason.Value} ({failureReason.Value.ToHungarianLabel()}).");
                Console.WriteLine($"Sikertelen kísérletek száma: {totalFailures} / {PackageService.MaxDeliveryAttempts}.");

                if (totalFailures >= PackageService.MaxDeliveryAttempts)
                {
                    Console.WriteLine(
                        "Elérte a maximális sikertelen kézbesítési számot; a csomag a továbbiakban csak visszaküldhető.");
                }
            }
            else
            {
                TrackingEntry entry = _packageService.TransitionStatus(package.TrackingNumber, chosenStatus, note);
                Console.WriteLine();
                Console.WriteLine(
                    $"Állapot sikeresen frissítve ({entry.Timestamp:yyyy.MM.dd. HH:mm}): " +
                    $"{entry.Status} ({entry.Status.ToHungarianLabel()}).");
            }
        }
        catch (BusinessRuleException ex)
        {
            Console.WriteLine($"Üzleti hiba: {ex.Message}");
        }
    }

    public void TrackPackage()
    {
        Console.WriteLine();
        Console.WriteLine("--- Csomag nyomkövetése ---");

        string? trackingNumber = ConsoleHelper.ReadString("Nyomkövetési azonosító: ");
        if (trackingNumber is null) return;

        try
        {
            Package package = _packageService.GetPackageWithTrackingHistory(trackingNumber);
            ConsoleHelper.PrintPackageDetails(package, includeTrackingHistory: true);
        }
        catch (BusinessRuleException ex)
        {
            Console.WriteLine($"Üzleti hiba: {ex.Message}");
        }
    }

    private static DeliveryAddress? PromptDeliveryAddress()
    {
        Console.WriteLine();
        Console.WriteLine("Kézbesítési cím megadása:");
        string? postalCode = ConsoleHelper.ReadString("Irányítószám: ");
        if (postalCode is null) return null;

        string? city = ConsoleHelper.ReadString("Település: ");
        if (city is null) return null;

        string? streetName = ConsoleHelper.ReadString("Közterület neve: ");
        if (streetName is null) return null;

        string? streetType = ConsoleHelper.ReadString("Közterület jellege (pl. utca, út, tér): ");
        if (streetType is null) return null;

        string? houseNumber = ConsoleHelper.ReadString("Házszám: ");
        if (houseNumber is null) return null;

        string? additionalInfo = ConsoleHelper.ReadString("További címadat (opcionális, Enter = nincs): ");
        if (additionalInfo is null) return null;

        return new DeliveryAddress
        {
            PostalCode = postalCode,
            City = city,
            StreetName = streetName,
            StreetType = streetType,
            HouseNumber = houseNumber,
            AdditionalInfo = additionalInfo
        };
    }

    private static int? SelectPackageType() =>
        ConsoleHelper.SelectOption(
            "Csomag típusa:",
            [
                $"Normál csomag (max. {NormalPackage.MaxWeightKg:0.##} kg)",
                $"Törékeny csomag (max. {FragilePackage.MaxWeightKg:0.##} kg)",
                $"Hűtést igénylő csomag (max. {RefrigeratedPackage.MaxWeightKg:0.##} kg)"
            ]);

    private Package? CreatePackageByChoice(
        int choiceIndex,
        int senderId,
        int recipientId,
        DeliveryAddress address,
        double weightKg)
    {
        if (choiceIndex == 0)
        {
            return _packageService.CreateNormalPackage(senderId, recipientId, address, weightKg);
        }

        if (choiceIndex == 1)
        {
            return DispatchFragilePackage(senderId, recipientId, address, weightKg);
        }

        if (choiceIndex == 2)
        {
            return DispatchRefrigeratedPackage(senderId, recipientId, address, weightKg);
        }

        return null;
    }

    private Package? DispatchFragilePackage(
        int senderId,
        int recipientId,
        DeliveryAddress address,
        double weightKg)
    {
        FragilityLevel[] levels = Enum.GetValues<FragilityLevel>();
        var levelLabels = levels.Select(l => l.ToString()).ToList();

        int? levelIndex = ConsoleHelper.SelectOption("Törékenység szintje:", levelLabels, allowCancel: false);
        if (levelIndex is null)
        {
            return null;
        }

        string? instructions = ConsoleHelper.ReadString("Kezelési utasítás: ");
        if (instructions is null)
        {
            return null;
        }

        return _packageService.CreateFragilePackage(
            senderId, recipientId, address, weightKg, levels[levelIndex.Value], instructions);
    }

    private Package? DispatchRefrigeratedPackage(
        int senderId,
        int recipientId,
        DeliveryAddress address,
        double weightKg)
    {
        string rangeText =
            $"{RefrigeratedPackage.MinAllowedTemperatureCelsius:0} °C és " +
            $"{RefrigeratedPackage.MaxAllowedTemperatureCelsius:0} °C között";

        double? minTemp = ConsoleHelper.ReadDouble($"Minimális tárolási hőmérséklet ({rangeText}): ");
        if (minTemp is null)
        {
            return null;
        }

        double? maxTemp = ConsoleHelper.ReadDouble($"Maximális tárolási hőmérséklet ({rangeText}): ");
        if (maxTemp is null)
        {
            return null;
        }

        return _packageService.CreateRefrigeratedPackage(
            senderId, recipientId, address, weightKg, minTemp.Value, maxTemp.Value);
    }

    private static string GetActionLabel(PackageStatus currentStatus, PackageStatus targetStatus)
    {
        if (currentStatus == PackageStatus.DeliveryFailed && targetStatus == PackageStatus.OutForDelivery)
        {
            return "Új kézbesítési kísérlet indítása (OutForDelivery)";
        }

        return targetStatus switch
        {
            PackageStatus.Accepted => "Átvétel rögzítése (Accepted)",
            PackageStatus.AtDepot => "Elosztóközpontba érkezés rögzítése (AtDepot)",
            PackageStatus.OutForDelivery => "Kiszállítás megkezdése (OutForDelivery)",
            PackageStatus.Delivered => "Sikeres kézbesítés rögzítése (Delivered)",
            PackageStatus.DeliveryFailed => "Sikertelen kézbesítés rögzítése (DeliveryFailed)",
            PackageStatus.Returning => "Visszaküldés indítása (Returning)",
            PackageStatus.Returned => "Visszaérkezés rögzítése (Returned)",
            _ => $"{targetStatus} ({targetStatus.ToHungarianLabel()})"
        };
    }
}
