# Complete Codebase Walkthrough

> **Language / Nyelv:** English | [Magyar](./codebase-walkthrough.hu.md)

A file-by-file, method-by-method explanation of how **uni-cs-package-manager** (*Csomagküldő szolgáltatás kezelő rendszere*) works from startup through every menu option, service rule, LINQ query, and SQLite persistence operation.

---

## 1. High-Level Architecture & Request Flow

The application follows a clean separation of concerns between **Console UI (`UI/`)**, **Business Logic & Queries (`Services/`)**, **Domain Entities (`Models/`)**, **Cross-Cutting Helpers (`Exceptions/`, `Extensions/`)**, and **EF Core Persistence (`Data/`)**:

```mermaid
flowchart LR
    Program["Program.cs (Startup & Wiring)"] --> DBInit["DatabaseInitializer + DatabaseSeeder"]
    Program --> Helper["ConsoleHelper (Menus & I/O)"]
    Helper --> Menus["UI Menus (Customer, Package, Search, Report)"]
    Menus -->|"Calls & catches BusinessRuleException"| Services["Services (Customer, Package, Search, Report)"]
    Services -->|"LINQ & Change Tracking"| DbContext["AppDbContext (EF Core)"]
    DbContext -->|"Migrations & SQL"| SQLite[("packages.db (SQLite)")]
```

**Design principle**:
- **Input validation** (is this an integer, decimal number, valid date, or menu option `1..N`?) stays inside `UI/` (`ConsoleHelper` and menus) so keyboard typos re-prompt without throwing exceptions or touching the database.
- **Business rule validation** (weight limits, email `@` rule, `sender != recipient`, valid state transitions, 3-attempt delivery cap, `startDate <= endDate`) lives inside `Services/` and throws `BusinessRuleException`, which the UI catches cleanly and displays without crashing.

---

## 2. Entry Point (`Program.cs`)

[`Program.Main`](../Program.cs) wires the entire application in 4 steps:

1. **Database initialization**: Calls `DatabaseInitializer.Initialize()` so the SQLite schema is created/updated via EF Core migrations and seeded with specification test data if empty.
2. **DbContext & Service instantiation**: Creates one `using var dbContext = new AppDbContext()` and passes it to `CustomerService`, `PackageService`, `SearchService`, and `ReportService`.
3. **Menu instantiation**: Creates `CustomerMenu`, `PackageMenu`, `SearchMenu`, and `ReportMenu` with the required service dependencies.
4. **Main menu loop**: Calls `ConsoleHelper.RunMenu("Csomagküldő szolgáltatás kezelő rendszere", [...], exitLabel: "Kilépés")` mapping keys `"1"`–`"6"` directly to the menu handlers and `"0"` to exit.

---

## 3. Domain Model (`Models/` & `Models/Enums/`)

### 3.1. Enums (`Models/Enums/`)

| File | Values | Purpose |
| --- | --- | --- |
| `PackageStatus.cs` | `Registered (0)`, `Accepted (1)`, `AtDepot (2)`, `OutForDelivery (3)`, `DeliveryFailed (4)`, `Delivered (5)`, `Returning (6)`, `Returned (7)` | Tracks the exact lifecycle stage of a parcel and each `TrackingEntry`. |
| `FragilityLevel.cs` | `Low (0)`, `Medium (1)`, `High (2)` | Required fragility rating for `FragilePackage`. |
| `DeliveryFailureReason.cs` | `RecipientNotAvailable (0)`, `AddressNotFound (1)`, `RecipientRefused (2)` | Fixed failure reasons required when recording `DeliveryFailed`. |

### 3.2. Entities & Value Objects (`Models/`)

- **`Customer.cs`**
  - Properties: `Id`, `Name`, `Email`, `PhoneNumber`.
  - Navigation collections: `SentPackages` (packages where this customer is sender) and `ReceivedPackages` (packages where this customer is recipient).
