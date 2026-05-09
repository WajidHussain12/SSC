using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Controllers;
using SSC.Web.Services;

namespace SSC.Web.Areas.ProjectManager.Controllers
{
    [Area("ProjectManager")]
    [Authorize(Roles = "Project Manager,Admin")]
    public sealed class ReportsController : ReportingPageControllerBase
    {
        public ReportsController(ISscApiClient apiClient) : base(apiClient) { }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(Assignments));
        }

        public Task<IActionResult> Assignments(string? search, string? status, DateTimeOffset? dateFrom, DateTimeOffset? dateTo, CancellationToken cancellationToken) =>
            ReportPageAsync("Assignment Monitoring", "api/reports/assignments", search, status, dateFrom, dateTo, cancellationToken);

        public Task<IActionResult> RiderPerformance(string? search, string? status, DateTimeOffset? dateFrom, DateTimeOffset? dateTo, CancellationToken cancellationToken) =>
            ReportPageAsync("Rider Performance", "api/reports/rider-performance", search, status, dateFrom, dateTo, cancellationToken);

        public Task<IActionResult> BmuStatus(string? search, string? status, DateTimeOffset? dateFrom, DateTimeOffset? dateTo, CancellationToken cancellationToken) =>
            ReportPageAsync("BMU Sample Status", "api/reports/samples", search, status, dateFrom, dateTo, cancellationToken);
    }
}
