using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Controllers;
using SSC.Web.Services;

namespace SSC.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public sealed class ReportsController : ReportingPageControllerBase
    {
        public ReportsController(ISscApiClient apiClient) : base(apiClient) { }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(Samples));
        }

        public Task<IActionResult> Samples(string? search, string? status, DateTimeOffset? dateFrom, DateTimeOffset? dateTo, CancellationToken cancellationToken) =>
            ReportPageAsync("Sample Report", "api/reports/samples", search, status, dateFrom, dateTo, cancellationToken);

        public Task<IActionResult> Assignments(string? search, string? status, DateTimeOffset? dateFrom, DateTimeOffset? dateTo, CancellationToken cancellationToken) =>
            ReportPageAsync("Assignment Report", "api/reports/assignments", search, status, dateFrom, dateTo, cancellationToken);

        public Task<IActionResult> LabReceipts(string? search, string? status, DateTimeOffset? dateFrom, DateTimeOffset? dateTo, CancellationToken cancellationToken) =>
            ReportPageAsync("Lab Receipt Report", "api/reports/lab-receipts", search, status, dateFrom, dateTo, cancellationToken);

        public Task<IActionResult> LabReports(string? search, string? status, DateTimeOffset? dateFrom, DateTimeOffset? dateTo, CancellationToken cancellationToken) =>
            ReportPageAsync("Lab Report Uploads", "api/reports/lab-reports", search, status, dateFrom, dateTo, cancellationToken);

        public Task<IActionResult> Notifications(string? search, string? status, DateTimeOffset? dateFrom, DateTimeOffset? dateTo, CancellationToken cancellationToken) =>
            ReportPageAsync("Notification Report", "api/reports/notifications", search, status, dateFrom, dateTo, cancellationToken);

        public Task<IActionResult> RiderPerformance(string? search, string? status, DateTimeOffset? dateFrom, DateTimeOffset? dateTo, CancellationToken cancellationToken) =>
            ReportPageAsync("Rider Performance", "api/reports/rider-performance", search, status, dateFrom, dateTo, cancellationToken);
    }
}
