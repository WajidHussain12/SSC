using Microsoft.AspNetCore.Mvc;
using SSC.Web.Helpers;
using SSC.Web.Models;
using SSC.Web.Models.Reporting;
using SSC.Web.Services;

namespace SSC.Web.Controllers
{
    public abstract class ReportingPageControllerBase : Controller
    {
        private readonly ISscApiClient _apiClient;

        protected ReportingPageControllerBase(ISscApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        protected async Task<IActionResult> ReportPageAsync(
            string title,
            string endpoint,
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

            var result = await _apiClient.GetAsync<ApiResult<PagedReportViewModel>>(
                endpoint + query,
                cancellationToken);

            return View("~/Views/Shared/GenericReport.cshtml", new ReportPageViewModel
            {
                Title = title,
                Endpoint = endpoint,
                Search = search ?? string.Empty,
                Status = status ?? string.Empty,
                DateFrom = dateFrom,
                DateTo = dateTo,
                Results = result?.Data ?? new PagedReportViewModel()
            });
        }
    }
}
