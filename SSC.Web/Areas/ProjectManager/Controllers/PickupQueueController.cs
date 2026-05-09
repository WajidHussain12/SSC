using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Models;
using SSC.Web.Models.PickupRequests;
using SSC.Web.Services;

namespace SSC.Web.Areas.ProjectManager.Controllers
{
    [Area("ProjectManager")]
    [Authorize(Roles = "Project Manager,Admin")]
    public sealed class PickupQueueController : Controller
    {
        private readonly ISscApiClient _apiClient;

        public PickupQueueController(ISscApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var queue = await _apiClient.GetAsync<ApiResult<IReadOnlyList<PickupRequestViewModel>>>(
                "api/project-manager/pickup-queue",
                cancellationToken);
            var riders = await _apiClient.GetAsync<ApiResult<IReadOnlyList<AvailableRiderViewModel>>>(
                "api/project-manager/riders/available?includeBusy=true",
                cancellationToken);

            return View(new PickupRequestPageViewModel
            {
                Title = "Project Manager Pickup Queue",
                Description = "Review BMU pickup requests and assign riders before pickup.",
                Requests = queue?.Data ?? Array.Empty<PickupRequestViewModel>(),
                Riders = riders?.Data ?? Array.Empty<AvailableRiderViewModel>(),
                SuccessMessage = TempData["SuccessMessage"] as string,
                ErrorMessage = TempData["ErrorMessage"] as string
            });
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
        {
            var result = await _apiClient.GetAsync<ApiResult<PickupRequestDetailViewModel>>(
                $"api/project-manager/pickup-queue/{id}",
                cancellationToken);
            return result?.Data is null ? RedirectToAction(nameof(Index)) : View(result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Assign(AssignPickupRequestsViewModel model, CancellationToken cancellationToken)
        {
            using var response = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, "api/project-manager/pickup-queue/assign")
                {
                    Content = JsonContent.Create(model)
                },
                cancellationToken);

            TempData[response.IsSuccessStatusCode ? "SuccessMessage" : "ErrorMessage"] =
                response.IsSuccessStatusCode ? "Rider assignment saved." : "Rider assignment could not be saved.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(Guid id, CancelPickupRequestViewModel model, CancellationToken cancellationToken)
        {
            using var response = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, $"api/project-manager/pickup-queue/{id}/cancel")
                {
                    Content = JsonContent.Create(model)
                },
                cancellationToken);

            TempData[response.IsSuccessStatusCode ? "SuccessMessage" : "ErrorMessage"] =
                response.IsSuccessStatusCode ? "Pickup request cancelled." : "Pickup request could not be cancelled.";

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
