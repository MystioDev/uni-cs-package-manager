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

        if (!ConsoleHelper.TrySelectOption(
                "Csomag típusa:",
                [
                    ($"Normál csomag (max. {NormalPackage.MaxWeightKg:0.##} kg)", PackageTypeFilter.Normal),
                    ($"Törékeny csomag (max. {FragilePackage.MaxWeightKg:0.##} kg)", PackageTypeFilter.Fragile),
                    ($"Hűtést igénylő csomag (max. {RefrigeratedPackage.MaxWeightKg:0.##} kg)", PackageTypeFilter.Refrigerated)
                ],
                out PackageTypeFilter packageType))
        {
            return;
        }

        double? weightKg = ConsoleHelper.ReadDouble("Csomag tömege (kg): ");
        if (weightKg is null) return;

        try
        {
            Package created = packageType switch
            {
                PackageTypeFilter.Normal => _packageService.CreateNormalPackage(
                    senderId.Value, recipientId.Value, address, weightKg.Value),
                PackageTypeFilter.Fragile => DispatchFragilePackage(
                    senderId.Value, recipientId.Value, address, weightKg.Value),
                PackageTypeFilter.Refrigerated => DispatchRefrigeratedPackage(
                    senderId.Value, recipientId.Value, address, weightKg.Value),
                _ => throw new BusinessRuleException("Érvénytelen csomagtípus.")
            };

            PrintCreatedPackage(created);
        }
        catch (OperationCanceledException)
        {
            // Clean exit on EOF while reading nested inputs.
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

            var statusOptions = availableStatuses
                .Select(s => (GetActionLabel(package.Status, s), s))
                .ToList();

            if (!ConsoleHelper.TrySelectOption("Elérhető következő műveletek:", statusOptions, out PackageStatus chosenStatus))
            {
                return;
            }

            DeliveryFailureReason? failureReason = null;
            if (chosenStatus == PackageStatus.DeliveryFailed)
            {
                var reasonOptions = Enum.GetValues<DeliveryFailureReason>()
                    .Select(r => ($"{r} ({r.ToHungarianLabel()})", r))
                    .ToList();

                if (!ConsoleHelper.TrySelectOption("Sikertelenség oka:", reasonOptions, out DeliveryFailureReason selectedReason))
                {
                    return;
                }

                failureReason = selectedReason;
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

    private FragilePackage DispatchFragilePackage(
        int senderId,
        int recipientId,
        DeliveryAddress address,
        double weightKg)
    {
        var levels = Enum.GetValues<FragilityLevel>()
            .Select(l => (l.ToString(), l))
            .ToList();

        if (!ConsoleHelper.TrySelectOption("Törékenység szintje:", levels, out FragilityLevel fragilityLevel, allowCancel: false))
        {
            throw new OperationCanceledException();
        }

        string instructions = ConsoleHelper.ReadString("Kezelési utasítás: ")
            ?? throw new OperationCanceledException();

        return _packageService.CreateFragilePackage(
            senderId, recipientId, address, weightKg, fragilityLevel, instructions);
    }

    private RefrigeratedPackage DispatchRefrigeratedPackage(
        int senderId,
        int recipientId,
        DeliveryAddress address,
        double weightKg)
    {
        double minTemp = ConsoleHelper.ReadDouble(
            $"Minimális tárolási hőmérséklet (°C, {RefrigeratedPackage.MinAllowedTemperatureCelsius:+0;-0;0} és " +
            $"{RefrigeratedPackage.MaxAllowedTemperatureCelsius:+0;-0;0} között): ")
            ?? throw new OperationCanceledException();

        double maxTemp = ConsoleHelper.ReadDouble(
            $"Maximális tárolási hőmérséklet (°C, {RefrigeratedPackage.MinAllowedTemperatureCelsius:+0;-0;0} és " +
            $"{RefrigeratedPackage.MaxAllowedTemperatureCelsius:+0;-0;0} között): ")
            ?? throw new OperationCanceledException();

        return _packageService.CreateRefrigeratedPackage(
            senderId, recipientId, address, weightKg, minTemp, maxTemp);
    }

    private static string GetActionLabel(PackageStatus currentStatus, PackageStatus targetStatus) =>
        (currentStatus, targetStatus) switch
        {
            (PackageStatus.Registered, PackageStatus.Accepted) => "Átvétel rögzítése (Accepted)",
            (PackageStatus.Accepted, PackageStatus.AtDepot) => "Elosztóközpontba érkezés rögzítése (AtDepot)",
            (PackageStatus.AtDepot, PackageStatus.OutForDelivery) => "Kiszállítás megkezdése (OutForDelivery)",
            (PackageStatus.OutForDelivery, PackageStatus.Delivered) => "Sikeres kézbesítés rögzítése (Delivered)",
            (PackageStatus.OutForDelivery, PackageStatus.DeliveryFailed) => "Sikertelen kézbesítés rögzítése (DeliveryFailed)",
            (PackageStatus.DeliveryFailed, PackageStatus.OutForDelivery) => "Új kézbesítési kísérlet indítása (OutForDelivery)",
            (PackageStatus.DeliveryFailed, PackageStatus.Returning) => "Visszaküldés indítása (Returning)",
            (PackageStatus.Returning, PackageStatus.Returned) => "Visszaérkezés rögzítése (Returned)",
            _ => $"{targetStatus} ({targetStatus.ToHungarianLabel()})"
        };

    private static void PrintCreatedPackage(Package package)
    {
        Console.WriteLine();
        Console.WriteLine("Csomag sikeresen feladva!");
        Console.WriteLine($"Nyomkövetési azonosító: {package.TrackingNumber}");
        Console.WriteLine($"Típus:                  {package.PackageTypeLabel}");
        Console.WriteLine($"Tömeg:                  {package.WeightKg:0.##} kg");
        ConsoleHelper.PrintTypeSpecificDetails(package);
        Console.WriteLine($"Kézbesítési cím:        {package.DeliveryAddress}");
        Console.WriteLine($"Állapot:                {package.Status} ({package.Status.ToHungarianLabel()})");
        Console.WriteLine($"Feladás időpontja:      {package.CreatedAt:yyyy.MM.dd. HH:mm}");
    }
}
