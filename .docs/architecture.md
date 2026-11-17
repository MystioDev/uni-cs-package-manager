# Architecture & Design Decisions

This document describes the application structure and key design choices aligned with the [assignment specification](../specification/md-format/01_beadando_specifikacio.md) and [grading rubric](../specification/md-format/03_ertekelesi_rendszer.md).

## Layering & Separation of Concerns

The codebase separates user interaction from domain models, business logic, and data persistence (as required by Section 13 of the specification and Minimum Requirement 4):

| Folder / File | Responsibility |
| --- | --- |
| `Program.cs` | Console entry point, main menu loop, service/UI wiring, startup DB initialization |
| `UI/` | Console menus and input/output helpers (`CustomerMenu`, `PackageMenu`, `SearchMenu`, `ReportMenu`, `ConsoleHelper`) |
| `Models/` | Domain entities (`Customer`, `Package`, `NormalPackage`, `FragilePackage`, `RefrigeratedPackage`, `DeliveryAddress`, `TrackingEntry`) and `Models/Enums/` |
| `Services/` | Business logic & query/report components (`CustomerService`, `PackageService`, `SearchService`, `ReportService`) |
| `Data/` | EF Core `AppDbContext`, Fluent API configuration, `DatabaseInitializer`, and `Data/Migrations/` |
| `Exceptions/` | Domain/business rule exception types (`BusinessRuleException`) |
| `Extensions/` | Helper extension methods (`PackageStatusExtensions`, `DeliveryFailureReasonExtensions`) |

## Domain Model

### Parcel Inheritance (`Package`)

`Package` is modeled as an `abstract` base class with three concrete subclasses:

- `NormalPackage` (`MaxWeightKg = 30.0`, no extra fields)
- `FragilePackage` (`MaxWeightKg = 10.0`, `FragilityLevel`, `HandlingInstructions`)
- `RefrigeratedPackage` (`MaxWeightKg = 20.0`, `MinTemperatureCelsius`, `MaxTemperatureCelsius`, valid range `-30 °C` to `+20 °C`)

Using **Table-Per-Hierarchy (TPH)** in EF Core stores all parcels in a single `Packages` table differentiated by a string `PackageType` discriminator (`"Normal"`, `"Fragile"`, `"Refrigerated"`). This avoids code duplication for shared fields (`TrackingNumber`, `Sender`, `Recipient`, `DeliveryAddress`, `WeightKg`, `CreatedAt`, `Status`, `TrackingHistory`) while keeping EF Core queries (`OfType<T>()`, `GroupBy`) straightforward.

### Owned Delivery Address (`DeliveryAddress`)

`DeliveryAddress` is configured as an owned entity on `Package` (`OwnsOne`). Every parcel owns a snapshot of its delivery address (`PostalCode`, `City`, `StreetName`, `StreetType`, `HouseNumber`, optional `AdditionalInfo`), so updating a `Customer` later never mutates previously dispatched parcels.

### Numeric Types for SQLite LINQ Compatibility

`WeightKg`, `MinTemperatureCelsius`, and `MaxTemperatureCelsius` use `double` (SQLite `REAL`) rather than `decimal` (`TEXT` in SQLite). EF Core's SQLite provider cannot translate `Sum()`, `Average()`, or `OrderBy()` on `decimal` directly to SQL, so using `double` ensures Section 10 reports execute in SQLite without loading the entire table into memory.

## Parcel Lifecycle State Machine

`PackageService` defines the allowed state transitions via a `Dictionary<PackageStatus, PackageStatus[]>` lookup table, and `PackageStatusExtensions.IsTerminal()` identifies terminal states (`Delivered`, `Returned`).

```mermaid
stateDiagram-v2
    [*] --> Registered
    Registered --> Accepted
    Accepted --> AtDepot
    AtDepot --> OutForDelivery
    OutForDelivery --> Delivered
    OutForDelivery --> DeliveryFailed
    DeliveryFailed --> OutForDelivery : "Up to 3 total failures"
    DeliveryFailed --> Returning
    Returning --> Returned
    Delivered --> [*]
    Returned --> [*]
```

## Error Handling Strategy

- **Input validation** (invalid numbers, dates, or menu choices) is handled in the console UI layer so invalid keyboard input never crashes the application.
- **Business rule violations** (e.g., invalid status transitions, sender == recipient, excessive weight, exceeding 3 failed delivery attempts) are separated via `BusinessRuleException` in `Exceptions/BusinessRuleException.cs` so the service layer can signal domain errors cleanly to the UI.
