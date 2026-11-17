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

        Console.WriteLine("Elérhető ügyfelek:");
        foreach (Customer customer in customers)
        {
            Console.WriteLine($"[{customer.Id}] {customer.Name}");
        }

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

        Console.WriteLine();
        Console.WriteLine("Kézbesítési cím megadása:");
        string? postalCode = ConsoleHelper.ReadString("Irányítószám: ");
        if (postalCode is null) return;

        string? city = ConsoleHelper.ReadString("Település: ");
        if (city is null) return;

        string? streetName = ConsoleHelper.ReadString("Közterület neve: ");
        if (streetName is null) return;

        string? streetType = ConsoleHelper.ReadString("Közterület jellege (pl. utca, út, tér): ");
        if (streetType is null) return;

        string? houseNumber = ConsoleHelper.ReadString("Házszám: ");
        if (houseNumber is null) return;

        string? additionalInfo = ConsoleHelper.ReadString("További címadat (opcionális, Enter = nincs): ");
        if (additionalInfo is null) return;

        var address = new DeliveryAddress
        {
            PostalCode = postalCode,
            City = city,
            StreetName = streetName,
            StreetType = streetType,
            HouseNumber = houseNumber,
            AdditionalInfo = additionalInfo
        };

        string? packageTypeChoice = PromptPackageTypeChoice();
        if (packageTypeChoice is null || packageTypeChoice == "0")
        {
            return;
        }

        double? weightKg = ConsoleHelper.ReadDouble("Csomag tömege (kg): ");
        if (weightKg is null) return;

        try
        {
            Package created = packageTypeChoice switch
            {
                "1" => _packageService.CreateNormalPackage(senderId.Value, recipientId.Value, address, weightKg.Value),
                "2" => DispatchFragilePackage(senderId.Value, recipientId.Value, address, weightKg.Value),
                "3" => DispatchRefrigeratedPackage(senderId.Value, recipientId.Value, address, weightKg.Value),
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
            Console.WriteLine($"Hiba: {ex.Message}");
        }
    }

    private FragilePackage DispatchFragilePackage(
        int senderId,
        int recipientId,
        DeliveryAddress address,
        double weightKg)
    {
        FragilityLevel fragilityLevel = PromptFragilityLevel()
            ?? throw new OperationCanceledException();

        string instructions = ConsoleHelper.ReadString("Kezelési utasítás: ")
            ?? throw new OperationCanceledException();

        return _packageService.CreateFragilePackage(
            senderId,
            recipientId,
            address,
            weightKg,
            fragilityLevel,
            instructions);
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
            senderId,
            recipientId,
            address,
            weightKg,
            minTemp,
            maxTemp);
    }

    private static string? PromptPackageTypeChoice()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Csomag típusa:");
            Console.WriteLine($"1. Normál csomag (max. {NormalPackage.MaxWeightKg:0.##} kg)");
            Console.WriteLine($"2. Törékeny csomag (max. {FragilePackage.MaxWeightKg:0.##} kg)");
            Console.WriteLine($"3. Hűtést igénylő csomag (max. {RefrigeratedPackage.MaxWeightKg:0.##} kg)");
            Console.WriteLine("0. Mégse");
            Console.WriteLine();

            string? choice = ConsoleHelper.ReadString("Választás: ");
            if (choice is null)
            {
                return null;
            }

            string trimmed = choice.Trim();
            if (trimmed is "0" or "1" or "2" or "3")
            {
                return trimmed;
            }

            Console.WriteLine("Érvénytelen választás.");
        }
    }

    private static FragilityLevel? PromptFragilityLevel()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Törékenység szintje:");
            Console.WriteLine("1. Low");
            Console.WriteLine("2. Medium");
            Console.WriteLine("3. High");
            Console.WriteLine();

            string? choice = ConsoleHelper.ReadString("Választás: ");
            if (choice is null)
            {
                return null;
            }

            switch (choice.Trim())
            {
                case "1":
                    return FragilityLevel.Low;
                case "2":
                    return FragilityLevel.Medium;
                case "3":
                    return FragilityLevel.High;
                default:
                    Console.WriteLine("Érvénytelen választás.");
                    break;
            }
        }
    }

    private static void PrintCreatedPackage(Package package)
    {
        Console.WriteLine();
        Console.WriteLine("Csomag sikeresen feladva!");
        Console.WriteLine($"Nyomkövetési azonosító: {package.TrackingNumber}");
        Console.WriteLine($"Típus:                  {package.PackageTypeLabel}");
        Console.WriteLine($"Tömeg:                  {package.WeightKg:0.##} kg");
        Console.WriteLine($"Kézbesítési cím:        {package.DeliveryAddress}");
        Console.WriteLine($"Állapot:                {package.Status} ({package.Status.ToHungarianLabel()})");
        Console.WriteLine($"Feladás időpontja:      {package.CreatedAt:yyyy.MM.dd. HH:mm}");
    }
}
