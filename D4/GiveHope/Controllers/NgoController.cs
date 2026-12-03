using GiveHope.Models;
using GiveHope.Repositories;
using GiveHope.Services;
using GiveHope.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GiveHope.Controllers
{
    [Authorize(Roles = "NGO")]
    public class NgoController : Controller
    {
        private readonly INgoRepository _ngos;
        private readonly ICampaignRepository _campaigns;
        private readonly IDonationRepository _donations;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IDashboardService _dashboard;
        private readonly INotificationService _notifications;

        public NgoController(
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
            var ngo = await GetMyNgoAsync();
            var model = new NgoDashboardViewModel { Ngo = ngo };

            if (ngo != null)
            {
                model.Campaigns = (await _campaigns.GetByNgoAsync(ngo.Id)).ToList();
                model.TotalRaised = model.Campaigns.Sum(c => c.RaisedAmount);
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            if (!await IsApprovedAsync())
            {
                TempData["Error"] = "Your NGO must be approved by the admin before you can create campaigns.";
                return RedirectToAction("Index");
            }

            return View(new CreateCampaignViewModel { Deadline = DateTime.Today.AddDays(30) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCampaignViewModel model)
        {
            var ngo = await GetMyNgoAsync();
            if (ngo == null || ngo.Status != "Approved")
            {
                TempData["Error"] = "Your NGO must be approved by the admin before you can create campaigns.";
                return RedirectToAction("Index");
            }

            if (model.Deadline.Date < DateTime.Today)
            {
                ModelState.AddModelError("Deadline", "Deadline cannot be in the past.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _campaigns.AddAsync(new Campaign
            {
                NgoId = ngo.Id,
                Title = model.Title,
                Category = model.Category,
                TargetAmount = model.TargetAmount,
                Deadline = model.Deadline,
                Description = model.Description
            });

            _dashboard.ClearCache();
            await _notifications.NotifyAdminsAsync(
                "New campaign",
                ngo.Name + " created the campaign \"" + model.Title + "\".",
                "campaign");

            TempData["Success"] = "Campaign created successfully.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Donations()
        {
            var ngo = await GetMyNgoAsync();
            if (ngo == null)
            {
                return RedirectToAction("Index");
            }

            var list = (await _donations.GetByNgoAsync(ngo.Id)).ToList();
            return View(list);
        }

        private async Task<Ngo> GetMyNgoAsync()
        {
            return await _ngos.GetByUserIdAsync(_userManager.GetUserId(User));
        }

        private async Task<bool> IsApprovedAsync()
        {
            var ngo = await GetMyNgoAsync();
            return ngo != null && ngo.Status == "Approved";
        }
    }
}
