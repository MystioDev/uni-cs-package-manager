# uni-cs-package-manager

Console-based parcel delivery service management system (**Csomagküldő szolgáltatás kezelő rendszere**) written in C# (.NET 10) for the **Haladó programozási technikák 1** course assignment.

## Overview

The application is a console desktop management system backed by **Entity Framework Core** and **SQLite** for persistent storage. Core planned capabilities include:

- **Customer management** — registering, listing, viewing, and updating senders and recipients
- **Parcel dispatch** — creating `Normal`, `Fragile`, and `Refrigerated` parcels with type-specific rules and unique tracking IDs (`PKG-YYYY-XXXXX`)
- **Lifecycle & delivery tracking** — enforcing valid status transitions (`Registered` → `Accepted` → `AtDepot` → `OutForDelivery` → `Delivered` / `DeliveryFailed` → `Returning` → `Returned`) and recording chronological tracking history
- **Search** — querying parcels by tracking ID, sender, recipient, status, parcel type, or dispatch date range
- **Reports** — EF Core / LINQ-based summaries (status counts, parcel type statistics, top 5 active senders, delivery failure reasons, period statistics, active special-handling parcels)

## Repository Structure

```text
.
├── .config/                        # Local dotnet tool manifest (dotnet-ef)
├── Data/                           # EF Core AppDbContext, DatabaseInitializer, and Migrations/
├── Exceptions/                     # Domain/business rule exceptions
├── Extensions/                     # Extension methods (PackageStatusExtensions, DeliveryFailureReasonExtensions)
├── Models/                         # Domain entities and Models/Enums/
├── Services/                       # Business logic, search, and reporting service components
├── UI/                             # Console menus and input/output helpers (CustomerMenu, PackageMenu, SearchMenu, ReportMenu, ConsoleHelper)
├── .docs/                          # Project documentation (architecture, database, features, walkthrough, changelog)
│   ├── README.md
│   ├── codebase-walkthrough.md
│   ├── codebase-walkthrough.hu.md
│   ├── architecture.md
│   ├── customer-management.md
│   ├── database.md
│   ├── package-dispatch.md
│   ├── package-lifecycle-and-tracking.md
│   ├── package-search.md
│   ├── package-reports.md
│   └── changelog.md
├── specification/                  # Original assignment PDFs
│   ├── 01_beadando_specifikacio.pdf
│   ├── 02_ertekelhetoseg_minimumfeltetelei.pdf
│   ├── 03_ertekelesi_rendszer.pdf
│   └── md-format/                  # AI- and coding-friendly Markdown versions of the specifications
│       ├── 01_beadando_specifikacio.md
│       ├── 02_ertekelhetoseg_minimumfeltetelei.md
│       └── 03_ertekelesi_rendszer.md
├── Program.cs                      # Application entry point & console menu skeleton
├── uni-cs-package-manager.csproj   # .NET 10 project configuration
└── uni-cs-package-manager.slnx     # Solution file
```

## Documentation & Specifications

### Project Documentation (`.docs/`)

Detailed project documentation is maintained in [`.docs/`](./.docs/README.md):

- [Complete Codebase Walkthrough (EN)](./.docs/codebase-walkthrough.md) | [Teljes kódbázis-útmutató (HU)](./.docs/codebase-walkthrough.hu.md) — File-by-file and method-by-method explanation of how every component works
- [Architecture & Design Decisions](./.docs/architecture.md) — Layering, domain model, parcel inheritance, lifecycle state machine, and error handling
- [Database & EF Core Setup](./.docs/database.md) — ER schema, Fluent API configuration, SQLite setup, and EF Core migration commands
- [Customer Management (`1. Ügyfelek kezelése`)](./.docs/customer-management.md) — Customer submenu operations, validation rules, and UI separation
- [Parcel Dispatch (`2. Új csomag feladása`)](./.docs/package-dispatch.md) — Package types, tracking number generation, and dispatch validation rules
- [Parcel Processing & Tracking (`3. Csomag feldolgozása` & `4. Csomag nyomkövetése`)](./.docs/package-lifecycle-and-tracking.md) — Lifecycle state machine, delivery failure handling, and tracking history
- [Parcel Search (`5. Csomagok keresése`)](./.docs/package-search.md) — Six EF Core/LINQ search queries and date-range validation
- [Reports & Analytics (`6. Riportok`)](./.docs/package-reports.md) — SQLite-backed EF Core/LINQ aggregations, top senders, failure stats, and active special parcels
- [Changelog & Summary of Changes](./.docs/changelog.md) — Summary of environment setup and repository changes

### Specifications (`specification/md-format/`)

Markdown conversions of the official Hungarian course PDFs are located in [`specification/md-format/`](./specification/md-format/) for easier reading, diffing, and use with coding/AI tools:

| Document | Markdown | Original PDF | Description |
| --- | --- | --- | --- |
| Assignment Specification | [01_beadando_specifikacio.md](./specification/md-format/01_beadando_specifikacio.md) | [01_beadando_specifikacio.pdf](./specification/01_beadando_specifikacio.pdf) | Full functional, domain, EF Core, and error-handling requirements |
| Minimum Requirements | [02_ertekelhetoseg_minimumfeltetelei.md](./specification/md-format/02_ertekelhetoseg_minimumfeltetelei.md) | [02_ertekelhetoseg_minimumfeltetelei.pdf](./specification/02_ertekelhetoseg_minimumfeltetelei.pdf) | Mandatory baseline criteria required for the submission to be graded |
| Grading Rubric | [03_ertekelesi_rendszer.md](./specification/md-format/03_ertekelesi_rendszer.md) | [03_ertekelesi_rendszer.pdf](./specification/03_ertekelesi_rendszer.pdf) | Grade levels (2–5) and technical evaluation criteria |

## Tech Stack

- **Language / Runtime:** C# / .NET 10 (`net10.0`)
- **Data Access (per specification):** Entity Framework Core + SQLite (with EF Core migrations)

## Getting Started

### Build & Run Locally

```bash
dotnet restore
dotnet build
dotnet run
```
