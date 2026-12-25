# Hospital Management System

A clean ASP.NET Core MVC hospital administration application using C#, Razor Views, custom CSS, Entity Framework Core, and Microsoft SQL Server.

## Features

- Hospital administrator login
- Dashboard summary cards
- Doctor management: add, view, search, and edit
- Staff management: add, view, search, and edit
- Appointment management: create, filter, and update status
- Responsive hospital admin UI
- Password hashing using PBKDF2
- Microsoft SQL Server database through Entity Framework Core

## Requirements

- .NET 8 SDK
- Microsoft SQL Server (including SQL Server Express)
- Any editor, including Visual Studio Code
- SQL Server Management Studio (SSMS)

## Setup

1. Install the .NET 8 SDK.
2. Install SQL Server and make sure the SQL Server service is running.
3. In SSMS, connect to your SQL Server instance, open `sql/hospital-admin.sql`, and execute the script. It creates the `hospital_management` database and its six tables.
4. Update the `DefaultConnection` value in `appsettings.json` to point to your SQL Server instance.

```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=hospital_management;Trusted_Connection=True;TrustServerCertificate=True"
```

5. Open a terminal in the project folder.
6. Run the application:

```bash
dotnet run
```

7. Open the HTTPS or HTTP URL shown in the terminal.

On first run, the application seeds the hospital administrator and initial departments. If the database and tables are not created manually, the application can create them with `EnsureCreated()`.

## Demo login

- Username: `admin`
- Password: `Admin@123`

Change the seeded password and implement a password-management screen before production use.

## Notes for production

- Replace the demo seed password.
- Use ASP.NET Core Identity for a production-grade authentication system.
- Add authorization policies and audit logging.
- Use EF Core migrations instead of `EnsureCreated()` for ongoing schema changes.
- Store secrets in environment variables or a secret manager.
- Add server-side validation, logging, backups, and HTTPS.
- Add pagination for large tables.
