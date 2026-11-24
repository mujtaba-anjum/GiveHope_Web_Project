using Dapper;
using GiveHope.Models;
using GiveHope.Repositories;
using Microsoft.AspNetCore.Identity;

namespace GiveHope.Data
{
    public static class DbInitializer
    {
        private static readonly string[] CreateTableScripts =
        {
            @"IF OBJECT_ID('dbo.Ngos', 'U') IS NULL
              CREATE TABLE dbo.Ngos (
                  Id INT IDENTITY(1,1) PRIMARY KEY,
                  UserId NVARCHAR(450) NOT NULL,
                  Name NVARCHAR(150) NOT NULL,
                  RegistrationNumber NVARCHAR(50) NULL,
                  City NVARCHAR(80) NULL,
                  Status NVARCHAR(20) NOT NULL DEFAULT 'Pending',
                  CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
              )",

            @"IF OBJECT_ID('dbo.Campaigns', 'U') IS NULL
              CREATE TABLE dbo.Campaigns (
                  Id INT IDENTITY(1,1) PRIMARY KEY,
                  NgoId INT NOT NULL,
                  Title NVARCHAR(150) NOT NULL,
                  Description NVARCHAR(MAX) NULL,
                  Category NVARCHAR(50) NOT NULL,
                  TargetAmount DECIMAL(18,2) NOT NULL,
                  RaisedAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
                  Deadline DATE NOT NULL,
                  Status NVARCHAR(20) NOT NULL DEFAULT 'Active',
                  CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                  CONSTRAINT FK_Campaigns_Ngos FOREIGN KEY (NgoId) REFERENCES dbo.Ngos(Id)
              )",

            @"IF OBJECT_ID('dbo.Donations', 'U') IS NULL
              CREATE TABLE dbo.Donations (
                  Id INT IDENTITY(1,1) PRIMARY KEY,
                  CampaignId INT NOT NULL,
                  DonorId NVARCHAR(450) NOT NULL,
                  Amount DECIMAL(18,2) NOT NULL,
                  PaymentMethod NVARCHAR(30) NOT NULL,
                  IsAnonymous BIT NOT NULL DEFAULT 0,
                  CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                  CONSTRAINT FK_Donations_Campaigns FOREIGN KEY (CampaignId) REFERENCES dbo.Campaigns(Id)
              )"
        };

        public static async Task InitializeAsync(IServiceProvider services)
        {
            var db = services.GetRequiredService<ApplicationDbContext>();
            await db.Database.EnsureCreatedAsync();

            var dapper = services.GetRequiredService<DapperContext>();
            using (var connection = dapper.CreateConnection())
            {
                foreach (var script in CreateTableScripts)
                {
                    await connection.ExecuteAsync(script);
                }
            }

            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            foreach (var role in new[] { "Admin", "NGO", "Donor" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            await CreateUserAsync(userManager, "admin@givehope.com", "Admin@123", "Site Admin", "Lahore", "Admin");
            var ngoUser = await CreateUserAsync(userManager, "ngo@givehope.com", "Ngo@1234", "Roshni Education Trust", "Lahore", "NGO");
            await CreateUserAsync(userManager, "donor@givehope.com", "Donor@123", "Ali Raza", "Lahore", "Donor");

            var ngoRepo = services.GetRequiredService<INgoRepository>();
            var campaignRepo = services.GetRequiredService<ICampaignRepository>();

            var ngo = await ngoRepo.GetByUserIdAsync(ngoUser.Id);
            if (ngo == null)
            {
                int ngoId = await ngoRepo.AddAsync(new Ngo
                {
                    UserId = ngoUser.Id,
                    Name = "Roshni Education Trust",
                    RegistrationNumber = "REG-1001",
                    City = "Lahore",
                    Status = "Approved"
                });

                await campaignRepo.AddAsync(new Campaign
                {
                    NgoId = ngoId, Title = "School Fees for Children", Category = "Education",
                    Description = "Help us pay the school fees of 100 children.",
                    TargetAmount = 50000, RaisedAmount = 30000, Deadline = DateTime.Today.AddDays(30)
                });
                await campaignRepo.AddAsync(new Campaign
                {
                    NgoId = ngoId, Title = "Ration Packs for Families", Category = "Flood Relief",
                    Description = "Flour, rice and oil for families affected by the floods.",
                    TargetAmount = 100000, RaisedAmount = 40000, Deadline = DateTime.Today.AddDays(45)
                });
                await campaignRepo.AddAsync(new Campaign
                {
                    NgoId = ngoId, Title = "Free Eye Camp", Category = "Health",
                    Description = "A free eye check-up and glasses for people in rural areas.",
                    TargetAmount = 80000, RaisedAmount = 10000, Deadline = DateTime.Today.AddDays(20)
                });
            }
        }

        private static async Task<ApplicationUser> CreateUserAsync(
            UserManager<ApplicationUser> userManager, string email, string password,
            string fullName, string city, string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = fullName,
                    City = city,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                }
            }
            return user;
        }
    }
}
