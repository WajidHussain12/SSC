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
    public sealed class AssignmentsController : Controller
    {
        private readonly ISscApiClient _apiClient;

        public AssignmentsController(ISscApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var result = await _apiClient.GetAsync<ApiResult<IReadOnlyList<BmuRiderAssignmentViewModel>>>(
                "api/project-manager/assignments",
                cancellationToken);
            return View(result?.Data ?? Array.Empty<BmuRiderAssignmentViewModel>());
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            return View(await BuildCreatePageAsync(new CreateBmuRiderAssignmentViewModel(), null, cancellationToken));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateBmuRiderAssignmentViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(await BuildCreatePageAsync(model, "Please correct the highlighted fields.", cancellationToken));
            }

            using var response = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, "api/project-manager/assignments")
                {
                    Content = JsonContent.Create(model)
                },
                cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<ApiResult<BmuRiderAssignmentViewModel>>(cancellationToken);
            if (result?.Success == true)
            {
                return RedirectToAction(nameof(Details), new { id = result.Data!.Id });
            }

            return View(await BuildCreatePageAsync(model, result?.Message ?? "Assignment could not be created.", cancellationToken));
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
        {
            var result = await _apiClient.GetAsync<ApiResult<BmuRiderAssignmentViewModel>>(
                $"api/project-manager/assignments/{id}",
                cancellationToken);

            return result?.Data is null
                ? RedirectToAction(nameof(Index))
                : View(result.Data);
        }

        private async Task<AssignmentCreatePageViewModel> BuildCreatePageAsync(
            CreateBmuRiderAssignmentViewModel form,
            string? error,
            CancellationToken cancellationToken)
        {
            var pending = await _apiClient.GetAsync<ApiResult<IReadOnlyList<BmuPendingSampleSummaryViewModel>>>(
                "api/project-manager/bmus/pending-samples",
                cancellationToken);
            var riders = await _apiClient.GetAsync<ApiResult<IReadOnlyList<ActiveRiderViewModel>>>(
                "api/project-manager/riders/active",
                cancellationToken);
            var lookups = await _apiClient.GetAsync<ApiResult<AdminLookupDataViewModel>>(
                "api/admin/lookups",
                cancellationToken);

            return new AssignmentCreatePageViewModel
            {
                Form = form,
                PendingBmus = pending?.Data ?? Array.Empty<BmuPendingSampleSummaryViewModel>(),
                Riders = riders?.Data ?? Array.Empty<ActiveRiderViewModel>(),
                Lookups = lookups?.Data ?? new AdminLookupDataViewModel(),
                ErrorMessage = error
            };
        }
    }
}
