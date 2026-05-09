using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Web.Controllers;
using SSC.Web.Services;

namespace SSC.Web.Areas.BmuStaff.Controllers
{
    [Area("BmuStaff")]
    [Authorize(Roles = "BMU Staff,BMU Admin,Admin")]
    public sealed class TrackingController : TrackingPageControllerBase
    {
        public TrackingController(ISscApiClient apiClient) : base(apiClient) { }

        public Task<IActionResult> Index(string? ticketNumber, string? barcodeValue, string? cnNumber, CancellationToken cancellationToken) =>
            TrackingPageAsync("BMU Sample Tracking", ticketNumber, barcodeValue, cnNumber, cancellationToken);
    }
}
