# GiveHope - Deliverable 4 (50% milestone)

ASP.NET Core MVC (.NET 9) + Identity + Dapper + Generic Repository + View Components + Session +
SignalR + In-memory cache. It builds on Deliverable 3 (Ajax, Dapper, repositories, DI, Identity, IIS).

## Run in Visual Studio
1. Open `GiveHope_D4.sln`.
2. Press F5. The first run creates the database `GiveHopeD4` in `(localdb)\MSSQLLocalDB`,
   the tables, the roles and some demo data.
3. Demo logins:

| Role  | Email               | Password  | Note |
|-------|---------------------|-----------|------|
| Admin | admin@givehope.com  | Admin@123 | |
| NGO   | ngo@givehope.com    | Ngo@1234  | approved NGO with 3 campaigns |
| NGO   | ngo2@givehope.com   | Ngo@1234  | waiting for approval (try Approve / Reject as admin) |
| Donor | donor@givehope.com  | Donor@123 | |

To see the live notifications: log in as Admin in one browser window and as Donor in another
browser (or a private window), then donate. The admin gets a pop-up and the bell counter goes up.

## Where is each D4 requirement?
| Requirement | Where |
|-------------|-------|
| Generic repository | `Repositories/IRepository.cs`, `Repositories/Repository.cs` (Dapper, works for any table) |
| Specific repositories reuse it | `NgoRepository`, `CampaignRepository`, `DonationRepository` inherit `Repository<T>` and add their own queries |
| Dependency Injection | `Program.cs` (`AddScoped(typeof(IRepository<>), typeof(Repository<>))` and the services) |
| View components | `ViewComponents/AdminStats`, `TopCampaigns`, `NotificationBell` + `Views/Shared/Components/*` |
| Sessions | `AddSession` / `UseSession` in `Program.cs`; `AdminController.Donations` remembers the filter in the Session |
| SignalR notifications | `Hubs/NotificationHub.cs`, `Services/NotificationService.cs`, `wwwroot/js/notifications.js` (also saved in the `Notifications` table, so they show in the bell after the next login) |
| In-memory cache | `Services/DashboardService.cs` (`IMemoryCache`; the cache is cleared when the data changes) |
| Azure | see "Deploy on Azure" below |

## Admin role (what the admin can do)
- Dashboard: statistic boxes and top campaigns (view components, cached) + NGOs waiting for approval.
- NGOs: approve, reject, suspend, reactivate. A suspended NGO is hidden from the public site and cannot create campaigns.
- Campaigns: close, reopen, delete (only if it has no donations).
- Users: lock and unlock donors and NGOs (a locked user is logged out and cannot log in).
- Donations: all donations with a filter (campaign, payment method, dates) and the total. The filter is kept in the Session.
- Live notifications (SignalR): new NGO, new campaign, new donation. NGOs are notified about donations
  and about what the admin did with their NGO or campaigns.

## Deploy on Azure (App Service + Azure SQL)
The app is ready for Azure: the connection string can be replaced from the portal and no code change is needed.
1. Azure portal -> create a **SQL Database** (and its server). Under the server's Networking, allow
   Azure services and add your own IP.
2. Create an **App Service** with a .NET runtime that matches the project.
3. App Service -> Settings -> Environment variables -> Connection strings -> add
   - Name: `DefaultConnection`
   - Type: `SQLAzure`
   - Value: `Server=tcp:<server>.database.windows.net,1433;Initial Catalog=<database>;User ID=<user>;Password=<password>;Encrypt=True;MultipleActiveResultSets=True;`
4. App Service -> Settings -> Configuration -> General settings -> **Web sockets: On** (for SignalR).
5. Visual Studio: right-click the `GiveHope` project -> Publish -> Azure -> Azure App Service (Windows or Linux) -> choose the app -> Publish.
6. Open the App Service URL. The first request creates the tables and the demo data in the Azure SQL database.

Note: the cache and the Session live in the memory of one server, so keep the App Service on one instance.
