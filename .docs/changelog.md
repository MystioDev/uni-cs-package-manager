# Changelog & Summary of Changes

This document tracks the setup and incremental changes made to the repository.

## 2026-11-18 — Specification Test Data & Codebase Refactoring

- **Specification Test Data (`Data/DatabaseSeeder.cs`, `Data/DatabaseInitializer.cs`)**:
  - Added `DatabaseSeeder.SeedIfEmpty(context)` invoked after `context.Database.Migrate()` in `DatabaseInitializer.Initialize()` only when the database is empty.
  - Seeded 6 customers (`Kovács Anna`, `Nagy Péter`, `Szabó Eszter`, `Tóth Gábor`, `Varga Júlia`, `Horváth Bence`) and 10 parcels (`PKG-2026-00001` – `PKG-2026-00010`) covering the Section 7 fragile delivery example, Section 5.3 `+2 °C .. +8 °C` refrigerated example, all 3 parcel types, all 8 lifecycle statuses, all 3 delivery failure reasons (including a 3-failure `Returning` → `Returned` flow), active vs. finished special-handling parcels, and October/November dispatch dates.
- **Codebase Cleanup & Simplification (`Models/`, `UI/`, `Services/PackageService.cs`, `.csproj`)**:
  - Replaced `ConsoleHelper.FormatSpecialDetails` / `PrintTypeSpecificDetails` and `PackageMenu.PrintCreatedPackage` with a polymorphic `SpecialDetails` property on `Package` (overridden on `FragilePackage` and `RefrigeratedPackage`) and a unified `ConsoleHelper.PrintPackageDetails(package, title, includeTrackingHistory)` method.
  - Added `ConsoleHelper.SelectOption` (returning 0-based index or `null`), `ConsoleHelper.SelectCustomerId`, and `ConsoleHelper.PrintCustomerList`, removing duplicated prompt/formatting loops across `CustomerMenu`, `PackageMenu`, `SearchMenu`, and `ReportMenu`.
  - Replaced `PackageTypeFilter` switches, `OperationCanceledException` EOF handling, tuple returns, `EF.Property` discriminator lookups, and unnecessary generics with plain helper functions (`PackageMenu.SelectPackageType` / `CreatePackageByChoice`, `SearchMenu.PrintPackagesByType<TPackage>`, `SearchService.SearchByPackageType<TPackage>()`, `CustomerService.ValidateCustomerInput`, non-generic `PackageService.RegisterPackage`, and `ReportService.BuildTypeStats<TPackage>`).
  - Removed the stray `<Content Include="bin\Debug\net10.0\packages.db" />` entry from `uni-cs-package-manager.csproj`.
- **Documentation**:
  - Added [codebase-walkthrough.md](./codebase-walkthrough.md) (EN) and [codebase-walkthrough.hu.md](./codebase-walkthrough.hu.md) (HU) covering every file, class, method, and end-to-end flow in the codebase, and updated [.docs/README.md](./README.md), [.docs/database.md](./database.md), [.docs/changelog.md](./changelog.md), and root `README.md`.

## 2026-11-17 — Reports & Analytics (`6. Riportok`)

- **Reporting Queries (`Services/ReportService.cs`)**:
  - Implemented all 6 EF Core / LINQ reports from Section 10: `GetPackageCountsByStatus`, `GetPackageTypeStatistics`, `GetTopActiveSenders`, `GetDeliveryFailureReasonStats`, `GetPeriodDispatchReport`, and `GetActiveSpecialHandlingPackages`.
  - Executed `GroupBy`, `Where`, `OrderBy`/`OrderByDescending`, `Take`, `Count`, `Sum`, and `Average` directly against SQLite, while handling empty-set aggregates and ensuring all 3 package types / all 3 delivery failure reasons appear even at `0` count.
- **Console UI & Wiring (`UI/ReportMenu.cs`, `Program.cs`)**:
  - Created `UI/ReportMenu.cs` using `ConsoleHelper.RunMenu` and `ConsoleHelper.ReadDate`.
  - Wired option `"6"` to `reportMenu.Show` and removed the `ShowNotImplemented()` placeholder from `Program.cs`.
- **Documentation**:
  - Added [.docs/package-reports.md](./package-reports.md) and updated [.docs/README.md](./README.md), [.docs/architecture.md](./architecture.md), and root `README.md`.

