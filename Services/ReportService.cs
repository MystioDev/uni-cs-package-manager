using Microsoft.EntityFrameworkCore;
using uni_cs_package_manager.Data;
using uni_cs_package_manager.Exceptions;
using uni_cs_package_manager.Models;
using uni_cs_package_manager.Models.Enums;

namespace uni_cs_package_manager.Services;

public sealed record StatusCountReportRow(PackageStatus Status, int Count);

public sealed record PackageTypeStatsReportRow(
    string TypeLabel,
    int Count,
    double TotalWeightKg,
    double AverageWeightKg);

public sealed record TopSenderReportRow(
    int CustomerId,
    string CustomerName,
    int PackageCount,
    double TotalWeightKg);

public sealed record FailureReasonReportRow(DeliveryFailureReason Reason, int Count);

public sealed record PeriodDispatchReport(
    DateTime StartDate,
    DateTime EndDate,
    int PackageCount,
    double TotalWeightKg,
    double AverageWeightKg,
    IReadOnlyList<Package> Packages);

public class ReportService
{
    private readonly AppDbContext _dbContext;

    public ReportService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IReadOnlyList<StatusCountReportRow> GetPackageCountsByStatus() =>
        _dbContext.Packages
            .AsNoTracking()
            .GroupBy(p => p.Status)
            .Select(g => new
            {
                Status = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(r => r.Count)
            .ThenBy(r => r.Status)
            .AsEnumerable()
            .Select(r => new StatusCountReportRow(r.Status, r.Count))
            .ToList();

    public IReadOnlyList<PackageTypeStatsReportRow> GetPackageTypeStatistics()
    {
        var rows = new List<PackageTypeStatsReportRow>
        {
            BuildTypeStats<NormalPackage>("Normál"),
            BuildTypeStats<FragilePackage>("Törékeny"),
            BuildTypeStats<RefrigeratedPackage>("Hűtést igénylő")
        };

        return rows
            .OrderByDescending(r => r.Count)
            .ThenBy(r => r.TypeLabel)
            .ToList();
    }

    private PackageTypeStatsReportRow BuildTypeStats<TPackage>(string typeLabel) where TPackage : Package
    {
        var summary = _dbContext.Packages
            .OfType<TPackage>()
            .AsNoTracking()
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Count = g.Count(),
                TotalWeightKg = g.Sum(p => p.WeightKg),
                AverageWeightKg = g.Average(p => p.WeightKg)
            })
            .FirstOrDefault();

        return new PackageTypeStatsReportRow(
            typeLabel,
            summary?.Count ?? 0,
            summary?.TotalWeightKg ?? 0.0,
            summary?.AverageWeightKg ?? 0.0);
    }

    public IReadOnlyList<TopSenderReportRow> GetTopActiveSenders(int count = 5) =>
        _dbContext.Packages
            .AsNoTracking()
            .GroupBy(p => new { p.SenderId, p.Sender.Name })
            .Select(g => new
            {
                g.Key.SenderId,
                CustomerName = g.Key.Name,
                PackageCount = g.Count(),
                TotalWeightKg = g.Sum(p => p.WeightKg)
            })
            .OrderByDescending(r => r.PackageCount)
            .ThenByDescending(r => r.TotalWeightKg)
            .ThenBy(r => r.CustomerName)
            .Take(count)
            .AsEnumerable()
            .Select(r => new TopSenderReportRow(
                r.SenderId,
                r.CustomerName,
                r.PackageCount,
                r.TotalWeightKg))
            .ToList();

    public IReadOnlyList<FailureReasonReportRow> GetDeliveryFailureReasonStats()
    {
        var dbCounts = _dbContext.TrackingEntries
            .AsNoTracking()
            .Where(e => e.Status == PackageStatus.DeliveryFailed && e.FailureReason != null)
            .GroupBy(e => e.FailureReason!.Value)
            .Select(g => new
            {
                Reason = g.Key,
                Count = g.Count()
            })
            .ToDictionary(x => x.Reason, x => x.Count);

        return Enum.GetValues<DeliveryFailureReason>()
            .Select(reason => new FailureReasonReportRow(
                reason,
                dbCounts.GetValueOrDefault(reason, 0)))
            .OrderByDescending(r => r.Count)
            .ThenBy(r => r.Reason)
            .ToList();
    }

    public PeriodDispatchReport GetPeriodDispatchReport(DateTime startDate, DateTime endDate)
    {
        DateTime from = startDate.Date;
        DateTime toDate = endDate.Date;

        if (from > toDate)
        {
            throw new BusinessRuleException("A kezdő dátum nem lehet későbbi a záró dátumnál.");
        }

        DateTime toExclusive = toDate.AddDays(1);

        var summary = _dbContext.Packages
            .AsNoTracking()
            .Where(p => p.CreatedAt >= from && p.CreatedAt < toExclusive)
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Count = g.Count(),
                TotalWeightKg = g.Sum(p => p.WeightKg),
                AverageWeightKg = g.Average(p => p.WeightKg)
            })
            .FirstOrDefault();

        IReadOnlyList<Package> packages = _dbContext.Packages
            .AsNoTracking()
            .Include(p => p.Sender)
            .Include(p => p.Recipient)
            .Where(p => p.CreatedAt >= from && p.CreatedAt < toExclusive)
            .OrderBy(p => p.CreatedAt)
            .ThenBy(p => p.Id)
            .ToList();

        return new PeriodDispatchReport(
            from,
            toDate,
            summary?.Count ?? 0,
            summary?.TotalWeightKg ?? 0.0,
            summary?.AverageWeightKg ?? 0.0,
            packages);
    }

    public IReadOnlyList<Package> GetActiveSpecialHandlingPackages() =>
        _dbContext.Packages
            .AsNoTracking()
            .Include(p => p.Sender)
            .Include(p => p.Recipient)
            .Where(p => (p is FragilePackage || p is RefrigeratedPackage) &&
                        p.Status != PackageStatus.Delivered &&
                        p.Status != PackageStatus.Returned)
            .OrderBy(p => p.CreatedAt)
            .ThenBy(p => p.Id)
            .ToList();
}
