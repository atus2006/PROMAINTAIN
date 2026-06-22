# ProMaintain

Preventive Maintenance Scheduler for IT Infrastructure.

## Strict Tech Stack

This project follows the internship PDF stack:

- ASP.NET Core 2.1
- MVC with Razor `.cshtml` views
- C#
- 3 Layer Architecture
- Entity Framework Core
- Oracle 11g

No React, Node.js, Express, Prisma, PostgreSQL, Tailwind, or other alternate web stack is used.

## Architecture

- Presentation Layer: `Controllers`, `Views`, `wwwroot`
- Business Logic Layer: `Business`
- Data Access Layer: `Data`
- Model Layer: `Models`

## Modules

- Login and logout
- Role-based access for Admin, Technician, and Viewer
- Dashboard
- IT asset management
- Preventive maintenance schedules
- Auto-generated maintenance tasks
- Maintenance checklist submission
- Maintenance history
- Alerts and notifications
- Reports
- Team access
- Preferences

## Oracle 11g Connection

Update the Oracle 11g connection string in `appsettings.json` if the instructor database details change.

```json
"ConnectionStrings": {
  "Oracle11g": "..."
}
```

## Build

```bash
dotnet restore
dotnet build
```

## Run

```bash
dotnet run
```

The app uses ASP.NET Core MVC routing:

```text
{controller=Dashboard}/{action=Index}/{id?}
```

User accounts, assets, schedules, tasks, checklist responses, and notifications are read from the instructor-provided Oracle schema.