- **`DeliveryAddress.cs`**
  - Properties: `PostalCode`, `City`, `StreetName`, `StreetType`, `HouseNumber`, optional `AdditionalInfo`.
  - `ToString()` formats the address as `"{PostalCode} {City}, {StreetName} {StreetType} {HouseNumber}"` plus `" ({AdditionalInfo})"` if provided.
  - Stored as an **owned entity** on `Package` (not on `Customer`) so later edits to a customer never alter the delivery address of already-dispatched parcels.
- **`Package.cs`** (`abstract`)
  - Shared fields across all parcel types: `Id`, `TrackingNumber`, `SenderId` + `Sender`, `RecipientId` + `Recipient`, `DeliveryAddress`, `WeightKg` (`double`), `CreatedAt`, `Status` (defaults to `PackageStatus.Registered`), and `TrackingHistory`.
  - `abstract string PackageTypeLabel { get; }` provides the Hungarian display name (`"Normál"`, `"Törékeny"`, `"Hűtést igénylő"`).
  - `virtual string? SpecialDetails => null;` provides a polymorphic summary string for parcel-type-specific attributes (ignored by EF Core because it has no setter).
- **`NormalPackage.cs`** (`: Package`)
  - Defines `MaxWeightKg = 30.0` and `PackageTypeLabel => "Normál"`. Adds no extra columns (`SpecialDetails` remains `null`).
- **`FragilePackage.cs`** (`: Package`)
  - Defines `MaxWeightKg = 10.0`, `FragilityLevel`, `HandlingInstructions`, `PackageTypeLabel => "Törékeny"`, and overrides `SpecialDetails` (`"Törékenység: ... | Kezelési utasítás: ..."`).
- **`RefrigeratedPackage.cs`** (`: Package`)
  - Defines `MaxWeightKg = 20.0`, `MinAllowedTemperatureCelsius = -30.0`, `MaxAllowedTemperatureCelsius = 20.0`, `MinTemperatureCelsius`, `MaxTemperatureCelsius`, `PackageTypeLabel => "Hűtést igénylő"`, and overrides `SpecialDetails` (`"Tárolási hőmérséklet: ... °C .. ... °C"`).
  - `WeightKg` and temperature fields use `double` (SQLite `REAL`) so EF Core can translate `Sum`, `Average`, and `OrderBy` directly into SQLite SQL (which SQLite cannot do natively on `decimal` stored as `TEXT`).
- **`TrackingEntry.cs`**
  - Represents a single chronological status change: `Id`, `PackageId` + `Package`, `Status`, `Timestamp`, optional `Note`, and optional `FailureReason`.

---

## 4. Exceptions & Extensions (`Exceptions/`, `Extensions/`)

- **`Exceptions/BusinessRuleException.cs`**
  - Custom `Exception` subclass thrown by the `Services/` layer whenever a domain constraint or business rule is violated (e.g., invalid email, `senderId == recipientId`, overweight parcel, illegal status transition, or `startDate > endDate`).
- **`Extensions/PackageStatusExtensions.cs`**
  - `IsTerminal(this PackageStatus status)`: Returns `true` for `Delivered` and `Returned`, centralizing terminal-state checks across services and UI.
  - `ToHungarianLabel(this PackageStatus status)`: Maps each enum value to its Hungarian label (`"Feladva"`, `"Átvéve"`, etc.).
- **`Extensions/DeliveryFailureReasonExtensions.cs`**
  - `ToHungarianLabel(this DeliveryFailureReason reason)`: Maps each failure reason enum to its Hungarian description (`"A címzett nem volt elérhető"`, `"A cím nem volt megtalálható"`, `"A címzett megtagadta az átvételt"`).

---

## 5. Data Layer, Migrations & Seeding (`Data/`)