## 2026-11-17 — Parcel Processing, Tracking & Search (`3.`, `4.`, `5.`)

- **Lifecycle & Tracking (`Services/PackageService.cs`, `Extensions/DeliveryFailureReasonExtensions.cs`)**:
  - Implemented `GetAllPackages`, `GetPackageForProcessing`, `GetPackageWithTrackingHistory`, `GetFailedDeliveryCount`, `GetAvailableNextStatuses`, `TransitionStatus`, and `RecordFailedDelivery`.
  - Enforced the `AllowedTransitions` state machine, terminal-state protection (`Delivered`, `Returned`), `OutForDelivery`-only delivery result recording, fixed `DeliveryFailureReason` selection, and the maximum of 3 `DeliveryFailed` attempts (computed from `TrackingHistory` via LINQ), updating `Package.Status` and appending `TrackingEntry` atomically.
  - Added `DeliveryFailureReasonExtensions.ToHungarianLabel()`.
- **Search Queries (`Services/SearchService.cs`)**:
  - Implemented all 6 specification searches using EF Core and LINQ: `FindByTrackingNumber`, `SearchBySender`, `SearchByRecipient`, `SearchByStatus`, `SearchByPackageType` (TPH `OfType<T>()`), and `SearchByDateRange` (validating `startDate <= endDate` and sorting ascending by `CreatedAt`).
- **Console UI & Wiring (`UI/`, `Program.cs`)**:
  - Added `ConsoleHelper.ReadDate` and `ConsoleHelper.PrintPackageDetails` (supporting type-specific fields and oldest-first chronological tracking history).
  - Added `PackageMenu.ProcessPackage`, `PackageMenu.TrackPackage`, and type-specific creation summary output in `UI/PackageMenu.cs`.
  - Created `UI/SearchMenu.cs` and wired menu options `"3"`, `"4"`, and `"5"` in `Program.cs`.
- **Documentation**:
  - Added [.docs/package-lifecycle-and-tracking.md](./package-lifecycle-and-tracking.md) and [.docs/package-search.md](./package-search.md), and updated [.docs/README.md](./README.md), [.docs/architecture.md](./architecture.md), and root `README.md`.

## 2026-11-17 — Parcel Dispatch (`2. Új csomag feladása`)

- **Business Logic & Persistence (`Services/PackageService.cs`)**:
  - Implemented `ValidateParticipants`, `CreateNormalPackage`, `CreateFragilePackage`, and `CreateRefrigeratedPackage` backed by a unified `RegisterPackage` workflow.
  - Enforced specification rules: distinct existing sender and recipient, required address fields (`PostalCode`, `City`, `StreetName`, `StreetType`, `HouseNumber`) + optional `AdditionalInfo`, positive weight within type limits (`30 kg` normal, `10 kg` fragile, `20 kg` refrigerated), `FragilityLevel` + non-empty `HandlingInstructions` for fragile parcels, and `[-30, +20] °C` (`min < max`) range for refrigerated parcels.
  - Added unique `PKG-YYYY-XXXXX` tracking number generation, `PackageStatus.Registered` initialization, and automatic creation of the initial `TrackingEntry`.
- **Domain Model (`Models/DeliveryAddress.cs`)**:
  - Added `ToString()` formatting helper for displaying parcel delivery addresses.
- **Console UI & Wiring (`UI/`, `Program.cs`)**:
  - Added `ConsoleHelper.ReadDouble` (supporting both `.` and `,` decimal inputs with invalid-input re-prompting).
  - Added `UI/PackageMenu.cs` (`DispatchNewPackage`) and wired it to main menu option `"2"` in `Program.cs`.
- **Documentation**:
  - Added [.docs/package-dispatch.md](./package-dispatch.md) and updated [.docs/README.md](./README.md), [.docs/architecture.md](./architecture.md), and root `README.md`.

## 2026-11-17 — Customer Management (`1. Ügyfelek kezelése`)

- **Business Logic & Persistence (`Services/CustomerService.cs`)**:
  - Implemented `CreateCustomer`, `GetAllCustomers`, `GetCustomerById`, `GetCustomerDetails` (with `CustomerDetails` record and EF Core package count projection), `UpdateCustomer`, `GetSentPackages`, and `GetReceivedPackages`.
  - Added shared `ValidateAndNormalize` helper enforcing non-empty `Name`, `Email`, `PhoneNumber`, and the `@` email format rule via `BusinessRuleException`.
