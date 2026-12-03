using GiveHope.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GiveHope.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICampaignRepository _campaigns;

        public HomeController(ICampaignRepository campaigns)
        {
            _campaigns = campaigns;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _campaigns.GetPublicAsync();
            return View(list);
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