### 5.1. `AppDbContext.cs`
- Exposes `DbSet<Customer>`, `DbSet<Package>`, `DbSet<NormalPackage>`, `DbSet<FragilePackage>`, `DbSet<RefrigeratedPackage>`, and `DbSet<TrackingEntry>`.
- `OnConfiguring`: Defaults to SQLite connection `"Data Source=packages.db"` if not already configured externally.
- `OnModelCreating` (Fluent API):
  - **`Customer`**: PK `Id`, required `Name` (`200`), `Email` (`255`), `PhoneNumber` (`50`).
  - **`Package`**:
    - PK `Id`, required `TrackingNumber` (`32`), **unique index** `HasIndex(p => p.TrackingNumber).IsUnique()` (`IX_Packages_TrackingNumber`) enforcing tracking ID uniqueness at the database level.
    - **TPH inheritance**: `HasDiscriminator<string>("PackageType")` maps `NormalPackage` → `"Normal"`, `FragilePackage` → `"Fragile"`, `RefrigeratedPackage` → `"Refrigerated"` in a single `Packages` table.
    - **Owned address**: `OwnsOne(p => p.DeliveryAddress, ...)` stores address columns (`DeliveryAddress_*`) directly inside `Packages`.
    - **Dual Customer FKs**: `Sender` (`SenderId` → `SentPackages`) and `Recipient` (`RecipientId` → `ReceivedPackages`) both use `DeleteBehavior.Restrict` because SQLite/EF Core require disambiguated dual FKs and customers with parcel history cannot be deleted.
  - **`FragilePackage`**: Marks `HandlingInstructions` required (`500`).
  - **`TrackingEntry`**: PK `Id`, optional `Note` (`500`), FK `PackageId` → `Package.TrackingHistory` with `DeleteBehavior.Cascade`.

### 5.2. `Data/Migrations/`
- **`20261116155330_InitialCreate.cs`** (and `.Designer.cs` + `AppDbContextModelSnapshot.cs`): Initial EF Core migration creating `Customers`, `Packages` (with TPH discriminator, owned address columns, and `IX_Packages_TrackingNumber`), and `TrackingEntries`.

### 5.3. `DatabaseInitializer.cs` & `DatabaseSeeder.cs`
- **`DatabaseInitializer.Initialize()`**:
  1. Opens a temporary `AppDbContext`.
  2. Runs `context.Database.Migrate()` to create `packages.db` and apply any pending migrations.
  3. Calls `DatabaseSeeder.SeedIfEmpty(context)`.
- **`DatabaseSeeder.SeedIfEmpty(AppDbContext context)`**:
  - Checks `if (context.Customers.Any() || context.Packages.Any()) return;` so user data is **never** overwritten or duplicated on subsequent startups.
  - When empty, seeds **6 customers** (`Kovács Anna`, `Nagy Péter`, `Szabó Eszter`, `Tóth Gábor`, `Varga Júlia`, `Horváth Bence`) and **10 parcels** (`PKG-2026-00001` – `PKG-2026-00010`) covering:
    - Specification §7 fragile parcel example (`PKG-2026-00001`, `Kovács Anna` → `Nagy Péter`, `4.5 kg`, `High`, `"Állítva szállítandó"`, `Delivered` after a failed delivery retry).
    - Specification §5.3 refrigerated range example (`PKG-2026-00002`, `+2 °C .. +8 °C`).
    - All 8 `PackageStatus` values, all 3 `DeliveryFailureReason` values (including `PKG-2026-00006` hitting 3 failed deliveries → `Returning` → `Returned`), 6 senders (to test Top 5 cutoff), active vs. finished special-handling parcels, and October/November dispatch dates.

---

## 6. Services Layer (`Services/`)

### 6.1. `CustomerService.cs`
Handles customer CRUD (excluding deletion per specification §3) and customer parcel lookups:

