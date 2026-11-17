using System.Globalization;
using Microsoft.EntityFrameworkCore;
using uni_cs_package_manager.Data;
using uni_cs_package_manager.Exceptions;
using uni_cs_package_manager.Extensions;
using uni_cs_package_manager.Models;
using uni_cs_package_manager.Models.Enums;

namespace uni_cs_package_manager.Services;

public class PackageService
{
    public const int MaxDeliveryAttempts = 3;

    private static readonly IReadOnlyDictionary<PackageStatus, PackageStatus[]> AllowedTransitions =
        new Dictionary<PackageStatus, PackageStatus[]>
        {
            [PackageStatus.Registered] = [PackageStatus.Accepted],
            [PackageStatus.Accepted] = [PackageStatus.AtDepot],
            [PackageStatus.AtDepot] = [PackageStatus.OutForDelivery],
            [PackageStatus.OutForDelivery] = [PackageStatus.Delivered, PackageStatus.DeliveryFailed],
            [PackageStatus.DeliveryFailed] = [PackageStatus.OutForDelivery, PackageStatus.Returning],
            [PackageStatus.Returning] = [PackageStatus.Returned],
            [PackageStatus.Delivered] = [],
            [PackageStatus.Returned] = []
        };

    private readonly AppDbContext _dbContext;

    public PackageService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public static IReadOnlyCollection<PackageStatus> GetAllowedNextStatuses(PackageStatus currentStatus) =>
        AllowedTransitions.TryGetValue(currentStatus, out var next) ? next : [];

    public IReadOnlyList<Package> GetAllPackages() =>
        _dbContext.Packages
            .AsNoTracking()
            .Include(p => p.Sender)
            .Include(p => p.Recipient)
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .ToList();

    public Package GetPackageWithTrackingHistory(string trackingNumber)
    {
        string normalized = NormalizeTrackingNumber(trackingNumber);

        return _dbContext.Packages
                   .AsNoTracking()
                   .Include(p => p.Sender)
                   .Include(p => p.Recipient)
                   .Include(p => p.TrackingHistory.OrderBy(t => t.Timestamp).ThenBy(t => t.Id))
                   .FirstOrDefault(p => p.TrackingNumber == normalized)
               ?? throw new BusinessRuleException(
                   $"Nem található csomag a megadott nyomkövetési azonosítóval ({normalized}).");
    }

    public Package GetPackageForProcessing(string trackingNumber)
    {
        string normalized = NormalizeTrackingNumber(trackingNumber);

        return _dbContext.Packages
                   .Include(p => p.Sender)
                   .Include(p => p.Recipient)
                   .Include(p => p.TrackingHistory.OrderBy(t => t.Timestamp).ThenBy(t => t.Id))
                   .FirstOrDefault(p => p.TrackingNumber == normalized)
               ?? throw new BusinessRuleException(
                   $"Nem található csomag a megadott nyomkövetési azonosítóval ({normalized}).");
    }

    public static int GetFailedDeliveryCount(Package package) =>
        package.TrackingHistory.Count(e => e.Status == PackageStatus.DeliveryFailed);

    public IReadOnlyList<PackageStatus> GetAvailableNextStatuses(Package package)
    {
        if (package.Status.IsTerminal())
        {
            return [];
        }

        var candidates = GetAllowedNextStatuses(package.Status);
        if (package.Status == PackageStatus.DeliveryFailed &&
            GetFailedDeliveryCount(package) >= MaxDeliveryAttempts)
        {
            return candidates
                .Where(s => s != PackageStatus.OutForDelivery)
                .ToList();
        }

        return candidates.ToList();
    }

    public TrackingEntry TransitionStatus(string trackingNumber, PackageStatus targetStatus, string? note = null)
    {
        if (targetStatus == PackageStatus.DeliveryFailed)
        {
            throw new BusinessRuleException(
                "Sikertelen kézbesítés rögzítéséhez válassz egy kézbesítési sikertelenségi okot.");
        }

        Package package = GetPackageForProcessing(trackingNumber);
        return ExecuteTransition(package, targetStatus, note, failureReason: null);
    }

    public TrackingEntry RecordFailedDelivery(
        string trackingNumber,
        DeliveryFailureReason reason,
        string? note = null)
    {
        if (!Enum.IsDefined(reason))
        {
            throw new BusinessRuleException("Érvénytelen kézbesítési sikertelenségi ok.");
        }

        Package package = GetPackageForProcessing(trackingNumber);
        return ExecuteTransition(package, PackageStatus.DeliveryFailed, note, reason);
    }

