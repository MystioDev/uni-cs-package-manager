# Parcel Processing & Tracking (`3. Csomag feldolgozása` & `4. Csomag nyomkövetése`)

Documentation for parcel lifecycle processing, delivery attempt handling, and chronological tracking history implementing **Sections 6, 7, and 8** of the [assignment specification](../specification/md-format/01_beadando_specifikacio.md#6-a-csomag-állapotai-és-életciklusa).

## Architecture & Responsibilities

| Component | File | Role |
| --- | --- | --- |
| Processing & Tracking UI | `UI/PackageMenu.cs` | Interactive `ProcessPackage` and `TrackPackage` flows, context-sensitive next-action menus, failure reason selection, and `BusinessRuleException` feedback |
| Display Helpers | `UI/ConsoleHelper.cs` | `PrintPackageDetails` (shared basic + type-specific + chronological tracking output) and `PrintPackages` |
| Lifecycle & Tracking Service | `Services/PackageService.cs` | State transition dictionary enforcement, LINQ-based failed attempt counting, atomic status + `TrackingEntry` persistence, and tracking queries |
| Label Extensions | `Extensions/PackageStatusExtensions.cs`, `Extensions/DeliveryFailureReasonExtensions.cs` | Terminal status check (`IsTerminal()`) and Hungarian display labels for statuses and failure reasons |

## Lifecycle State Rules (`ProcessPackage`)

- **State Transitions (`AllowedTransitions`)**:
  - `Registered` → `Accepted`
  - `Accepted` → `AtDepot`
  - `AtDepot` → `OutForDelivery`
  - `OutForDelivery` → `Delivered` or `DeliveryFailed`
  - `DeliveryFailed` → `OutForDelivery` (only when failed attempts `< 3`) or `Returning`
  - `Returning` → `Returned`
  - `Delivered` and `Returned` are terminal states (`IsTerminal()`); no further transitions are allowed.
- **Service-Layer Enforcement**: Both UI menus and `PackageService` (`TransitionStatus`, `RecordFailedDelivery`) validate allowed transitions, terminal-state protection, and the 3-attempt cap (`MaxDeliveryAttempts = 3`). Failed validations throw `BusinessRuleException` without mutating database state.
- **Delivery Failure Handling**: Recording `DeliveryFailed` is only permitted from `OutForDelivery` and requires selecting one of the three fixed `DeliveryFailureReason` enum values (`RecipientNotAvailable`, `AddressNotFound`, `RecipientRefused`). After 3 `DeliveryFailed` tracking entries, `GetAvailableNextStatuses` removes `OutForDelivery` so only `Returning` can be chosen.
- **Synchronized Tracking Entries**: Every successful transition updates `Package.Status` and appends a `TrackingEntry` (`Timestamp`, `Status`, optional `Note`, optional `FailureReason`) in the same `SaveChanges()` call.

## Tracking View (`TrackPackage`)

`GetPackageWithTrackingHistory` loads the parcel (including `Sender`, `Recipient`, and `TrackingHistory` ordered oldest-first by `Timestamp`, then `Id`) by normalized tracking ID (`PKG-ÉÉÉÉ-XXXXX`) and renders:

- Tracking ID, package type, sender, recipient, owned delivery address, weight, dispatch timestamp, and current status
- Type-specific details (`FragilityLevel` + `HandlingInstructions` for `FragilePackage`; temperature range for `RefrigeratedPackage`)
- Full chronological tracking timeline showing timestamps, statuses, failure reasons, and optional notes.
