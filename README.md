# ParkingSystem

Windows desktop application for parking lot ticketing and billing (*Aplikacija za naplatu parkinga*).
Operators issue barcode entry tickets, scan them at exit, calculate the fee, print receipts on a POS
printer and open the entry/exit barrier. Monthly/day cards, user management and reporting are included.

The UI and database are in Bosnian (B/H/S).

## Features

- **Entry tickets** – generates a 12-digit barcode ticket, prints it on the POS printer, opens the entry barrier.
  Refuses new tickets when the lot is full (`ParkingMjesta`).
- **Exit / billing** – scan or type the barcode (or receipt number) to close the ticket. The fee is calculated from:
  - full days × daily ticket price (`DnevnaKarta`)
  - remaining hours × hourly price (`CijenaSata`)
  - an extra hour when leftover minutes exceed the grace period (`Tolerancija`)
  - VAT is extracted from the total using `StopaPDV`
- **Lost ticket** – charged at the daily ticket price.
- **Parking cards** – monthly cards (valid until a date) and cards valid for N days, tied to license plates.
- **Car / bus tariffs** – switch the active price list (`AutoCijena`/`AutoDan` vs. `AutobusCijena`/`AutobusDan`).
- **Receipts** – POS receipt printing, reprint, cancellation (*storno*), comments on receipts.
- **Barrier control** – opens the barrier through the POS printer's cash-drawer kick signal (when `Rampa = 1`).
- **End of day** (*Zaključenje dana*) closing.
- **Users** – operator logins, admin role, login/logout log.
- **Reports** (Crystal Reports): turnover (*Promet*), receipts (*Računi*), cards (*Kartice*, *KarticeDana*),
  barrier entries/exits (*UlazIzlaz*), operator work log (*Evidencija*). Turnover can also be printed on the POS printer.

## Tech stack

| Part        | Technology |
|-------------|------------|
| UI          | C# WinForms, .NET Framework 3.5 |
| IDE         | Visual Studio 2008 solution (opens in newer VS with upgrade) |
| Database    | MySQL (stored procedures), MySql.Data 6.0.4 |
| Printing    | Microsoft POS for .NET 1.12 + Epson OPOS (TM-T88V), or raw text via Windows driver |
| Barcodes    | BarcodeLib, OnBarcode.Barcode.WinForms |
| Reports     | Crystal Reports 10.5 for Visual Studio 2008 |
| Installer   | Visual Studio Setup project (`ParkingSystemSetup`) |

## Repository layout

```
ParkingSystem.sln               Solution
ParkingSystem/                  WinForms application
  Program.cs                    Entry point: LogIn form, then Main form
  Main.cs                       Main screen: new ticket, close ticket, storno, menus
  frmZatvoriRacun.cs            Fee calculation and ticket closing
  frmKartice.cs                 Parking card management
  frmKorisnici.cs               Operator (user) management
  frmAdmin.cs                   Configuration editor
  frmPeriod.cs, frmReports.cs   Report period selection and viewer
  Racun.cs                      Ticket model, POS printing, barrier control
  Print.cs                      Receipt layout, raw printing through the Windows driver
  MySql_class.cs                Database access (stored procedure calls, config cache)
  CrystalHelper.cs              Crystal Reports helper
  Reports/                      .rpt report files and typed DataSet
  Library/                      Third-party barcode DLLs
ParkingSystemSetup/             MSI installer project
Parking_structure.sql           Database schema and stored procedures
Parking_data.sql                Sample data, including configuration values
EPSON TM-T88V Receipt.txt       Printer name used for raw printing
Uputstvo.pdf                    User manual (Bosnian)
Aplikacija za naplatu parkinga.docx   Project specification
uninstall.bat                   Uninstalls the MSI
```

## Database

Tables:

| Table               | Purpose |
|---------------------|---------|
| `racun`             | Tickets / receipts (entry, exit, hours, amount, VAT, storno, fiscal flags) |
| `kartice`           | Monthly and day-limited parking cards |
| `operater`          | Users / operators |
| `evidencijaprijava` | Login/logout log |
| `ulazizlaz`         | Barrier entry/exit/open/close log |
| `konfiguracija`     | Key/value application settings |

All data access goes through stored procedures (`sp_*`) defined in `Parking_structure.sql`.

## Configuration

Settings live in the `konfiguracija` table and are editable from the app (admin menu → *Konfiguracija*):

| Key                 | Meaning |
|---------------------|---------|
| `NazivUstanove`, `AdresaUstanove`, `PDVBroj`, `Telefon` | Company data printed on receipts |
| `NazivPoslovnice`, `AdresaPoslovnice` | Branch data |
| `Valuta`            | Currency label (e.g. `KM`) |
| `CijenaSata`        | Active hourly price |
| `DnevnaKarta`       | Active daily price / lost ticket price |
| `AutoCijena`, `AutoDan`, `AutobusCijena`, `AutobusDan` | Car and bus price lists |
| `StopaPDV`          | VAT rate in % |
| `Tolerancija`       | Grace period in minutes |
| `ParkingMjesta`     | Lot capacity |
| `BarkodPrinter`     | OPOS logical name of the POS printer |
| `TermalniPOS`       | `1` = print through OPOS, `0` = raw text through Windows driver |
| `POSPrinterName`    | Windows printer name used when `TermalniPOS = 0` |
| `Rampa`             | `1` = open barrier automatically |
| `RampaVrijeme`      | Barrier open time in ms |
| `Godina`            | Current business year |

Decimal values use a comma (`1,00`).

The database connection string is in `ParkingSystem/app.config`
(`ParkingSystem.Properties.Settings.parkingConnectionString1`).

## Setup

### Requirements

- Windows with .NET Framework 3.5
- MySQL Server 5.x
- Visual Studio 2008 (or newer, with project upgrade) with Crystal Reports for VS
- Microsoft POS for .NET 1.12 and Epson OPOS ADK (for the TM-T88V printer)

### Database

```sql
CREATE DATABASE parking CHARACTER SET utf8;
CREATE USER 'is_parking'@'%' IDENTIFIED BY '<password>';
GRANT ALL PRIVILEGES ON parking.* TO 'is_parking'@'%';
```

```bash
mysql -u root -p parking < Parking_structure.sql
mysql -u root -p parking < Parking_data.sql
```

The stored procedures are created with `DEFINER=is_parking@%`, so that user must exist before import.
Update the connection string in `ParkingSystem/app.config` to match your server and credentials.

### Build and run

1. Open `ParkingSystem.sln` in Visual Studio.
2. Make sure the references in `ParkingSystem/Library` and the Crystal Reports / POS for .NET assemblies resolve.
3. Build and run (F5). Log in with an operator account from the `operater` table.

### Installer

Build `ParkingSystemSetup` to produce `ParkingSystemSetup.msi` and `setup.exe`.
`uninstall.bat` removes the installed product.

## Usage

See `Uputstvo.pdf` for the full user manual. Typical flow:

1. Operator logs in.
2. Vehicle arrives → **Novi račun** prints a ticket and opens the entry barrier.
3. Vehicle leaves → scan the ticket barcode into the close field → fee is shown → confirm → receipt prints, exit barrier opens.
4. Card holders scan their card; valid cards pass without charge.
5. At the end of the day the admin runs **Zaključenje dana** and prints the reports.

## Notes

- Fiscal printer integration (`btnFiskaliziraj_Click`) is a stub (TODO).
- Ticket barcode printing in `Main.btnNoviRacun_Click` is commented out; re-enable it for production.
- Database credentials are stored in plain text in `app.config`. Change them for any real deployment.
