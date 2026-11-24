using GiveHope.Models;
using GiveHope.Repositories;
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
        private readonly UserManager<ApplicationUser> _userManager;

        public DonorController(
            ICampaignRepository campaigns,
            IDonationRepository donations,
            UserManager<ApplicationUser> userManager)
        {
            _campaigns = campaigns;
            _donations = donations;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var model = new DonorDashboardViewModel
            {
                Donations = (await _donations.GetByDonorAsync(userId)).ToList(),
                Campaigns = (await _campaigns.GetAllAsync()).ToList()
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
            if (campaign == null || campaign.Status != "Active")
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

            // Demo payment: we only save the record, no real money moves
            var newRaised = await _donations.AddAsync(donation);

            var percent = (int)Math.Min(100, newRaised * 100 / campaign.TargetAmount);
            var status = newRaised >= campaign.TargetAmount ? "Completed" : "Active";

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
