using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Models;
using SSC.Web.Models.ProjectManager;
using SSC.Web.Models.Rider;
using SSC.Web.Services;

namespace SSC.Web.Areas.Rider.Controllers
{
    [Area("Rider")]
    [Authorize(Roles = "Rider,Admin")]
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
            try
            {
                var result = await _apiClient.GetAsync<ApiResult<IReadOnlyList<BmuRiderAssignmentViewModel>>>(
                    "api/rider/assignments",
                    cancellationToken);
                return View(result?.Data ?? Array.Empty<BmuRiderAssignmentViewModel>());
            }
            catch (HttpRequestException)
            {
                return RedirectToAction("AccessDenied", "Auth", new { area = string.Empty });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _apiClient.GetAsync<ApiResult<BmuRiderAssignmentViewModel>>(
                    $"api/rider/assignments/{id}",
                    cancellationToken);
                return result?.Data is null ? RedirectToAction(nameof(Index)) : View(result.Data);
            }
            catch (HttpRequestException)
            {
                return RedirectToAction("AccessDenied", "Auth", new { area = string.Empty });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StartPickup(Guid id, CancellationToken cancellationToken)
        {
            await PostActionAsync(id, "start-pickup", cancellationToken);
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PickupComplete(Guid id, RiderWorkflowActionViewModel model, CancellationToken cancellationToken)
        {
            await PostActionAsync(id, "pickup-complete", model, cancellationToken);
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DepartToLab(Guid id, CancellationToken cancellationToken)
        {
            await PostActionAsync(id, "depart-to-lab", cancellationToken);
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ArrivedAtLab(Guid id, CancellationToken cancellationToken)
        {
            await PostActionAsync(id, "arrived-at-lab", cancellationToken);
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ScanBarcode(Guid id, RiderBarcodeScanViewModel model, CancellationToken cancellationToken)
        {
            using var _ = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, $"api/rider/assignments/{id}/scan-barcode")
                {
                    Content = JsonContent.Create(model)
                },
                cancellationToken);
            return RedirectToAction(nameof(Details), new { id });
        }

        private Task<HttpResponseMessage> PostActionAsync(Guid id, string action, CancellationToken cancellationToken)
        {
            return _apiClient.SendAsync(new HttpRequestMessage(HttpMethod.Post, $"api/rider/assignments/{id}/{action}"), cancellationToken);
        }

        private Task<HttpResponseMessage> PostActionAsync(Guid id, string action, object body, CancellationToken cancellationToken)
        {
            return _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, $"api/rider/assignments/{id}/{action}")
                {
                    Content = JsonContent.Create(body)
                },
                cancellationToken);
        }
    }
}
