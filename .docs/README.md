# Project Documentation

Documentation for **uni-cs-package-manager** (*Csomagküldő szolgáltatás kezelő rendszere*), a C# (.NET 10) + Entity Framework Core + SQLite console application for **Haladó programozási technikák 1**.

## Contents

- [Complete Codebase Walkthrough (EN)](./codebase-walkthrough.md) | [Teljes kódbázis-útmutató (HU)](./codebase-walkthrough.hu.md) — File-by-file and method-by-method explanation of startup, domain models, EF Core, services, and UI
- [Architecture & Design Decisions](./architecture.md) — Layering, domain model, parcel inheritance, lifecycle state machine, and error handling
- [Database & EF Core Setup](./database.md) — Entity schema, Fluent API mappings, SQLite configuration, and `dotnet-ef` migration workflow
- [Customer Management (`1. Ügyfelek kezelése`)](./customer-management.md) — Submenu operations, `CustomerService` validation rules, and UI separation
- [Parcel Dispatch (`2. Új csomag feladása`)](./package-dispatch.md) — Package types, tracking number generation, and dispatch validation rules
- [Parcel Processing & Tracking (`3. Csomag feldolgozása` & `4. Csomag nyomkövetése`)](./package-lifecycle-and-tracking.md) — Lifecycle state machine, delivery failure handling, and chronological tracking history
- [Parcel Search (`5. Csomagok keresése`)](./package-search.md) — Six EF Core/LINQ search queries and date-range validation
- [Reports & Analytics (`6. Riportok`)](./package-reports.md) — SQLite-backed EF Core/LINQ aggregations, top senders, failure stats, and active special parcels
- [Changelog & Summary of Changes](./changelog.md) — Summary of repository setup, environment scaffolding, and current implementation status

## Related Course Specifications

- [Assignment Specification](../specification/md-format/01_beadando_specifikacio.md)
- [Minimum Requirements](../specification/md-format/02_ertekelhetoseg_minimumfeltetelei.md)
- [Grading Rubric](../specification/md-format/03_ertekelesi_rendszer.md)
