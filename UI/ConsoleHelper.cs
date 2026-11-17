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
}
