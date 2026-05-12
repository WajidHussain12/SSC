using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Helpers;
using SSC.Web.Models;
using SSC.Web.Models.Laboratory;
using SSC.Web.Models.Reporting;
using SSC.Web.Services;

namespace SSC.Web.Areas.LabStaff.Controllers
{
    [Area("LabStaff")]
    [Authorize(Roles = "Lab Staff,Admin")]
    public sealed class ReportsController : Controller
    {
        private readonly ISscApiClient _apiClient;

        public ReportsController(ISscApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        public async Task<IActionResult> Receipts(
            string? search,
            string? status,
            DateTimeOffset? dateFrom,
            DateTimeOffset? dateTo,
            CancellationToken cancellationToken)
        {
            var query = QueryString.Create(new Dictionary<string, string?>
            {
                ["search"] = search,
                ["status"] = status,
                ["dateFrom"] = dateFrom?.ToString("O"),
                ["dateTo"] = dateTo?.ToString("O")
            });

            if (string.Equals(Request.Query["export"], "csv", StringComparison.OrdinalIgnoreCase))
            {
                return await ExportReportAsync("api/reports/lab-receipts", query, cancellationToken);
            }

            var result = await _apiClient.GetAsync<ApiResult<PagedReportViewModel>>(
                "api/reports/lab-receipts" + query,
                cancellationToken);

            return View("~/Views/Shared/GenericReport.cshtml", new ReportPageViewModel
            {
                Title = "Lab Receipt Report",
                Endpoint = "api/reports/lab-receipts",
                Search = search ?? string.Empty,
                Status = status ?? string.Empty,
                DateFrom = dateFrom,
                DateTo = dateTo,
                Results = result?.Data ?? new PagedReportViewModel()
            });
        }

        [HttpGet]
        public async Task<IActionResult> LabReports(
            string? search,
            string? status,
            DateTimeOffset? dateFrom,
            DateTimeOffset? dateTo,
            CancellationToken cancellationToken)
        {
            var query = QueryString.Create(new Dictionary<string, string?>
            {
                ["search"] = search,
                ["status"] = status,
                ["dateFrom"] = dateFrom?.ToString("O"),
                ["dateTo"] = dateTo?.ToString("O")
            });

            if (string.Equals(Request.Query["export"], "csv", StringComparison.OrdinalIgnoreCase))
            {
                return await ExportReportAsync("api/reports/lab-reports", query, cancellationToken);
            }

            var result = await _apiClient.GetAsync<ApiResult<PagedReportViewModel>>(
                "api/reports/lab-reports" + query,
                cancellationToken);

            return View("~/Views/Shared/GenericReport.cshtml", new ReportPageViewModel
            {
                Title = "Lab Report Upload Report",
                Endpoint = "api/reports/lab-reports",
                Search = search ?? string.Empty,
                Status = status ?? string.Empty,
                DateFrom = dateFrom,
                DateTo = dateTo,
                Results = result?.Data ?? new PagedReportViewModel()
            });
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var result = await _apiClient.GetAsync<ApiResult<IReadOnlyList<LabReportWorklistItemViewModel>>>(
                "api/laboratory/reports/worklist",
                cancellationToken);

            return View(result?.Data ?? Array.Empty<LabReportWorklistItemViewModel>());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkReady(
            MarkLabReportReadyViewModel model,
            CancellationToken cancellationToken)
        {
            using var response = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, "api/laboratory/reports/mark-ready")
                {
                    Content = JsonContent.Create(model)
                },
                cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<ApiResult<LabReportDetailsViewModel>>(cancellationToken);
            if (result?.Success == true && result.Data is not null)
            {
                TempData["SuccessMessage"] = "Report marked ready.";
                return RedirectToAction(nameof(Details), new { id = result.Data.LabReportId });
            }

            TempData["ErrorMessage"] = result?.Message ?? "Unable to mark report ready.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
        {
            var details = await GetDetailsAsync(id, cancellationToken);
            return details is null ? RedirectToAction(nameof(Index)) : View(details);
        }

        [HttpGet]
        public async Task<IActionResult> Upload(Guid id, CancellationToken cancellationToken)
        {
            var details = await GetDetailsAsync(id, cancellationToken);
            if (details is null)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(new LabReportUploadPageViewModel
            {
                Details = details,
                SuccessMessage = TempData["SuccessMessage"] as string,
                ErrorMessage = TempData["ErrorMessage"] as string
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(
            Guid id,
            IFormFile? reportFile,
            int uploadSource = 1,
            string? remarks = null,
            CancellationToken cancellationToken = default)
        {
            if (reportFile is null || reportFile.Length <= 0)
            {
                TempData["ErrorMessage"] = "Report file is required.";
                return RedirectToAction(nameof(Upload), new { id });
            }

            using var form = new MultipartFormDataContent();
            await using var stream = reportFile.OpenReadStream();
            using var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(
                string.IsNullOrWhiteSpace(reportFile.ContentType)
                    ? "application/octet-stream"
                    : reportFile.ContentType);

            form.Add(fileContent, "file", reportFile.FileName);
            form.Add(new StringContent(uploadSource.ToString()), "uploadSource");
            if (!string.IsNullOrWhiteSpace(remarks))
            {
                form.Add(new StringContent(remarks), "remarks");
            }

            using var response = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, $"api/laboratory/reports/{id}/upload")
                {
                    Content = form
                },
                cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<ApiResult<LabReportDetailsViewModel>>(cancellationToken);
            TempData[result?.Success == true ? "SuccessMessage" : "ErrorMessage"] =
                result?.Success == true
                    ? "Report file uploaded. Please review and finalize."
                    : result?.Message ?? "Unable to upload report file.";

            return RedirectToAction(nameof(Upload), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Finalize(
            Guid id,
            FinalizeLabReportViewModel model,
            CancellationToken cancellationToken)
        {
            using var response = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, $"api/laboratory/reports/{id}/finalize")
                {
                    Content = JsonContent.Create(model)
                },
                cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<ApiResult<object>>(cancellationToken);
            TempData[result?.Success == true ? "SuccessMessage" : "ErrorMessage"] =
                result?.Success == true
                    ? "Report finalized and patient notifications were logged."
                    : result?.Message ?? "Unable to finalize report.";

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
        {
            using var response = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Get, $"api/laboratory/reports/{id}/download"),
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "Finalized report file is not available.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
            var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
                           ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
                           ?? "lab-report";
            var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";

            return File(bytes, contentType, fileName);
        }

        private async Task<LabReportDetailsViewModel?> GetDetailsAsync(
            Guid id,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _apiClient.GetAsync<ApiResult<LabReportDetailsViewModel>>(
                    $"api/laboratory/reports/{id}",
                    cancellationToken);

                return result?.Data;
            }
            catch (HttpRequestException)
            {
                TempData["ErrorMessage"] = "Report details were not available.";
                return null;
            }
        }

        private async Task<IActionResult> ExportReportAsync(
            string endpoint,
            QueryString query,
            CancellationToken cancellationToken)
        {
            using var exportResponse = await _apiClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Get, endpoint + "/export" + query),
                cancellationToken);

            if (!exportResponse.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "Export is not available for the selected report or filters.";
                return Redirect(Request.CurrentAppUrl(query));
            }

            var bytes = await exportResponse.Content.ReadAsByteArrayAsync(cancellationToken);
            var fileName = exportResponse.Content.Headers.ContentDisposition?.FileNameStar
                           ?? exportResponse.Content.Headers.ContentDisposition?.FileName?.Trim('"')
                           ?? "report.csv";
            var contentType = exportResponse.Content.Headers.ContentType?.MediaType ?? "text/csv";
            return File(bytes, contentType, fileName);
        }
    }
}
