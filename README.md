# Hospital Management System

A clean ASP.NET Core MVC hospital administration application using C#, Razor Views, custom CSS, Entity Framework Core, and MySQL.

## Features

- Hospital administrator login
- Dashboard summary cards
- Doctor management: add, view, search, and edit
- Staff management: add, view, search, and edit
- Appointment management: create, filter, and update status
- Responsive hospital admin UI
- Password hashing using PBKDF2
- MySQL database through Pomelo Entity Framework Core provider

## Requirements

- .NET 8 SDK
- MySQL Server 8+
- Any editor, including Visual Studio Code
- Optional: MySQL Workbench

## Setup

1. Install the .NET 8 SDK.
2. Install MySQL Server and make sure the MySQL service is running.
3. Open `appsettings.json`.
4. Update the connection string:

```json
"DefaultConnection": "server=localhost;port=3306;database=hospital_management;user=root;password=your_mysql_password;"
```

5. Open a terminal in the project folder.
6. Restore packages:

```bash
dotnet restore
```

7. Run the application:

```bash
dotnet run
```

8. Open the HTTPS or HTTP URL shown in the terminal.

The application creates the database and initial tables automatically using `EnsureCreated()`.

## Demo login

- Username: `admin`
- Password: `Admin@123`

Change the seeded password and implement a password-management screen before production use.

## Notes for production

- Replace the demo seed password.
- Use ASP.NET Core Identity for a production-grade authentication system.
- Add authorization policies and audit logging.
- Use EF Core migrations instead of `EnsureCreated()`.
- Store secrets in environment variables or a secret manager.
- Add server-side validation, logging, backups, and HTTPS.
- Add pagination for large tables.
