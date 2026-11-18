# Database & EF Core Setup

Persistence uses **Entity Framework Core 10 (`10.0.15`)** with **SQLite** via `Microsoft.EntityFrameworkCore.Sqlite` and `Microsoft.EntityFrameworkCore.Design`.

## Entity Relationship Overview

```mermaid
erDiagram
    CUSTOMERS ||--o{ PACKAGES : "sends (SenderId)"
    CUSTOMERS ||--o{ PACKAGES : "receives (RecipientId)"
    PACKAGES ||--o{ TRACKING_ENTRIES : "has history (PackageId)"

    CUSTOMERS {
        int Id PK
        string Name
        string Email
        string PhoneNumber
    }

    PACKAGES {
        int Id PK
        string TrackingNumber UK
        int SenderId FK
        int RecipientId FK
        string DeliveryAddress_PostalCode
        string DeliveryAddress_City
        string DeliveryAddress_StreetName
        string DeliveryAddress_StreetType
        string DeliveryAddress_HouseNumber
        string DeliveryAddress_AdditionalInfo
        double WeightKg
        datetime CreatedAt
        int Status
        string PackageType
        int FragilityLevel
        string HandlingInstructions
        double MinTemperatureCelsius
        double MaxTemperatureCelsius
    }

    TRACKING_ENTRIES {
        int Id PK
        int PackageId FK
        int Status
        datetime Timestamp
        string Note
        int FailureReason
    }
```

## Fluent API Configuration (`AppDbContext`)

Configured in `Data/AppDbContext.cs`:

- **Unique Tracking Number**: `HasIndex(p => p.TrackingNumber).IsUnique()` enforces uniqueness at the SQLite schema level (`IX_Packages_TrackingNumber`).
- **Dual `Customer` ↔ `Package` Relationships**:
  - `Sender` (`SenderId`) → `Customer.SentPackages` with `DeleteBehavior.Restrict`
  - `Recipient` (`RecipientId`) → `Customer.ReceivedPackages` with `DeleteBehavior.Restrict`
- **TPH Discriminator**: `HasDiscriminator<string>("PackageType")` maps `"Normal"`, `"Fragile"`, and `"Refrigerated"`.
- **Owned Value Object**: `OwnsOne(p => p.DeliveryAddress, ...)` stores address columns inline on `Packages`.
- **Tracking History**: `Package.TrackingHistory` → `TrackingEntry.Package` with `DeleteBehavior.Cascade`.

## Migrations & Runtime Initialization

- **Default connection string**: `Data Source=packages.db` (ignored in Git via `.gitignore`).
- **Automatic startup migration**: `DatabaseInitializer.Initialize()` invokes `context.Database.Migrate()` when the application starts in `Program.cs`, ensuring the SQLite database is created and up to date from EF Core migrations.
- **Specification test data seeding**: When both `Customers` and `Packages` are empty on first startup, `DatabaseSeeder.SeedIfEmpty(context)` seeds 6 customers and 10 parcels (`PKG-2026-00001` – `PKG-2026-00010`) covering all 3 parcel types, all 8 lifecycle statuses, all 3 delivery failure reasons (including the specification Section 5.3 and Section 7 examples), and multi-month dispatch dates without ever overwriting existing database data.
- **Local EF Core CLI tool**: `dotnet-ef` (`10.0.15`) is pinned in `.config/dotnet-tools.json`.

### Useful Commands

```bash
# Restore local dotnet tools (if needed on a fresh clone)
dotnet tool restore

# Add a new migration after changing models or AppDbContext
dotnet tool run dotnet-ef migrations add <MigrationName> --output-dir Data/Migrations

# Apply pending migrations manually to packages.db
dotnet tool run dotnet-ef database update
```
