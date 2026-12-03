# GiveHope

GiveHope is a donation web application that connects donors with trusted NGOs. NGOs create campaigns,
donors support them, and an admin manages the platform.

## Technologies
ASP.NET Core MVC (.NET 9), ASP.NET Core Identity, Dapper, SQL Server (LocalDB), jQuery Ajax,
Bootstrap and SignalR.

## Features

### Visitors
- View campaigns and search them by title or category.
- Sign up as a Donor or as an NGO.

### Donor
- Donate to a campaign (demo payment), optionally anonymously.
- See donation history and the total amount donated.

### NGO
- Create campaigns after the admin has approved the NGO.
- Follow the progress of its campaigns and see the donations received.
- Receive live notifications.

### Admin
- Dashboard with statistics, NGOs waiting for approval and top campaigns.
- Approve, reject, suspend or reactivate NGOs.
- Close, reopen or delete campaigns.
- Lock and unlock users.
- View all donations and filter them by campaign, payment method and date.
- Receive live notifications.

## Concepts used
| Concept | Where |
|---------|-------|
| Generic repository | `Repositories/IRepository.cs`, `Repositories/Repository.cs` |
| Dependency Injection | `Program.cs` |
| View components | `ViewComponents/`, `Views/Shared/Components/` |
| Sessions | The admin's donation filter (`Controllers/AdminController.cs`) |
| SignalR notifications | `Hubs/NotificationHub.cs`, `Services/NotificationService.cs` |
| In-memory cache | `Services/DashboardService.cs` |

## How to run
1. Open `GiveHope_D4.sln` in Visual Studio.
2. Press F5. The first run creates the database `GiveHopeD4` in `(localdb)\MSSQLLocalDB` with demo data.

## Demo logins
| Role  | Email               | Password  |
|-------|---------------------|-----------|
| Admin | admin@givehope.com  | Admin@123 |
| NGO   | ngo@givehope.com    | Ngo@1234  |
| NGO (waiting for approval) | ngo2@givehope.com | Ngo@1234 |
| Donor | donor@givehope.com  | Donor@123 |
