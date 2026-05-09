using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Controllers;
using SSC.Web.Services;

namespace SSC.Web.Areas.LabStaff.Controllers
{
    [Area("LabStaff")]
    [Authorize(Roles = "Lab Staff,Admin")]
    public sealed class NotificationsController : ReportingPageControllerBase
    {
        public NotificationsController(ISscApiClient apiClient) : base(apiClient) { }

        [HttpGet]
        public Task<IActionResult> Index(
            string? search,
            string? status,
            DateTimeOffset? dateFrom,
            DateTimeOffset? dateTo,
            CancellationToken cancellationToken)
        {
            return ReportPageAsync(
                "Notification Status",
                "api/reports/notifications",
                search,
                status,
                dateFrom,
                dateTo,
                cancellationToken);
        }
    }
}
