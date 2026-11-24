using GiveHope.Repositories;
using GiveHope.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiveHope.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly INgoRepository _ngos;
        private readonly ICampaignRepository _campaigns;

        public AdminController(INgoRepository ngos, ICampaignRepository campaigns)
        {
            _ngos = ngos;
            _campaigns = campaigns;
        }

        public async Task<IActionResult> Index()
        {
            var model = new AdminDashboardViewModel
            {
                PendingNgos = (await _ngos.GetByStatusAsync("Pending")).ToList(),
                ApprovedNgos = (await _ngos.GetByStatusAsync("Approved")).ToList(),
                Campaigns = (await _campaigns.GetAllAsync()).ToList()
            };
            model.TotalRaised = model.Campaigns.Sum(c => c.RaisedAmount);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetNgoStatus(int id, string status)
        {
            if (status != "Approved" && status != "Rejected")
            {
                return Json(new { success = false, message = "Invalid status." });
            }

            await _ngos.SetStatusAsync(id, status);
            return Json(new { success = true, message = "NGO " + status.ToLower() + " successfully." });
        }
    }
}
