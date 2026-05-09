using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Controllers;
using SSC.Web.Services;

namespace SSC.Web.Areas.BmuAdmin.Controllers
{
    [Area("BmuAdmin")]
    [Authorize(Roles = "BMU Admin,Admin")]
    public sealed class ReportsController : ReportingPageControllerBase
    {
        public ReportsController(ISscApiClient apiClient) : base(apiClient) { }

        public Task<IActionResult> Samples(string? search, string? status, DateTimeOffset? dateFrom, DateTimeOffset? dateTo, CancellationToken cancellationToken) =>
            ReportPageAsync("Own BMU Sample Report", "api/reports/samples", search, status, dateFrom, dateTo, cancellationToken);

        public Task<IActionResult> Users(string? search, string? status, DateTimeOffset? dateFrom, DateTimeOffset? dateTo, CancellationToken cancellationToken) =>
            ReportPageAsync("Own BMU User Activity", "api/reports/samples", search, status, dateFrom, dateTo, cancellationToken);
    }
}
