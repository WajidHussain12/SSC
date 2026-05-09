using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Controllers;
using SSC.Web.Services;

namespace SSC.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public sealed class TrackingController : TrackingPageControllerBase
    {
        public TrackingController(ISscApiClient apiClient) : base(apiClient) { }

        public Task<IActionResult> Index(string? ticketNumber, string? barcodeValue, string? cnNumber, CancellationToken cancellationToken) =>
            TrackingPageAsync("Admin Sample Tracking", ticketNumber, barcodeValue, cnNumber, cancellationToken);
    }
}
