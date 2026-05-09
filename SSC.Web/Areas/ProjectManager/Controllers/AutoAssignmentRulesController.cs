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
    public sealed class AutoAssignmentRulesController : Controller
    {
        private readonly ISscApiClient _apiClient;

        public AutoAssignmentRulesController(ISscApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var rows = await _apiClient.GetAsync<ApiResult<IReadOnlyList<AutoAssignmentRuleViewModel>>>(
                "api/project-manager/auto-assignment-rules",
                cancellationToken);
            var lookups = await _apiClient.GetAsync<ApiResult<AdminLookupDataViewModel>>(
                "api/admin/lookups",
                cancellationToken);
            var riders = await _apiClient.GetAsync<ApiResult<IReadOnlyList<ActiveRiderViewModel>>>(
                "api/project-manager/riders/active",
                cancellationToken);
            ViewBag.Lookups = lookups?.Data ?? new AdminLookupDataViewModel();
            ViewBag.Riders = riders?.Data ?? Array.Empty<ActiveRiderViewModel>();
            return View(rows?.Data ?? Array.Empty<AutoAssignmentRuleViewModel>());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SaveAutoAssignmentRuleViewModel model, CancellationToken cancellationToken)
        {
            using var _ = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, "api/project-manager/auto-assignment-rules")
                {
                    Content = JsonContent.Create(model)
                },
                cancellationToken);
            return RedirectToAction(nameof(Index));
        }
    }
}
