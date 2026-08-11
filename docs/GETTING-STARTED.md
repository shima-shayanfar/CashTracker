# Getting started with EnvelopeTrack

This guide takes a first-time reviewer from cloning the repository to completing the driver, operator, and manager workflows.

> EnvelopeTrack is a management approval prototype using fictional demonstration data. It is not an official TTC product and does not use the official TTC logo.

## 1. What you will see

The application opens directly in the driver kiosk. Signed-out users see only the kiosk and a **Staff sign in** button.

![Driver kiosk landing page](images/kiosk-home.png)

After authentication, navigation is based on role:

| Role | Available areas |
|---|---|
| Operator | Receiving, Search, envelope details, reprint |
| Manager | Operator areas, Dashboard, Drivers, cancellation, audit history |
| Administrator | All Manager abilities and the seeded administrator identity |

## 2. Prerequisites

Install:

- Windows 10 or Windows 11
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Git
- A current version of Edge, Chrome, or Firefox

Confirm the SDK:

```powershell
dotnet --version
```

The result should begin with `9.`.

## 3. Clone and run

Open PowerShell:

```powershell
git clone <your-repository-url>
cd TTC
$env:DOTNET_CLI_HOME="$PWD\.dotnet"
dotnet restore EnvelopeTracker.sln --configfile NuGet.Config
dotnet ef database update --project src\EnvelopeTracker.Web
dotnet run --project src\EnvelopeTracker.Web --urls http://127.0.0.1:5072
```

Wait for:

```text
Now listening on: http://127.0.0.1:5072
```

Then open [http://127.0.0.1:5072](http://127.0.0.1:5072).

Keep the PowerShell window open while using the application. Press `Ctrl+C` to stop it. Always stop the running application before rebuilding; otherwise Windows may report that `EnvelopeTracker.Web.exe` is locked.

## 4. Demonstration accounts and badges

| Role | Email | Password |
|---|---|---|
| Operator | `operator@demo.local` | `Demo!Operator27` |
| Manager | `manager@demo.local` | `Demo!Manager27` |
| Administrator | `admin@demo.local` | `Demo!Admin27` |

Active driver badges:

- `482105`
- `482106`
- `482107`

Inactive badges for safe rejection testing:

- `482118`
- `482119`

## 5. Driver kiosk walkthrough

1. Open the kiosk at `/`.
2. Enter or scan an unused active badge.
3. Select **Continue**.
4. Check the displayed name and masked badge.
5. Select **Yes, this is me**.
6. Select **Print label** to open the dedicated 4 x 2-inch print document.
7. Print or return to the kiosk and select **Simulate successful print**.
8. Record the public envelope reference for the operator demonstration.
9. Finish the workflow.

Repeat the same badge to demonstrate the one-envelope-per-Toronto-business-date protection.

### Recommended print settings

- Paper size: 4 x 2 inches
- Scale: 100%
- Margins: None
- Headers and footers: Off
- Orientation: Landscape if the printer driver requests it

The barcode contains only the opaque `CE-YYYYMMDD-XXXXXX` reference. It does not contain a badge number or driver name.

## 6. Staff sign-in

Select **Staff sign in** from the kiosk header and use one of the seeded accounts.

![Staff sign-in page](images/staff-sign-in.png)

For the complete demonstration, sign in as the Manager. The prototype does not require a password change.

## 7. Operator receiving walkthrough

1. Open **Receiving**.
2. Scan the printed barcode or type the public reference.
3. Press Enter or select **Find envelope**.
4. Verify the driver, masked badge, business date, and current status.
5. Select **Receive envelope**.
6. Scan the reference again to demonstrate duplicate-receipt protection.

![Operator receiving screen](images/operator-receiving.png)

The scan field supports a keyboard-wedge barcode scanner that types the reference and sends Enter.

## 8. Manager walkthrough

Open **Dashboard** to review today’s activity and all outstanding envelopes.

![Manager operations dashboard](images/manager-dashboard.png)

Continue with:

1. Open **Envelope search**.
2. Filter by public reference, driver, badge, status, or date.
3. Open **Details** to review timestamps, print count, receiving user, and audit history.
4. Test an authorized reprint using a required reason.
5. Open **Drivers** to review fictional prototype drivers.
6. Select **Edit** to open the driver editor without losing the table position.

![Driver administration editor](images/driver-editor.png)

Do not save changes during a standard manager presentation unless driver maintenance is part of the scenario.

## 9. Run the automated tests

Stop the web application with `Ctrl+C`, then run:

```powershell
dotnet test EnvelopeTracker.sln
```

The tests cover reference privacy and formatting, driver validation, daily uniqueness, cancellation, next-day generation, receipt protection, reprint rules, barcode generation, and SQLite constraints.

## 10. Reset demonstration data

Stop the application. Remove only the prototype SQLite database:

```powershell
Remove-Item -LiteralPath .\src\EnvelopeTracker.Web\Data\app.db
dotnet run --project src\EnvelopeTracker.Web --urls http://127.0.0.1:5072
```

Migrations and fictional seed data are recreated at startup. Never use this reset approach for a production database.

## 11. Troubleshooting

### The executable is locked

Stop the terminal running the application with `Ctrl+C`. If it was launched in the background:

```powershell
Get-Process EnvelopeTracker.Web -ErrorAction SilentlyContinue | Stop-Process
```

Then run `dotnet build EnvelopeTracker.sln` again.

### Port 5072 is already in use

Either stop the existing process or choose another port:

```powershell
dotnet run --project src\EnvelopeTracker.Web --urls http://127.0.0.1:5073
```

### Database schema error

```powershell
dotnet ef database update --project src\EnvelopeTracker.Web
```

For a disposable demonstration database, use the reset instructions above.

### Badge already has an envelope today

This is expected behavior. Use another active sample badge or reset the demonstration database.

## 12. Five-minute manager presentation

1. Show the kiosk and enter an active badge.
2. Confirm the fictional driver and generate the envelope.
3. Show the privacy-safe Code 128 label.
4. Repeat the badge to demonstrate daily duplicate protection.
5. Sign in and receive the original envelope.
6. Show duplicate scan protection.
7. Open the dashboard, search, details, and audit history.
8. Close with the security controls and [production roadmap](PRODUCTION-ROADMAP.md).