    private TrackingEntry ExecuteTransition(
        Package package,
        PackageStatus targetStatus,
        string? note,
        DeliveryFailureReason? failureReason)
    {
        if (package.Status.IsTerminal())
        {
            throw new BusinessRuleException(
                $"A végállapotban lévő csomag ({package.Status} – {package.Status.ToHungarianLabel()}) állapota már nem módosítható.");
        }

        if (!AllowedTransitions.TryGetValue(package.Status, out var allowedNext) ||
            !allowedNext.Contains(targetStatus))
        {
            throw new BusinessRuleException(
                $"Az állapotváltás nem engedélyezett: {package.Status} -> {targetStatus}.");
        }

        int failedAttempts = GetFailedDeliveryCount(package);

        if (targetStatus == PackageStatus.DeliveryFailed)
        {
            if (package.Status != PackageStatus.OutForDelivery)
            {
                throw new BusinessRuleException(
                    "Sikertelen kézbesítés csak OutForDelivery állapotú csomagnál rögzíthető.");
            }

            if (failureReason is null || !Enum.IsDefined(failureReason.Value))
            {
                throw new BusinessRuleException("Sikertelen kézbesítés esetén kötelező megadni a sikertelenség okát.");
            }

            if (failedAttempts >= MaxDeliveryAttempts)
            {
                throw new BusinessRuleException(
                    $"Egy csomaghoz legfeljebb {MaxDeliveryAttempts} sikertelen kézbesítési kísérlet tartozhat.");
            }
        }

        if (package.Status == PackageStatus.DeliveryFailed &&
            targetStatus == PackageStatus.OutForDelivery &&
            failedAttempts >= MaxDeliveryAttempts)
        {
            throw new BusinessRuleException(
                $"A {MaxDeliveryAttempts}. sikertelen kézbesítés után újabb kísérlet nem indítható; a csomagot vissza kell küldeni.");
        }

        string? normalizedNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        DateTime timestamp = DateTime.Now;

        var entry = new TrackingEntry
        {
            PackageId = package.Id,
            Status = targetStatus,
            Timestamp = timestamp,
            Note = normalizedNote,
            FailureReason = targetStatus == PackageStatus.DeliveryFailed ? failureReason : null
        };

        package.Status = targetStatus;
        package.TrackingHistory.Add(entry);
        _dbContext.SaveChanges();

        return entry;
    }

    private static string NormalizeTrackingNumber(string? trackingNumber)
    {
        string normalized = trackingNumber?.Trim().ToUpperInvariant() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new BusinessRuleException("A nyomkövetési azonosító megadása kötelező.");
        }

