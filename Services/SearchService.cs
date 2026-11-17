using Microsoft.EntityFrameworkCore;
using uni_cs_package_manager.Data;
using uni_cs_package_manager.Exceptions;
using uni_cs_package_manager.Models;
using uni_cs_package_manager.Models.Enums;

namespace uni_cs_package_manager.Services;

public enum PackageTypeFilter
{
    Normal = 1,
    Fragile = 2,
    Refrigerated = 3
}

public class SearchService
{
    private readonly AppDbContext _dbContext;

    public SearchService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Package? FindByTrackingNumber(string trackingNumber)
    {
        string normalized = trackingNumber?.Trim().ToUpperInvariant() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new BusinessRuleException("A nyomkövetési azonosító megadása kötelező.");
        }

        return _dbContext.Packages
            .AsNoTracking()
            .Include(p => p.Sender)
            .Include(p => p.Recipient)
            .FirstOrDefault(p => p.TrackingNumber == normalized);
    }

    public IReadOnlyList<Package> SearchBySender(int senderId)
    {
        EnsureCustomerExists(senderId);

        return BasePackageQuery()
            .Where(p => p.SenderId == senderId)
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .ToList();
    }

    public IReadOnlyList<Package> SearchByRecipient(int recipientId)
    {
        EnsureCustomerExists(recipientId);

        return BasePackageQuery()
            .Where(p => p.RecipientId == recipientId)
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .ToList();
    }

    public IReadOnlyList<Package> SearchByStatus(PackageStatus status)
    {
        if (!Enum.IsDefined(status))
        {
            throw new BusinessRuleException("Érvénytelen csomagállapot.");
        }

        return BasePackageQuery()
            .Where(p => p.Status == status)
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .ToList();
    }

    public IReadOnlyList<Package> SearchByPackageType(PackageTypeFilter packageType)
    {
        IQueryable<Package> typedQuery = packageType switch
        {
            PackageTypeFilter.Normal => _dbContext.Packages.OfType<NormalPackage>(),
            PackageTypeFilter.Fragile => _dbContext.Packages.OfType<FragilePackage>(),
            PackageTypeFilter.Refrigerated => _dbContext.Packages.OfType<RefrigeratedPackage>(),
            _ => throw new BusinessRuleException("Érvénytelen csomagtípus.")
        };

        return typedQuery
            .AsNoTracking()
            .Include(p => p.Sender)
            .Include(p => p.Recipient)
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .ToList();
    }

    public IReadOnlyList<Package> SearchByDateRange(DateTime startDate, DateTime endDate)
    {
        DateTime from = startDate.Date;
        DateTime toDate = endDate.Date;

        if (from > toDate)
        {
            throw new BusinessRuleException("A kezdő dátum nem lehet későbbi a záró dátumnál.");
        }

        DateTime toExclusive = toDate.AddDays(1);

        return BasePackageQuery()
            .Where(p => p.CreatedAt >= from && p.CreatedAt < toExclusive)
            .OrderBy(p => p.CreatedAt)
            .ThenBy(p => p.Id)
            .ToList();
    }

    private IQueryable<Package> BasePackageQuery() =>
        _dbContext.Packages
            .AsNoTracking()
            .Include(p => p.Sender)
            .Include(p => p.Recipient);

    private void EnsureCustomerExists(int customerId)
    {
        bool exists = _dbContext.Customers.Any(c => c.Id == customerId);
        if (!exists)
        {
            throw new BusinessRuleException($"Nem található ügyfél a megadott azonosítóval ({customerId}).");
        }
    }
}
