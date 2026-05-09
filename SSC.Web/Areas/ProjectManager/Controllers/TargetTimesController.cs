using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Models;
using SSC.Web.Models.Admin;
using SSC.Web.Models.ProjectManager;
using SSC.Web.Services;

namespace SSC.Web.Areas.ProjectManager.Controllers
{
    [Area("ProjectManager")]
    [Authorize(Roles = "Project Manager,Admin")]
    public sealed class TargetTimesController : Controller
    {
        private readonly ISscApiClient _apiClient;

        public TargetTimesController(ISscApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var rows = await _apiClient.GetAsync<ApiResult<IReadOnlyList<TargetDeliveryTimeViewModel>>>(
                "api/project-manager/target-times",
                cancellationToken);
            var lookups = await _apiClient.GetAsync<ApiResult<AdminLookupDataViewModel>>(
                "api/admin/lookups",
                cancellationToken);
            ViewBag.Lookups = lookups?.Data ?? new AdminLookupDataViewModel();
            return View(rows?.Data ?? Array.Empty<TargetDeliveryTimeViewModel>());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SaveTargetDeliveryTimeViewModel model, CancellationToken cancellationToken)
        {
            using var _ = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, "api/project-manager/target-times")
                {
                    Content = JsonContent.Create(model)
                },
                cancellationToken);
            return RedirectToAction(nameof(Index));
        }
    }
}
