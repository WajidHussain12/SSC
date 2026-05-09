using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Models;
using SSC.Web.Models.PickupRequests;
using SSC.Web.Services;

namespace SSC.Web.Areas.BmuStaff.Controllers
{
    [Area("BmuStaff")]
    [Authorize(Roles = "BMU Staff,BMU Admin,Admin")]
    public sealed class PickupRequestsController : Controller
    {
        private readonly ISscApiClient _apiClient;

        public PickupRequestsController(ISscApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            return View("~/Views/Shared/PickupRequests/Index.cshtml", await BuildPageAsync(null, null, cancellationToken));
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View("~/Views/Shared/PickupRequests/Create.cshtml", new CreatePickupRequestViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePickupRequestViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Shared/PickupRequests/Create.cshtml", model);
            }

            using var response = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, "api/bmu/pickup-requests")
                {
                    Content = JsonContent.Create(model)
                },
                cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<ApiResult<PickupRequestViewModel>>(cancellationToken);
            if (result?.Success == true && result.Data is not null)
            {
                return RedirectToAction(nameof(Details), new { id = result.Data.Id });
            }

            ModelState.AddModelError(string.Empty, result?.Message ?? "Pickup request could not be created.");
            return View("~/Views/Shared/PickupRequests/Create.cshtml", model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
        {
            var result = await _apiClient.GetAsync<ApiResult<PickupRequestDetailViewModel>>(
                $"api/bmu/pickup-requests/{id}",
                cancellationToken);

            return result?.Data is null
                ? RedirectToAction(nameof(Index))
                : View("~/Views/Shared/PickupRequests/Details.cshtml", result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(Guid id, CancelPickupRequestViewModel model, CancellationToken cancellationToken)
        {
            using var response = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, $"api/bmu/pickup-requests/{id}/cancel")
                {
                    Content = JsonContent.Create(model)
                },
                cancellationToken);

            TempData[response.IsSuccessStatusCode ? "SuccessMessage" : "ErrorMessage"] =
                response.IsSuccessStatusCode ? "Pickup request cancelled." : "Pickup request could not be cancelled.";

            return RedirectToAction(nameof(Details), new { id });
        }

        private async Task<PickupRequestPageViewModel> BuildPageAsync(string? success, string? error, CancellationToken cancellationToken)
        {
            var result = await _apiClient.GetAsync<ApiResult<IReadOnlyList<PickupRequestViewModel>>>(
                "api/bmu/pickup-requests",
                cancellationToken);

            return new PickupRequestPageViewModel
            {
                Title = "Pickup Requests",
                Description = "Create and monitor pickup requests for your BMU.",
                Requests = result?.Data ?? Array.Empty<PickupRequestViewModel>(),
                SuccessMessage = success ?? TempData["SuccessMessage"] as string,
                ErrorMessage = error ?? TempData["ErrorMessage"] as string
            };
        }
    }
}
