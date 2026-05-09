using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Controllers;
using SSC.Web.Services;

namespace SSC.Web.Areas.ProjectManager.Controllers
{
    [Area("ProjectManager")]
    [Authorize(Roles = "Project Manager,Admin")]
    public sealed class TrackingController : TrackingPageControllerBase
    {
        public TrackingController(ISscApiClient apiClient) : base(apiClient) { }

        public Task<IActionResult> Index(string? ticketNumber, string? barcodeValue, string? cnNumber, CancellationToken cancellationToken) =>
            TrackingPageAsync("Project Manager Tracking", ticketNumber, barcodeValue, cnNumber, cancellationToken);
    }
}
