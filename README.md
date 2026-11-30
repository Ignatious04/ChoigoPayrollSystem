# Choigo Payroll System

A desktop payroll system with QR code attendance, built for CHOIGO. Employees clock in and out by scanning a personal QR code with a webcam, and the system turns attendance into computed payroll and PDF payslips.

> Event-Driven Programming project, BS Information Technology, STI College Angeles (2025)

## Screenshots

<table>
  <tr>
    <td align="center"><img src="screenshots/attendance.png" width="260"><br>QR attendance</td>
    <td align="center"><img src="screenshots/payroll.png" width="260"><br>Payroll computation</td>
    <td align="center"><img src="screenshots/payslip.png" width="260"><br>PDF payslip</td>
  </tr>
</table>

## Features

- **QR code attendance:** employees scan their QR code at a webcam to time in and out; the system checks that the code and employee are valid
- **Automatic time computation:** hours worked, minutes late (after a configurable grace period), and overtime hours
- **Employee management:** profiles, photos, positions, pay rates, and shifts
- **QR code generation and delivery:** each employee gets a unique QR code, which can be emailed to them
- **Holiday handling:** mark days as holidays, with pay multipliers applied to payroll
- **Payroll computation:** gross pay, overtime pay, late deductions, SSS, PhilHealth, and Pag-IBIG contributions, and net pay. Contributions are prorated from monthly amounts (÷ 4.333 weeks).
- **PDF payslips and reports:** generate a payslip per employee and review payroll by period
- **Configurable settings:** required shift times, late grace period, overtime and late-deduction rates, and contribution rates
- **Admin accounts:** login and admin account management

## Tech Stack

| Area | Tools |
|------|-------|
| Language / UI | C#, Windows Forms (.NET Framework 4.8) |
| Database | Microsoft SQL Server (SQL Server Express) via `System.Data.SqlClient` |
| QR codes | ZXing.Net (generate and decode) |
| Webcam | AForge.NET (DirectShow) |
| PDF payslips | iTextSharp |
| Email | System.Net.Mail (Gmail SMTP) |

## Architecture

Layered structure, with each layer calling only the one below it:

```
User Interface Layer/    Windows Forms (login, attendance, employees, payroll, reports, settings)
Business Logic Layer/    services (payroll, attendance, QR, email, reports, settings)
Data Access Layer/       repositories with SQL queries
Entities/                data models
```

## Getting Started

### Prerequisites
- Windows with a webcam
- Visual Studio 2022 (or Build Tools) with the **.NET desktop development** workload
- SQL Server Express (and SQL Server Management Studio)

### Setup
1. Clone the repository
   ```bash
   git clone (https://github.com/Ignatious04/ChoigoPayrollSystem)
   ```
2. Create the database: open `database/schema.sql` in SSMS and run it to create `DB_Choigo`.
3. Update the server name in `Data Access Layer/DatabaseConnection.cs` to match your SQL Server instance (the default is `IGNACIO\SQLEXPRESS`).
4. Set the email credentials as environment variables (needed only for emailing QR codes). Use a Gmail (app password)(https://support.google.com/accounts/answer/185833), not your normal password:
   ```
   PAYROLL_SMTP_USER=your-address@gmail.com
   PAYROLL_SMTP_PASSWORD=your-app-password
   ```
5. Open `ChoigoPayrollSystem.sln`, restore the NuGet packages (they restore automatically on build), and press **F5**.

## Known Limitations

- Admin passwords are stored as plain text. Hashing them is planned.
- The database server name is hardcoded instead of read from configuration.
- Contribution formulas follow fixed brackets and may need updating when official rates change.

## Team
- Mel Adam Ignacio (https://github.com/Ignatious04)
