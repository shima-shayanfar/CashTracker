# Driver Cash Envelope Tracking System

Management-approval prototype for a complete driver-to-operator cash-envelope workflow. It uses a Blazor Interactive Server UI, ASP.NET Core Identity, EF Core, SQLite, server-side business rules, opaque public references, audited state changes, and responsive/print-specific styling. All data and identities are fictional.

> Environment note: the requested .NET 10 SDK was not available on the build computer, so this runnable prototype targets .NET 9. Install .NET 9 SDK (9.0.3xx or newer). Moving to .NET 10 is expected to be a target-framework and package-version upgrade.

## Run locally

```powershell
$env:DOTNET_CLI_HOME="$PWD\.dotnet"
dotnet restore EnvelopeTracker.sln --configfile NuGet.Config
dotnet ef database update --project src\EnvelopeTracker.Web
dotnet run --project src\EnvelopeTracker.Web --launch-profile http
```

Open `http://localhost:5072`. The database is `src/EnvelopeTracker.Web/Data/app.db`; migrations and demo seeding run automatically on startup. Run tests with `dotnet test EnvelopeTracker.sln`.

## Demo credentials

| Role | Email | Password |
|---|---|---|
| Operator | operator@demo.local | Demo!Operator27 |
| Manager | manager@demo.local | Demo!Manager27 |
| Administrator | admin@demo.local | Demo!Admin27 |

Active badges include `482105`, `482106`, and `482107`. Inactive badges include `482118` and `482119`. Seeded references include `CE-<today>-7K4M9Q` and `CE-<today>-8N5R2W` (the date portion follows Toronto time).

## Architecture and assumptions

The prototype uses a compact single web project while separating domain models, EF persistence, application services, Identity, and UI components. `IEnvelopeService` owns generation, print, receive, cancellation, audit, time-zone, and transition rules. Unique database indexes protect badge, public-reference, and driver/business-date invariants. UTC timestamps and Toronto `DateOnly` business dates are stored. Badge format is assumed to be 6–10 digits. Scanner input is assumed to be a keyboard wedge that sends Enter.

The kiosk’s failed-lookups are deliberately generic. Badge values are masked outside initial entry. Barcodes/references contain no badge or driver data. Staff registration is not part of the demo workflow; seeded accounts are used. Browser print APIs cannot confirm physical printer success, so the user must explicitly confirm or use the development simulation action. No cash amounts are captured.

## Five-minute demonstration

1. Open `/kiosk`, enter `482105`, and confirm the fictional driver.
2. Generate today’s opaque reference, preview the 4×2 label, print/simulate, and finish.
3. Repeat with the same badge to demonstrate the daily uniqueness message.
4. Sign in as Operator, open `/receiving`, scan/type the new reference, and receive it. Scan again to show duplicate protection.
5. Sign in as Manager, open `/dashboard`, then `/search`, record details, audit history, and `/drivers`.

## Demo reset

Stop the development app, remove only `src/EnvelopeTracker.Web/Data/app.db`, then run the application again. Migrations and fictional demo data are recreated. This manual reset is intentionally unavailable in Production.

## Known prototype limitations

- Targets .NET 9 due to the installed SDK constraint.
- The visual barcode preview is locally rendered; production should use a verified Code 128 library/printer pipeline and scan validation.
- Browser printing cannot prove that a physical label printed.
- Rate limiting is limited to server validation boundaries; a distributed/production deployment needs durable rate-limit telemetry.
- No official employee system, payroll, cash amount, email, cloud hosting, offline queue, or printer integration.
- Staff lifecycle UI is omitted; seeded Identity accounts demonstrate authorization.

See [security notes](docs/SECURITY-NOTES.md), [production roadmap](docs/PRODUCTION-ROADMAP.md), and the standalone [demo script](docs/DEMO-SCRIPT.md).