- **`CreateCustomer(name, email, phoneNumber)`**: Validates & normalizes inputs via `ValidateAndNormalize`, inserts `Customer`, saves changes, and returns the saved entity with its generated `Id`.
- **`GetAllCustomers()`**: Returns all customers ordered by `Id` (`AsNoTracking`).
- **`GetCustomerById(id)`**: Loads a single customer or throws `BusinessRuleException`.
- **`GetCustomerDetails(id)`**: Uses a single LINQ `.Select(c => new CustomerDetails(...))` projection to load customer fields plus `SentPackageCount` and `ReceivedPackageCount` without loading full parcel collections.
- **`UpdateCustomer(id, name, email, phoneNumber)`**: Fetches tracked `Customer`, re-validates via `ValidateAndNormalize`, updates fields, and calls `SaveChanges()`.
- **`GetSentPackages(customerId)` / `GetReceivedPackages(customerId)`**: Calls `EnsureCustomerExists`, includes `Sender` and `Recipient`, and returns parcels ordered by `CreatedAt` descending.
- **`ValidateAndNormalize`**: Trims inputs, ensures non-empty `Name`, `Email`, `PhoneNumber`, and checks that `Email` contains `@` and neither starts nor ends with `@`.

### 6.2. `PackageService.cs`
Owns parcel creation, tracking ID generation, lifecycle transitions, and delivery attempts:

- **State Machine (`AllowedTransitions`)**: A `Dictionary<PackageStatus, PackageStatus[]>` mapping each status to its permitted next statuses (`Registered` → `Accepted` → `AtDepot` → `OutForDelivery` → `Delivered`/`DeliveryFailed` → `OutForDelivery`/`Returning` → `Returned`).
- **`GetAllPackages()`**: Returns all parcels with `Sender` and `Recipient`, newest first (`CreatedAt` desc, `Id` desc).
- **`GetPackageWithTrackingHistory(trackingNumber)` & `GetPackageForProcessing(trackingNumber)`**: Both delegate to `LoadPackageWithHistory(trackingNumber, trackChanges)` which normalizes the tracking number (`Trim().ToUpperInvariant()`), includes `Sender`, `Recipient`, and `TrackingHistory` ordered chronologically (`Timestamp`, then `Id`), and throws `BusinessRuleException` if not found.
- **`GetFailedDeliveryCount(Package)`**: Computes `package.TrackingHistory.Count(e => e.Status == PackageStatus.DeliveryFailed)` via LINQ (no redundant counter column needed).
- **`GetAvailableNextStatuses(Package)`**: Returns `[]` if `package.Status.IsTerminal()`. Otherwise filters `AllowedTransitions`; if `Status == DeliveryFailed` and failed attempts `>= 3`, removes `OutForDelivery` so only `Returning` remains.
- **`TransitionStatus` & `RecordFailedDelivery` → `ExecuteTransition`**:
  - Enforces terminal-state protection, `AllowedTransitions` lookup, mandatory `DeliveryFailureReason` when `DeliveryFailed`, and the `MaxDeliveryAttempts = 3` retry cap.
  - Atomically sets `package.Status = targetStatus`, appends a new `TrackingEntry` (`Timestamp = DateTime.Now`, optional trimmed `Note`, optional `FailureReason`), and calls `_dbContext.SaveChanges()`.
- **`ValidateParticipants(senderId, recipientId)`**: Rejects `senderId == recipientId` and verifies both customers exist.
- **`CreateNormalPackage`, `CreateFragilePackage`, `CreateRefrigeratedPackage` → `RegisterPackage<TPackage>`**:
  - Validates type-specific fields (`FragilityLevel` + non-empty `HandlingInstructions`, or valid temperature numbers within `[-30, +20] °C` with `min < max`).
  - `RegisterPackage` validates participants, normalizes & defensively copies `DeliveryAddress`, checks `0 < WeightKg <= maxWeightKg` (`30` / `10` / `20`), generates the next `PKG-YYYY-XXXXX` ID via `GenerateUniqueTrackingNumber` (inspecting existing `PKG-{year}-` prefixes and incrementing `max + 1`), sets `Status = Registered`, attaches the initial `Registered` `TrackingEntry`, and saves.

