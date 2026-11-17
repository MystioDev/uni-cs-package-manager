# Parcel Search (`5. Csomagok keresése`)

Documentation for parcel search queries implementing **Section 9** of the [assignment specification](../specification/md-format/01_beadando_specifikacio.md#9-csomagok-keresése).

## Architecture & Responsibilities

| Component | File | Role |
| --- | --- | --- |
| Search UI | `UI/SearchMenu.cs` | Submenu (`ConsoleHelper.RunMenu`) exposing all 6 search modes, customer/status/type prompts, and error handling |
| Input & List Helpers | `UI/ConsoleHelper.cs` | `ReadDate` (`yyyy-MM-dd` / `yyyy.MM.dd` validation with re-prompting), `ReadInt`, `PrintPackageDetails`, and `PrintPackages` |
| Search Queries | `Services/SearchService.cs` | EF Core + LINQ queries (`FindByTrackingNumber`, `SearchBySender`, `SearchByRecipient`, `SearchByStatus`, `SearchByPackageType`, `SearchByDateRange`) |

## Supported Search Modes

1. **By Tracking Number (`FindByTrackingNumber`)** — Case-insensitive trimmed lookup returning full basic and type-specific package details, or a clear not-found message.
2. **By Sender (`SearchBySender`)** — Customer selection returning sent parcels ordered by `CreatedAt` descending.
3. **By Recipient (`SearchByRecipient`)** — Customer selection returning received parcels ordered by `CreatedAt` descending.
4. **By Current Status (`SearchByStatus`)** — Selection from all 8 `PackageStatus` values, ordered by `CreatedAt` descending.
5. **By Package Type (`SearchByPackageType`)** — Uses EF Core TPH LINQ `OfType<NormalPackage>()`, `OfType<FragilePackage>()`, and `OfType<RefrigeratedPackage>()`, ordered by `CreatedAt` descending.
6. **By Dispatch Date Range (`SearchByDateRange`)** — Validates `startDate <= endDate` (throwing `BusinessRuleException` otherwise), filters `[startDate 00:00, endDate + 1 day)` inclusively, and orders results by `CreatedAt` ascending.
