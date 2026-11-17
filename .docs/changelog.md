# Changelog & Summary of Changes

This document tracks the setup and incremental changes made to the repository.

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
