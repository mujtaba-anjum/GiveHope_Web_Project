using GiveHope.Services;
using Microsoft.AspNetCore.Mvc;

namespace GiveHope.ViewComponents
{
    public class TopCampaignsViewComponent : ViewComponent
    {
        private readonly IDashboardService _dashboard;

        public TopCampaignsViewComponent(IDashboardService dashboard)
        {
            _dashboard = dashboard;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View(await _dashboard.GetTopCampaignsAsync());
        }
    }
}
