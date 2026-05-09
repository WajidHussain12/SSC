using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Models;
using SSC.Web.Models.Reporting;
using SSC.Web.Services;

namespace SSC.Web.Areas.LabStaff.Controllers
{
    [Area("LabStaff")]
    [Authorize(Roles = "Lab Staff,Admin")]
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
                "api/dashboards/lab-staff",
                cancellationToken);
            return View(result?.Data ?? new DashboardViewModel { Title = "Lab Staff Dashboard" });
        }
    }
}