- **Console UI Layer (`UI/`)**:
  - Added `UI/ConsoleHelper.cs` with shared menu navigation (`RunMenu`, `MenuOption`), safe integer parsing (`ReadInt`), string prompting (`ReadString`), and reusable package list rendering (`PrintPackages`).
  - Added `UI/CustomerMenu.cs` implementing all 6 customer management submenu operations with `BusinessRuleException` handling and keep-existing-value support when updating customers.
- **Entry Point (`Program.cs`)**:
  - Wired `CustomerMenu` and main menu navigation via `ConsoleHelper.RunMenu`.
- **Documentation**:
  - Added [.docs/customer-management.md](./customer-management.md) and updated [.docs/README.md](./README.md), [.docs/architecture.md](./architecture.md), and root `README.md`.

## 2026-11-16 — Documentation & Environment Setup

### 1. Project Documentation (`.docs/`)
- Added [.docs/README.md](./README.md) as the documentation index.
- Added [.docs/architecture.md](./architecture.md) covering layering, domain modeling, TPH inheritance, lifecycle state machine, and error handling strategy.
- Added [.docs/database.md](./database.md) covering the ER schema, Fluent API configuration, SQLite setup, and EF Core CLI migration commands.
- Added this summary in [.docs/changelog.md](./changelog.md) and removed the placeholder `docs/.gitkeep`.

### 2. Core Environment & EF Core Scaffolding
- **NuGet Packages (`uni-cs-package-manager.csproj`)**:
  - Added `Microsoft.EntityFrameworkCore.Sqlite` (`10.0.15`)
  - Added `Microsoft.EntityFrameworkCore.Design` (`10.0.15`)
- **Tooling (`.config/dotnet-tools.json`)**:
  - Added local tool manifest pinning `dotnet-ef` (`10.0.15`) compatible with `.NET 10`.
- **Domain Model (`Models/` & `Models/Enums/`)**:
  - Created enums `PackageStatus`, `FragilityLevel`, `DeliveryFailureReason`.
  - Created entities `Customer`, `DeliveryAddress`, abstract `Package`, `NormalPackage`, `FragilePackage`, `RefrigeratedPackage`, and `TrackingEntry`.
- **Persistence & Migration (`Data/`)**:
  - Created `AppDbContext` with `DbSet<T>` properties, SQLite configuration, unique `TrackingNumber` index, owned `DeliveryAddress`, dual `Sender`/`Recipient` foreign keys (`DeleteBehavior.Restrict`), TPH `PackageType` discriminator, and `TrackingEntry` cascade relation.
  - Created `DatabaseInitializer` to run `Database.Migrate()` at startup.
  - Generated initial migration `20261116155330_InitialCreate` in `Data/Migrations/`.
- **Application Scaffolding (`Services/`, `Exceptions/`, `Extensions/`, `Program.cs`)**:
  - Added `BusinessRuleException` in `Exceptions/`.
  - Added `PackageStatusExtensions` (`IsTerminal()`, `ToHungarianLabel()`) in `Extensions/`.
  - Added service skeletons `CustomerService`, `PackageService` (with `AllowedTransitions` map and `MaxDeliveryAttempts = 3`), `SearchService`, and `ReportService` in `Services/`.
  - Updated `Program.cs` to initialize the database via `DatabaseInitializer.Initialize()` and instantiate the services while preserving the starter menu loop and `TODO` placeholders.
- **Git Ignore (`.gitignore`)**:
  - Added `*.db`, `*.db-shm`, `*.db-wal`, and `*.sqlite` so local runtime database files are excluded from version control.

### 3. Earlier Baseline Commits
- **Specification Markdown Conversion (`aa7520d`)**: Converted the three course PDFs into structured Markdown in `specification/md-format/` and added root `README.md`.
- **Course Specifications (`7ad35c9`)**: Added official assignment PDFs in `specification/`.
- **Project Initialization (`91e3696`, `06cdb26`)**: Created initial `.NET 10` console project, `Program.cs` menu skeleton, and `.gitignore`.
- **Docker Removal**: Removed Docker configuration (`Dockerfile`, `.dockerignore`, `<DockerDefaultTargetOS>`, and IDE Docker run configurations) so the project remains a pure .NET 10 console application.