### 6.3. `SearchService.cs`
Implements the 6 search queries from specification §9 (all `AsNoTracking()` with `Sender` and `Recipient` included):

- **`FindByTrackingNumber`**: Validates non-empty tracking number, normalizes to uppercase, returns matching `Package?` (or `null` so the UI prints "not found").
- **`SearchBySender` / `SearchByRecipient`**: Checks `EnsureCustomerExists`, filters by `SenderId` / `RecipientId`, orders by `CreatedAt` descending.
- **`SearchByStatus`**: Validates `Enum.IsDefined(status)`, filters by `Status`, orders by `CreatedAt` descending.
- **`SearchByPackageType<TPackage>()`**: Uses EF Core TPH `.OfType<TPackage>()` (`NormalPackage`, `FragilePackage`, or `RefrigeratedPackage`), ordered by `CreatedAt` descending.
- **`SearchByDateRange(startDate, endDate)`**: Validates `startDate.Date <= endDate.Date` (else throws `BusinessRuleException`), filters `[from, endDate.Date.AddDays(1))` to include the whole end day, and orders by `CreatedAt` **ascending**.

### 6.4. `ReportService.cs`
Implements all 6 SQLite-backed EF Core / LINQ aggregations from specification §10:

- **`GetPackageCountsByStatus()`** (10.1): `GroupBy(p => p.Status)` with `Count()` in SQLite, ordered by `Count` descending. *(Uses an anonymous projection before `OrderByDescending` + `.AsEnumerable().Select(...)` so EF Core SQLite translates `ORDER BY COUNT(*)` cleanly to SQL.)*
- **`GetPackageTypeStatistics()`** (10.2): Groups by EF Core's shadow discriminator `EF.Property<string>(p, "PackageType")`, computing `Count()`, `Sum(WeightKg)`, and `Average(WeightKg)` in SQLite, then merges with all 3 types so empty types still appear with `0`, ordered by `Count` descending.
- **`GetTopActiveSenders(count = 5)`** (10.3): Groups by `{ p.SenderId, p.Sender.Name }`, computes `Count()` and `Sum(WeightKg)` in SQLite, orders descending, and `.Take(count)` in SQL before mapping to `TopSenderReportRow`.
- **`GetDeliveryFailureReasonStats()`** (10.4): Groups `TrackingEntries` where `Status == DeliveryFailed && FailureReason != null` in SQLite, then maps all 3 `DeliveryFailureReason` enum values (including `0`-count reasons) sorted by frequency descending.
- **`GetPeriodDispatchReport(startDate, endDate)`** (10.5): Validates `startDate <= endDate`, computes period `Count`, `Sum`, `Average` in SQLite via `GroupBy(_ => 1)`, and fetches matching parcels ordered by `CreatedAt` ascending.
- **`GetActiveSpecialHandlingPackages()`** (10.6): Filters `(p is FragilePackage || p is RefrigeratedPackage) && p.Status != Delivered && p.Status != Returned` in SQLite, ordered by `CreatedAt` ascending.

---

## 7. Console UI Layer (`UI/`)

### 7.1. `ConsoleHelper.cs`
Centralizes all menu navigation, safe input parsing, and display formatting:

