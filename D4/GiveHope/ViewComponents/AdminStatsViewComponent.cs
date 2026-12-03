using GiveHope.Services;
using Microsoft.AspNetCore.Mvc;

namespace GiveHope.ViewComponents
{
    public class AdminStatsViewComponent : ViewComponent
    {
        private readonly IDashboardService _dashboard;

        public AdminStatsViewComponent(IDashboardService dashboard)
        {
            _dashboard = dashboard;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View(await _dashboard.GetStatsAsync());
        }
    }
}
