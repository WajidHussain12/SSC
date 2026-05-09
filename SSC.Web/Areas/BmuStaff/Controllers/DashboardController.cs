using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Models;
using SSC.Web.Models.Reporting;
using SSC.Web.Services;

namespace SSC.Web.Areas.BmuStaff.Controllers
{
    [Area("BmuStaff")]
    [Authorize(Roles = "BMU Staff,BMU Admin,Admin")]
    public sealed class DashboardController : Controller
    {
        private readonly ISscApiClient _apiClient;

        public DashboardController(ISscApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var result = await _apiClient.GetAsync<ApiResult<DashboardViewModel>>(
                "api/dashboards/bmu-staff",
                cancellationToken);
            return View(result?.Data ?? new DashboardViewModel { Title = "BMU Staff Dashboard" });
        }
    }
}
