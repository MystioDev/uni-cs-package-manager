# Parcel Dispatch & Package Types (`2. Új csomag feladása`)

Documentation for parcel creation and type-specific rules implementing **Sections 4, 5, and 7** of the [assignment specification](../specification/md-format/01_beadando_specifikacio.md#4-új-csomag-feladása).

## Architecture & Responsibilities

| Component | File | Role |
| --- | --- | --- |
| Dispatch UI | `UI/PackageMenu.cs` | Interactive dispatch workflow (`DispatchNewPackage`), customer selection, type/fragility menus, and `BusinessRuleException` feedback |
| Console Helpers | `UI/ConsoleHelper.cs` | Safe decimal parsing (`ReadDouble`, supporting both `.` and `,`), integer parsing (`ReadInt`), and menu navigation (`RunMenu`) |
| Business & Persistence Service | `Services/PackageService.cs` | Participant validation, address normalization, type-specific constraints, `PKG-YYYY-XXXXX` tracking ID generation, initial `Registered` status & tracking entry |
| Domain Entities | `Models/Package.cs`, `NormalPackage.cs`, `FragilePackage.cs`, `RefrigeratedPackage.cs`, `DeliveryAddress.cs`, `TrackingEntry.cs` | TPH package hierarchy, owned delivery address snapshot, and initial tracking history entry |

## Supported Package Types & Constraints

1. **Normál csomag (`NormalPackage`)**
   - Weight: `> 0 kg` and `<= 30 kg`
   - No extra type-specific fields.
2. **Törékeny csomag (`FragilePackage`)**
   - Weight: `> 0 kg` and `<= 10 kg`
   - `FragilityLevel`: `Low`, `Medium`, or `High`
   - `HandlingInstructions`: required, non-empty text
3. **Hűtést igénylő csomag (`RefrigeratedPackage`)**
   - Weight: `> 0 kg` and `<= 20 kg`
   - `MinTemperatureCelsius` & `MaxTemperatureCelsius`: both within `-30 °C` to `+20 °C`, with `MinTemperatureCelsius < MaxTemperatureCelsius`

## Dispatch Rules & Automatic Fields

- **Participants (`ValidateParticipants`)**: At least two registered customers must exist; `SenderId` and `RecipientId` must both exist and cannot be the same customer.
- **Delivery Address (`DeliveryAddress`)**: `PostalCode`, `City`, `StreetName`, `StreetType`, and `HouseNumber` are required; `AdditionalInfo` is optional. Stored directly on the `Package` via EF Core `OwnsOne` so later customer edits do not alter dispatched parcels.
- **Tracking Number (`PKG-ÉÉÉÉ-XXXXX`)**: Generated per dispatch year (`PKG-2026-00001`, `PKG-2026-00002`, ...) and enforced as unique both in `PackageService` and at the SQLite index level (`IX_Packages_TrackingNumber`).
- **Initial Lifecycle State**: Every new parcel starts with `Status = PackageStatus.Registered`, `CreatedAt = DateTime.Now`, and an initial `TrackingEntry` (`Status = PackageStatus.Registered`, same timestamp).
