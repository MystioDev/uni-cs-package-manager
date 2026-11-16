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
├── docs/                           # Project documentation (architecture, design notes, usage, etc.)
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
├── uni-cs-package-manager.slnx     # Solution file
└── Dockerfile                      # Container build/runtime definition
```

## Documentation & Specifications

### Project Documentation (`docs/`)

The [`docs/`](./docs/) directory is reserved for project-specific documentation (architecture decisions, data model / ER diagrams, EF Core migration notes, developer guides, and oral defense preparation notes).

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
- **Containerization:** Docker (see [`Dockerfile`](./Dockerfile))

## Getting Started

### Build & Run Locally

```bash
dotnet restore
dotnet build
dotnet run
```

### Run with Docker

```bash
docker build -t uni-cs-package-manager .
docker run -it --rm uni-cs-package-manager
```
