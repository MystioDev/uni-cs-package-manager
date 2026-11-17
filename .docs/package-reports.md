# Reports & Analytics (`6. Riportok`)

Documentation for SQLite-backed EF Core / LINQ reports implementing **Section 10** of the [assignment specification](../specification/md-format/01_beadando_specifikacio.md#10-riportok-és-kimutatások).

## Architecture & Responsibilities

| Component | File | Role |
| --- | --- | --- |
| Reports UI | `UI/ReportMenu.cs` | Submenu (`ConsoleHelper.RunMenu`) exposing all 6 reports, date-range prompting, and formatted report output |
| Input & List Helpers | `UI/ConsoleHelper.cs` | `ReadDate` and `PrintPackages` |
| Reporting Queries | `Services/ReportService.cs` | EF Core + LINQ queries executing grouping, filtering, sorting, and aggregations directly in SQLite |

## Implemented Reports

1. **Package Counts by Status (`GetPackageCountsByStatus`)**
   - Groups `Packages` by `Status` in SQLite (`GroupBy` + `Count()`), returning all statuses that have at least one package, ordered by count descending.
2. **Package Type Statistics (`GetPackageTypeStatistics`)**
   - Aggregates count, `Sum(WeightKg)`, and `Average(WeightKg)` by TPH `PackageType` discriminator in SQLite, ensuring all three types (`Normal`, `Fragile`, `Refrigerated`) are displayed (with `0` when empty) sorted by count descending.
3. **Top 5 Active Senders (`GetTopActiveSenders`)**
   - Groups `Packages` by sender (`SenderId`, `Sender.Name`), calculates sent package count and total weight in SQLite, and returns the top 5 ordered by count descending.
4. **Delivery Failure Reasons (`GetDeliveryFailureReasonStats`)**
   - Aggregates `TrackingEntries` where `Status == DeliveryFailed` and `FailureReason != null` in SQLite, ensuring all three fixed `DeliveryFailureReason` values appear sorted by frequency descending.
5. **Period Dispatch Summary (`GetPeriodDispatchReport`)**
   - Validates `startDate <= endDate` (throwing `BusinessRuleException` otherwise), computes period count, total weight, and average weight in SQLite, and lists matching packages ordered by `CreatedAt` ascending.
6. **Active Special-Handling Packages (`GetActiveSpecialHandlingPackages`)**
   - Filters `FragilePackage` and `RefrigeratedPackage` parcels whose status is neither `Delivered` nor `Returned`, ordered by `CreatedAt` ascending, displaying fragility + handling instructions or storage temperature range.
