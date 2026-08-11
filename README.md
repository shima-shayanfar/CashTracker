# EnvelopeTrack

> Driver Cash Envelope Tracking System - management approval prototype

EnvelopeTrack demonstrates a secure, auditable workflow for preparing, printing, receiving, and tracking driver cash envelopes. It is a fictional prototype and is not an official TTC product.

![EnvelopeTrack driver kiosk](docs/images/kiosk-home.png)

## What the prototype demonstrates

- Touch-friendly driver identification and identity confirmation
- One envelope per driver per Toronto business date
- Opaque public references that contain no badge or driver information
- Print-ready 4 x 2-inch Code 128 labels
- Operator barcode receiving and duplicate-scan protection
- Transaction search, envelope details, and audit history
- Manager dashboard and prototype driver administration
- ASP.NET Core Identity with Operator, Manager, and Administrator roles

## Quick start

Requirements: Windows and the .NET 9 SDK.

```powershell
git clone <your-repository-url>
cd TTC
$env:DOTNET_CLI_HOME="$PWD\.dotnet"
dotnet restore EnvelopeTracker.sln --configfile NuGet.Config
dotnet ef database update --project src\EnvelopeTracker.Web
dotnet run --project src\EnvelopeTracker.Web --urls http://127.0.0.1:5072
```

Open [http://127.0.0.1:5072](http://127.0.0.1:5072). Stop the application with `Ctrl+C` before rebuilding.

For screenshots, troubleshooting, database reset instructions, and a complete demonstration walkthrough, read **[Getting started](docs/GETTING-STARTED.md)**.

## Demo access

| Role | Email | Password |
|---|---|---|
| Operator | `operator@demo.local` | `Demo!Operator27` |
| Manager | `manager@demo.local` | `Demo!Manager27` |
| Administrator | `admin@demo.local` | `Demo!Admin27` |

Sample active badges: `482105`, `482106`, `482107`  
Sample inactive badges: `482118`, `482119`

![EnvelopeTrack staff sign-in](docs/images/staff-sign-in.png)

## Workflow at a glance

```mermaid
flowchart LR
    A[Driver enters badge] --> B[Confirms identity]
    B --> C[Envelope generated]
    C --> D[Code 128 label printed]
    D --> E[Operator scans envelope]
    E --> F[Envelope received]
    F --> G[Manager reviews dashboard and audit]
```

## Technology

- .NET 9 and ASP.NET Core Blazor Interactive Server
- C# and Entity Framework Core
- SQLite
- ASP.NET Core Identity
- Bootstrap 5 with custom offline CSS
- Locally generated Code 128 SVG barcodes
- xUnit

The original specification requested .NET 10, but this development computer only had .NET 9 installed. The application is structured so a future target-framework upgrade is straightforward.

## Security and privacy highlights

- Barcodes encode only an opaque public reference.
- Badge values are masked outside initial entry and authorized administration.
- Cash amounts are never collected.
- UTC timestamps are stored and Toronto business dates are handled explicitly.
- Database constraints enforce reference and daily-envelope uniqueness.
- Important state changes create safe audit events.
- Staff functionality is protected by role policies.

## Documentation

- [Getting started](docs/GETTING-STARTED.md)
- [Five-minute demo script](docs/DEMO-SCRIPT.md)
- [Security notes](docs/SECURITY-NOTES.md)
- [Production roadmap](docs/PRODUCTION-ROADMAP.md)

## Prototype limitations

- Demonstration data and local seeded accounts only
- No official employee, payroll, cash-handling, or printer integration
- Browser printing cannot confirm physical printer success
- A production deployment requires centralized identity, hosting, monitoring, privacy review, retention rules, security testing, and managed printer integration

