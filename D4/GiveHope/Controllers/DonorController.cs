using GiveHope.Models;
using GiveHope.Repositories;
using GiveHope.Services;
using GiveHope.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GiveHope.Controllers
{
    [Authorize(Roles = "Donor")]
    public class DonorController : Controller
    {
        private readonly ICampaignRepository _campaigns;
        private readonly IDonationRepository _donations;
        private readonly INgoRepository _ngos;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IDashboardService _dashboard;
        private readonly INotificationService _notifications;

        public DonorController(
            ICampaignRepository campaigns,
            IDonationRepository donations,
            INgoRepository ngos,
            UserManager<ApplicationUser> userManager,
            IDashboardService dashboard,
            INotificationService notifications)
        {
            _campaigns = campaigns;
            _donations = donations;
            _ngos = ngos;
            _userManager = userManager;
            _dashboard = dashboard;
            _notifications = notifications;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var model = new DonorDashboardViewModel
            {
                Donations = (await _donations.GetByDonorAsync(userId)).ToList(),
                Campaigns = (await _campaigns.GetPublicAsync()).ToList()
            };
            model.TotalDonated = model.Donations.Sum(d => d.Amount);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Donate(DonateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Please enter an amount between Rs. 100 and Rs. 1,000,000." });
            }

            var campaign = await _campaigns.GetByIdAsync(model.CampaignId);
            if (campaign == null || campaign.Status != "Active" || campaign.NgoStatus != "Approved")
            {
                return Json(new { success = false, message = "This campaign is not accepting donations." });
            }

            var donation = new Donation
            {
                CampaignId = model.CampaignId,
                DonorId = _userManager.GetUserId(User),
                Amount = model.Amount,
                PaymentMethod = model.PaymentMethod,
                IsAnonymous = model.IsAnonymous
            };

            var newRaised = await _donations.DonateAsync(donation);

            var percent = (int)Math.Min(100, newRaised * 100 / campaign.TargetAmount);
            var status = newRaised >= campaign.TargetAmount ? "Completed" : "Active";

            _dashboard.ClearCache();

            var donorName = model.IsAnonymous ? "An anonymous donor" : (await _userManager.GetUserAsync(User))?.FullName;
            var text = donorName + " donated Rs. " + model.Amount.ToString("N0") + " to \"" + campaign.Title + "\".";

            var ngo = await _ngos.GetByIdAsync(campaign.NgoId);
            if (ngo != null)
            {
                await _notifications.NotifyUserAsync(ngo.UserId, "New donation", text, "donation");
            }
            await _notifications.NotifyAdminsAsync("New donation", text, "donation");

            return Json(new
            {
                success = true,
                message = "Thank you! Your donation was recorded (demo payment).",
                raised = newRaised,
                percent = percent,
                status = status
            });
        }
    }
}
