using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Models;
using SSC.Web.Models.Laboratory;
using SSC.Web.Services;

namespace SSC.Web.Areas.LabStaff.Controllers
{
    [Area("LabStaff")]
    [Authorize(Roles = "Lab Staff,Admin")]
    public sealed class ReceiptsController : Controller
    {
        private readonly ISscApiClient _apiClient;

        public ReceiptsController(ISscApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var result = await _apiClient.GetAsync<ApiResult<IReadOnlyList<LabReceiptSummaryViewModel>>>(
                "api/laboratory/receipts/pending",
                cancellationToken);
            return View(result?.Data ?? Array.Empty<LabReceiptSummaryViewModel>());
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
        {
            var details = await GetDetailsAsync(id, cancellationToken);
            return details is null ? RedirectToAction(nameof(Index)) : View(details);
        }

        [HttpGet]
        public async Task<IActionResult> Scan(Guid id, CancellationToken cancellationToken)
        {
            var details = await GetDetailsAsync(id, cancellationToken);
            return details is null
                ? RedirectToAction(nameof(Index))
                : View(new LabReceiptScanPageViewModel { Details = details });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Scan(Guid id, ScanLabReceiptViewModel model, CancellationToken cancellationToken)
        {
            using var response = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, $"api/laboratory/receipts/{id}/scan")
                {
                    Content = JsonContent.Create(model)
                },
                cancellationToken);
            var result = await response.Content.ReadFromJsonAsync<ApiResult<LabReceiptDetailsViewModel>>(cancellationToken);

            return View(new LabReceiptScanPageViewModel
            {
                Details = result?.Data ?? await GetDetailsAsync(id, cancellationToken) ?? new LabReceiptDetailsViewModel(),
                ErrorMessage = result?.Success == true ? null : result?.Message,
                SuccessMessage = result?.Success == true ? "Sample received successfully." : null
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Condition(Guid id, MarkLabReceiptConditionViewModel model, CancellationToken cancellationToken)
        {
            using var response = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, $"api/laboratory/receipts/{id}/items/{model.SampleBarcodeId}/condition")
                {
                    Content = JsonContent.Create(model)
                },
                cancellationToken);
            var result = await response.Content.ReadFromJsonAsync<ApiResult<LabReceiptDetailsViewModel>>(cancellationToken);

            return View("Scan", new LabReceiptScanPageViewModel
            {
                Details = result?.Data ?? await GetDetailsAsync(id, cancellationToken) ?? new LabReceiptDetailsViewModel(),
                ErrorMessage = result?.Success == true ? null : result?.Message,
                SuccessMessage = result?.Success == true ? "Condition updated successfully." : null
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManualConfirm(Guid id, MarkLabReceiptConditionViewModel model, CancellationToken cancellationToken)
        {
            using var response = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, $"api/laboratory/receipts/{id}/manual-confirm")
                {
                    Content = JsonContent.Create(model)
                },
                cancellationToken);
            var result = await response.Content.ReadFromJsonAsync<ApiResult<LabReceiptDetailsViewModel>>(cancellationToken);

            return View("Scan", new LabReceiptScanPageViewModel
            {
                Details = result?.Data ?? await GetDetailsAsync(id, cancellationToken) ?? new LabReceiptDetailsViewModel(),
                ErrorMessage = result?.Success == true ? null : result?.Message,
                SuccessMessage = result?.Success == true ? "Manual confirmation saved." : null
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(Guid id, ScanLabReceiptViewModel model, CancellationToken cancellationToken)
        {
            using var response = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, $"api/laboratory/receipts/{id}/complete")
                {
                    Content = JsonContent.Create(model)
                },
                cancellationToken);
            var result = await response.Content.ReadFromJsonAsync<ApiResult<LabReceiptDetailsViewModel>>(cancellationToken);

            return View("Scan", new LabReceiptScanPageViewModel
            {
                Details = result?.Data ?? await GetDetailsAsync(id, cancellationToken) ?? new LabReceiptDetailsViewModel(),
                ErrorMessage = result?.Success == true ? null : result?.Message,
                SuccessMessage = result?.Success == true ? "Lab receipt completed successfully." : null
            });
        }

        private async Task<LabReceiptDetailsViewModel?> GetDetailsAsync(Guid id, CancellationToken cancellationToken)
        {
            var result = await _apiClient.GetAsync<ApiResult<LabReceiptDetailsViewModel>>(
                $"api/laboratory/receipts/{id}",
                cancellationToken);
            return result?.Data;
        }
    }
}
