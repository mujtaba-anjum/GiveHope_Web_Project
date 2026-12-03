using GiveHope.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GiveHope.Controllers
{
    public class CampaignsController : Controller
    {
        private readonly ICampaignRepository _campaigns;

        public CampaignsController(ICampaignRepository campaigns)
        {
            _campaigns = campaigns;
        }

        [HttpGet]
        public async Task<IActionResult> Search(string term)
        {
            var list = await _campaigns.GetPublicAsync(term);
            return PartialView("_CampaignCards", list);
        }
    }
}