- **`RunMenu`**: Renders numbered options + `"0. {exitLabel}"`, reads input cleanly, exits on `"0"` or `EOF` (`null`), and prints `"Érvénytelen választás."` on unknown keys without throwing.
- **`TrySelectOption<T>` & `SelectOption`**: Shared numbered-choice loop used for package types, fragility levels, next lifecycle actions, failure reasons, search statuses, and search types (`SelectOption` returns the 1-based choice index or `null`).
- **`SelectCustomerId` & `PrintCustomerList`**: Checks empty customer list, prints `[Id] Name`, and calls `ReadInt`.
- **`ReadString`, `ReadInt`, `ReadDouble`, `ReadDate`**: Safe input readers that return `null` on `EOF` and loop with Hungarian error messages on invalid integers, decimals (accepting both `.` and `,`, rejecting `NaN`/`Infinity`), or dates (`yyyy-MM-dd`, `yyyy.MM.dd`, `yyyy/MM/dd`).
- **`PrintPackages` & `PrintPackageDetails`**: Shared single-line summary list formatter and unified full detail renderer (`title` optional, `SpecialDetails` printed when non-null, and optional chronological `TrackingHistory` ordered oldest first).

### 7.2. Feature Menus
- **`CustomerMenu.cs`**: Implements submenu `"1"` (create, list, details, update keeping existing field values on empty `Enter`, sent packages, received packages) catching `BusinessRuleException`.
- **`PackageMenu.cs`**:
  - `DispatchNewPackage()` (`"2"`): Checks `< 2` customers, prompts sender/recipient IDs + validates participants early, prompts address, chooses package type via `SelectPackageType`, reads weight via `ReadDouble`, dispatches via `CreatePackageByChoice` (prompting fragile/refrigerated extras as needed), and prints summary.
  - `ProcessPackage()` (`"3"`): Lists parcels, loads selected parcel by tracking ID, shows only valid next actions via `GetAvailableNextStatuses`, prompts failure reason when `DeliveryFailed` is chosen, reads optional note, executes transition, and prints feedback (including the 3-failure warning).
  - `TrackPackage()` (`"4"`): Prompts tracking ID and prints full details + oldest-first timeline via `ConsoleHelper.PrintPackageDetails(..., includeTrackingHistory: true)`.
- **`SearchMenu.cs`**: Implements submenu `"5"` exposing all 6 search modes and delegating each directly to `SearchService`.
- **`ReportMenu.cs`**: Implements submenu `"6"` exposing all 6 reports and delegating each directly to `ReportService`.

---

## 8. End-to-End Trace Examples

1. **Dispatching a Fragile Parcel (`2` → `PackageMenu.DispatchNewPackage`)**:
   - `PackageMenu` checks `customers.Count >= 2` and calls `PackageService.ValidateParticipants(senderId, recipientId)`.
   - After reading `DeliveryAddress`, selecting the fragile dispatch option, weight, `FragilityLevel`, and `HandlingInstructions`, `PackageService.CreateFragilePackage` validates enum & instructions, then `RegisterPackage` normalizes/copies the address, checks `0 < weight <= 10`, queries SQLite for the highest `PKG-2026-` suffix, assigns `PKG-2026-00011`, sets `Status = Registered`, adds the initial `TrackingEntry`, and saves atomically.
2. **Third Failed Delivery (`3` → `PackageMenu.ProcessPackage`)**:
   - `PackageService.RecordFailedDelivery` verifies `Status == OutForDelivery`, `Enum.IsDefined(reason)`, and `failedAttempts < 3`.
   - It appends the 3rd `DeliveryFailed` `TrackingEntry` with the selected `DeliveryFailureReason` and updates `Package.Status = DeliveryFailed`.
   - Next time `ProcessPackage` is opened for that parcel, `GetAvailableNextStatuses` sees `GetFailedDeliveryCount(package) >= 3`, filters out `OutForDelivery`, and offers only `Returning`.
3. **Oral Defense: Impact of a Requirement Change**:
   - Changing a weight limit or temperature bound → update constant on the model (`FragilePackage.MaxWeightKg`, etc.); UI labels and `PackageService` validation automatically adapt.
   - Adding a new status transition → update `AllowedTransitions` in `PackageService`, `ToHungarianLabel` in `PackageStatusExtensions`, and `GetActionLabel` in `PackageMenu`.
   - Adding a new report → add a query method in `ReportService` and one `MenuOption` in `ReportMenu`.
