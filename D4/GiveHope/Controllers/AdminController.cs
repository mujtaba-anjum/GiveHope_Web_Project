using System.Text.Json;
using GiveHope.Models;
using GiveHope.Repositories;
using GiveHope.Services;
using GiveHope.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveHope.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private const string FilterKey = "AdminDonationFilter";

        private readonly INgoRepository _ngos;
        private readonly ICampaignRepository _campaigns;
        private readonly IDonationRepository _donations;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IDashboardService _dashboard;
        private readonly INotificationService _notifications;

        public AdminController(
            INgoRepository ngos,
            ICampaignRepository campaigns,
            IDonationRepository donations,
            UserManager<ApplicationUser> userManager,
            IDashboardService dashboard,
            INotificationService notifications)
        {
            _ngos = ngos;
            _campaigns = campaigns;
            _donations = donations;
            _userManager = userManager;
            _dashboard = dashboard;
            _notifications = notifications;
        }

        public async Task<IActionResult> Index()
        {
            var model = new AdminDashboardViewModel
            {
                PendingNgos = (await _ngos.GetByStatusAsync("Pending")).ToList()
            };
            return View(model);
        }

        public async Task<IActionResult> Ngos(string status)
        {
            var list = (await _ngos.GetAllAsync()).OrderByDescending(n => n.CreatedAt).ToList();

            if (!string.IsNullOrEmpty(status))
            {
                list = list.Where(n => n.Status == status).ToList();
            }

            return View(new AdminNgosViewModel { Ngos = list, Status = status });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetNgoStatus(int id, string status)
        {
            var ngo = await _ngos.GetByIdAsync(id);
            if (ngo == null)
            {
                return Json(new { success = false, message = "NGO not found." });
            }

            var allowed = (ngo.Status, status) switch
            {
                ("Pending", "Approved") => true,
                ("Pending", "Rejected") => true,
                ("Approved", "Suspended") => true,
                ("Suspended", "Approved") => true,
                _ => false
            };

            if (!allowed)
            {
                return Json(new { success = false, message = "This change is not allowed." });
            }

            var wasSuspended = ngo.Status == "Suspended";
            await _ngos.SetStatusAsync(id, status);
            _dashboard.ClearCache();

            var action = status == "Approved" ? (wasSuspended ? "reactivated" : "approved") : status.ToLower();

            await _notifications.NotifyUserAsync(
                ngo.UserId,
                "NGO " + action,
                "Your NGO account was " + action + " by the admin.",
                status == "Approved" ? "success" : "warning");

            return Json(new { success = true, message = ngo.Name + " was " + action + " successfully." });
        }

        public async Task<IActionResult> Campaigns()
        {
            var list = (await _campaigns.GetAllAsync()).ToList();
            return View(new AdminCampaignsViewModel { Campaigns = list });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetCampaignStatus(int id, string status)
        {
            var campaign = await _campaigns.GetByIdAsync(id);
            if (campaign == null)
            {
                return Json(new { success = false, message = "Campaign not found." });
            }

            string newStatus;
            if (status == "Closed" && campaign.Status == "Active")
            {
                newStatus = "Closed";
            }
            else if (status == "Open" && campaign.Status == "Closed")
            {
                newStatus = campaign.RaisedAmount >= campaign.TargetAmount ? "Completed" : "Active";
            }
            else
            {
                return Json(new { success = false, message = "This change is not allowed." });
            }

            await _campaigns.SetStatusAsync(id, newStatus);
            _dashboard.ClearCache();

            var action = newStatus == "Closed" ? "closed" : "reopened";
            var ngo = await _ngos.GetByIdAsync(campaign.NgoId);
            if (ngo != null)
            {
                await _notifications.NotifyUserAsync(
                    ngo.UserId,
                    "Campaign " + action,
                    "Your campaign \"" + campaign.Title + "\" was " + action + " by the admin.",
                    "warning");
            }

            return Json(new { success = true, message = "Campaign " + action + "." });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCampaign(int id)
        {
            var campaign = await _campaigns.GetByIdAsync(id);
            if (campaign == null)
            {
                return Json(new { success = false, message = "Campaign not found." });
            }

            if (await _donations.HasDonationsAsync(id))
            {
                return Json(new { success = false, message = "This campaign already has donations. Close it instead of deleting it." });
            }

            await _campaigns.DeleteAsync(id);
            _dashboard.ClearCache();

            var ngo = await _ngos.GetByIdAsync(campaign.NgoId);
            if (ngo != null)
            {
                await _notifications.NotifyUserAsync(
                    ngo.UserId,
                    "Campaign deleted",
                    "Your campaign \"" + campaign.Title + "\" was deleted by the admin.",
                    "warning");
            }

            return Json(new { success = true, message = "Campaign deleted." });
        }

        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users.OrderBy(u => u.FullName).ToListAsync();
            var rows = new List<AdminUserRow>();

            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                rows.Add(new AdminUserRow
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    City = u.City,
                    Role = roles.FirstOrDefault() ?? "-",
                    CreatedAt = u.CreatedAt,
                    IsLocked = await _userManager.IsLockedOutAsync(u)
                });
            }

            return View(rows);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return Json(new { success = false, message = "User not found." });
            }

            if (user.Id == _userManager.GetUserId(User) || await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return Json(new { success = false, message = "An admin account cannot be locked." });
            }

            bool locked;
            if (await _userManager.IsLockedOutAsync(user))
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
                await _userManager.ResetAccessFailedCountAsync(user);
                locked = false;
            }
            else
            {
                await _userManager.SetLockoutEnabledAsync(user, true);
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
                locked = true;
            }

            await _userManager.UpdateSecurityStampAsync(user);

            return Json(new
            {
                success = true,
                locked = locked,
                message = user.FullName + (locked ? " was locked." : " was unlocked.")
            });
        }

        public async Task<IActionResult> Donations(DonationFilter filter, bool clear = false)
        {
            var hasFilterInUrl = Request.Query.ContainsKey("CampaignId")
                                 || Request.Query.ContainsKey("PaymentMethod")
                                 || Request.Query.ContainsKey("From")
                                 || Request.Query.ContainsKey("To");

            if (clear)
            {
                HttpContext.Session.Remove(FilterKey);
                filter = new DonationFilter();
            }
            else if (hasFilterInUrl)
            {
                HttpContext.Session.SetString(FilterKey, JsonSerializer.Serialize(filter));
            }
            else
            {
                var saved = HttpContext.Session.GetString(FilterKey);
                if (!string.IsNullOrEmpty(saved))
                {
                    filter = JsonSerializer.Deserialize<DonationFilter>(saved) ?? new DonationFilter();
                }
            }

            var donations = (await _donations.SearchAsync(filter)).ToList();

            var model = new AdminDonationsViewModel
            {
                Filter = filter,
                Donations = donations,
                CampaignOptions = (await _campaigns.GetAllAsync()).ToList(),
                Total = donations.Sum(d => d.Amount)
            };

            return View(model);
        }
    }
}
