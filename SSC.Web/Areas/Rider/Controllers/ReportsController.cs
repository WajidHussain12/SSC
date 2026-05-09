using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Controllers;
using SSC.Web.Services;

namespace SSC.Web.Areas.Rider.Controllers
{
    [Area("Rider")]
    [Authorize(Roles = "Rider,Admin")]
    public sealed class ReportsController : ReportingPageControllerBase
    {
        public ReportsController(ISscApiClient apiClient) : base(apiClient) { }

        public Task<IActionResult> Assignments(string? search, string? status, DateTimeOffset? dateFrom, DateTimeOffset? dateTo, CancellationToken cancellationToken) =>
            ReportPageAsync("Own Assignment Report", "api/reports/assignments", search, status, dateFrom, dateTo, cancellationToken);
    }
}
