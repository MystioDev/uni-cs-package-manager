using System.Globalization;
using uni_cs_package_manager.Extensions;
using uni_cs_package_manager.Models;

namespace uni_cs_package_manager.UI;

public sealed record MenuOption(string Key, string Label, Action Action);

public static class ConsoleHelper
{
    public static void RunMenu(string title, IReadOnlyList<MenuOption> options, string exitLabel = "Vissza")
    {
        var actionsByKey = options.ToDictionary(o => o.Key, o => o.Action);

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine(title);
            Console.WriteLine();

            foreach (MenuOption option in options)
            {
                Console.WriteLine($"{option.Key}. {option.Label}");
            }

            Console.WriteLine($"0. {exitLabel}");
            Console.WriteLine();

            string? choice = ReadString("Választás: ");
            if (choice is null)
            {
                return;
            }

            string trimmedChoice = choice.Trim();
            if (trimmedChoice == "0")
            {
                return;
            }

            if (actionsByKey.TryGetValue(trimmedChoice, out Action? action))
            {
                action();
            }
            else
            {
                Console.WriteLine("Érvénytelen választás.");
            }
        }
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine();
    }

    public static int? ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null)
            {
                return null;
            }

            if (int.TryParse(input.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
            {
                return value;
            }

            Console.WriteLine("Hibás bevitel: kérlek, egész számot adj meg.");
        }
    }

    public static double? ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null)
            {
                return null;
            }

            string normalized = input.Trim().Replace(',', '.');
            if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) &&
                !double.IsNaN(value) && !double.IsInfinity(value))
            {
                return value;
            }

            Console.WriteLine("Hibás bevitel: kérlek, érvényes számot adj meg.");
        }
    }

    public static DateTime? ReadDate(string prompt)
    {
        string[] formats = ["yyyy-MM-dd", "yyyy.MM.dd", "yyyy.MM.dd.", "yyyy/MM/dd"];

        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null)
            {
                return null;
            }

            string trimmed = input.Trim();
            if (DateTime.TryParseExact(
                    trimmed,
                    formats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime parsedDate))
            {
                return parsedDate.Date;
            }

            Console.WriteLine("Hibás dátumformátum: használd a ÉÉÉÉ-HH-NN vagy ÉÉÉÉ.HH.NN formátumot (pl. 2026-11-17).");
        }
    }

    public static void PrintPackages(IReadOnlyCollection<Package> packages, string emptyMessage)
    {
        if (packages.Count == 0)
        {
            Console.WriteLine(emptyMessage);
            return;
        }

        foreach (var package in packages)
        {
            Console.WriteLine(
                $"- {package.TrackingNumber} | Típus: {package.PackageTypeLabel} | " +
                $"Feladó: {package.Sender.Name} | Címzett: {package.Recipient.Name} | " +
                $"Tömeg: {package.WeightKg:0.##} kg | Állapot: {package.Status} ({package.Status.ToHungarianLabel()}) | " +
                $"Feladva: {package.CreatedAt:yyyy.MM.dd. HH:mm}");
        }
    }

    public static void PrintPackageDetails(Package package, bool includeTrackingHistory = false)
    {
        Console.WriteLine();
        Console.WriteLine($"Csomag:            {package.TrackingNumber}");
        Console.WriteLine($"Típus:             {package.PackageTypeLabel}");
        Console.WriteLine($"Feladó:            {package.Sender.Name} (#{package.SenderId})");
        Console.WriteLine($"Címzett:           {package.Recipient.Name} (#{package.RecipientId})");
        Console.WriteLine($"Kézbesítési cím:   {package.DeliveryAddress}");
        Console.WriteLine($"Tömeg:             {package.WeightKg:0.##} kg");

        switch (package)
        {
            case FragilePackage fragile:
                Console.WriteLine($"Törékenység:       {fragile.FragilityLevel}");
                Console.WriteLine($"Kezelési utasítás: {fragile.HandlingInstructions}");
                break;
            case RefrigeratedPackage refrigerated:
                Console.WriteLine(
                    $"Tárolási tartomány:{refrigerated.MinTemperatureCelsius: +0.##;-0.##; 0} °C .. " +
                    $"{refrigerated.MaxTemperatureCelsius:+0.##;-0.##;0} °C");
                break;
        }

        Console.WriteLine($"Feladás időpontja: {package.CreatedAt:yyyy.MM.dd. HH:mm}");
        Console.WriteLine($"Aktuális állapot:  {package.Status} ({package.Status.ToHungarianLabel()})");

        if (!includeTrackingHistory)
        {
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Nyomkövetés:");
        var entries = package.TrackingHistory
            .OrderBy(e => e.Timestamp)
            .ThenBy(e => e.Id)
            .ToList();

        if (entries.Count == 0)
        {
            Console.WriteLine("Nincs rögzített nyomkövetési bejegyzés.");
            return;
        }

        foreach (var entry in entries)
        {
            string line = $"{entry.Timestamp:yyyy.MM.dd. HH:mm}   {entry.Status}";
            if (entry.FailureReason is not null)
            {
                line += $" - {entry.FailureReason} ({entry.FailureReason.Value.ToHungarianLabel()})";
            }

            if (!string.IsNullOrWhiteSpace(entry.Note))
            {
                line += $" | Megjegyzés: {entry.Note}";
            }

            Console.WriteLine(line);
        }
    }
}