        return normalized;
    }

    public void ValidateParticipants(int senderId, int recipientId)
    {
        if (senderId == recipientId)
        {
            throw new BusinessRuleException("Ugyanaz az ügyfél nem lehet egyszerre feladó és címzett.");
        }

        if (!_dbContext.Customers.Any(c => c.Id == senderId))
        {
            throw new BusinessRuleException($"Nem található feladó a megadott azonosítóval ({senderId}).");
        }

        if (!_dbContext.Customers.Any(c => c.Id == recipientId))
        {
            throw new BusinessRuleException($"Nem található címzett a megadott azonosítóval ({recipientId}).");
        }
    }

    public NormalPackage CreateNormalPackage(
        int senderId,
        int recipientId,
        DeliveryAddress address,
        double weightKg)
    {
        var package = new NormalPackage
        {
            WeightKg = weightKg
        };

        return RegisterPackage(senderId, recipientId, address, package, NormalPackage.MaxWeightKg);
    }

    public FragilePackage CreateFragilePackage(
        int senderId,
        int recipientId,
        DeliveryAddress address,
        double weightKg,
        FragilityLevel fragilityLevel,
        string handlingInstructions)
    {
        if (!Enum.IsDefined(fragilityLevel))
        {
            throw new BusinessRuleException("Érvénytelen törékenységi szint.");
        }

        string normalizedInstructions = handlingInstructions?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(normalizedInstructions))
        {
            throw new BusinessRuleException("A törékeny csomag kezelési utasítása nem lehet üres.");
        }

        var package = new FragilePackage
        {
            WeightKg = weightKg,
            FragilityLevel = fragilityLevel,
            HandlingInstructions = normalizedInstructions
        };

        return RegisterPackage(senderId, recipientId, address, package, FragilePackage.MaxWeightKg);
    }

    public RefrigeratedPackage CreateRefrigeratedPackage(
        int senderId,
        int recipientId,
        DeliveryAddress address,
        double weightKg,
        double minTemperatureCelsius,
        double maxTemperatureCelsius)
    {
        if (double.IsNaN(minTemperatureCelsius) || double.IsInfinity(minTemperatureCelsius) ||
            double.IsNaN(maxTemperatureCelsius) || double.IsInfinity(maxTemperatureCelsius))
        {
            throw new BusinessRuleException("A hőmérsékleti értékeknek érvényes számoknak kell lenniük.");
        }

        if (minTemperatureCelsius < RefrigeratedPackage.MinAllowedTemperatureCelsius ||
            maxTemperatureCelsius > RefrigeratedPackage.MaxAllowedTemperatureCelsius ||
            minTemperatureCelsius > RefrigeratedPackage.MaxAllowedTemperatureCelsius ||
            maxTemperatureCelsius < RefrigeratedPackage.MinAllowedTemperatureCelsius)
        {
            throw new BusinessRuleException(
                $"A tárolási hőmérséklet csak {RefrigeratedPackage.MinAllowedTemperatureCelsius:+0;-0;0} °C és " +
                $"{RefrigeratedPackage.MaxAllowedTemperatureCelsius:+0;-0;0} °C között lehet.");
        }

        if (minTemperatureCelsius >= maxTemperatureCelsius)
        {
            throw new BusinessRuleException("A minimális tárolási hőmérsékletnek kisebbnek kell lennie a maximálisnál.");
        }

        var package = new RefrigeratedPackage
        {
            WeightKg = weightKg,
            MinTemperatureCelsius = minTemperatureCelsius,
            MaxTemperatureCelsius = maxTemperatureCelsius
        };

        return RegisterPackage(senderId, recipientId, address, package, RefrigeratedPackage.MaxWeightKg);
    }

    private TPackage RegisterPackage<TPackage>(
        int senderId,
        int recipientId,
        DeliveryAddress address,
        TPackage package,
        double maxWeightKg) where TPackage : Package
    {
        ValidateParticipants(senderId, recipientId);
        DeliveryAddress normalizedAddress = ValidateAndNormalizeAddress(address);
        ValidateWeight(package.WeightKg, maxWeightKg, package.PackageTypeLabel);

        DateTime createdAt = DateTime.Now;
        string trackingNumber = GenerateUniqueTrackingNumber(createdAt.Year);

        package.SenderId = senderId;
        package.RecipientId = recipientId;
        package.DeliveryAddress = normalizedAddress;
        package.CreatedAt = createdAt;
        package.Status = PackageStatus.Registered;
        package.TrackingNumber = trackingNumber;
        package.TrackingHistory.Add(new TrackingEntry
        {
            Status = PackageStatus.Registered,
            Timestamp = createdAt
        });

        _dbContext.Packages.Add(package);
        _dbContext.SaveChanges();

        return package;
    }

    private static DeliveryAddress ValidateAndNormalizeAddress(DeliveryAddress? address)
    {
        if (address is null)
        {
            throw new BusinessRuleException("A kézbesítési cím megadása kötelező.");
        }

        string postalCode = RequireNonEmpty(address.PostalCode, "Az irányítószám nem lehet üres.");
        string city = RequireNonEmpty(address.City, "A település nem lehet üres.");
        string streetName = RequireNonEmpty(address.StreetName, "A közterület neve nem lehet üres.");
        string streetType = RequireNonEmpty(address.StreetType, "A közterület jellege nem lehet üres.");
        string houseNumber = RequireNonEmpty(address.HouseNumber, "A házszám nem lehet üres.");
        string? additionalInfo = string.IsNullOrWhiteSpace(address.AdditionalInfo)
            ? null
            : address.AdditionalInfo.Trim();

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

    private static string RequireNonEmpty(string? value, string errorMessage)
    {
        string trimmed = value?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw new BusinessRuleException(errorMessage);
        }

        return trimmed;
    }

    private static void ValidateWeight(double weightKg, double maxWeightKg, string packageTypeLabel)
    {
        if (double.IsNaN(weightKg) || double.IsInfinity(weightKg) || weightKg <= 0)
        {
            throw new BusinessRuleException("A csomag tömegének 0 kg-nál nagyobb számnak kell lennie.");
        }

        if (weightKg > maxWeightKg)
        {
            throw new BusinessRuleException(
                $"{packageTypeLabel} csomag tömege legfeljebb {maxWeightKg:0.##} kg lehet.");
        }
    }

    private string GenerateUniqueTrackingNumber(int year)
    {
        string prefix = $"PKG-{year:D4}-";

        int maxNumber = _dbContext.Packages
            .AsNoTracking()
            .Where(p => p.TrackingNumber.StartsWith(prefix))
            .Select(p => p.TrackingNumber)
            .AsEnumerable()
            .Select(tn =>
                int.TryParse(tn.AsSpan(prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out int n)
                    ? n
                    : 0)
            .DefaultIfEmpty(0)
            .Max();

        int nextNumber = maxNumber + 1;
        if (nextNumber > 99999)
        {
            throw new BusinessRuleException($"Az adott évre ({year}) elfogytak a kiosztható nyomkövetési azonosítók.");
        }

        return $"{prefix}{nextNumber:D5}";
    }
}
