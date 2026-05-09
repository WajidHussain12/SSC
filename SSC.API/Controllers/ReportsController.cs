using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Application.Features.Reports.Shared;
using SSC.Application.ResultPattern;
using SSC.Domain.Constants;

namespace SSC.API.Controllers
{
    [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.ProjectManager},{SystemRoles.BmuAdmin},{SystemRoles.BmuStaff},{SystemRoles.Rider},{SystemRoles.LabStaff}")]
    [ApiController]
    [Route("api/reports")]
    public sealed class ReportsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ReportsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("samples")]
        public Task<IActionResult> Samples([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken) =>
            Send("samples", filter, cancellationToken);

        [HttpGet("samples/export")]
        public Task<IActionResult> ExportSamples([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken) =>
            Export("samples", filter, cancellationToken);

        [HttpGet("assignments")]
        public Task<IActionResult> Assignments([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken) =>
            Send("assignments", filter, cancellationToken);

        [HttpGet("assignments/export")]
        public Task<IActionResult> ExportAssignments([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken) =>
            Export("assignments", filter, cancellationToken);

        [HttpGet("lab-receipts")]
        public Task<IActionResult> LabReceipts([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken) =>
            Send("lab-receipts", filter, cancellationToken);

        [HttpGet("lab-receipts/export")]
        public Task<IActionResult> ExportLabReceipts([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken) =>
            Export("lab-receipts", filter, cancellationToken);

        [HttpGet("lab-reports")]
        public Task<IActionResult> LabReports([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken) =>
            Send("lab-reports", filter, cancellationToken);

        [HttpGet("lab-reports/export")]
        public Task<IActionResult> ExportLabReports([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken) =>
            Export("lab-reports", filter, cancellationToken);

        [HttpGet("notifications")]
        public Task<IActionResult> Notifications([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken) =>
            Send("notifications", filter, cancellationToken);

        [HttpGet("notifications/export")]
        public Task<IActionResult> ExportNotifications([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken) =>
            Export("notifications", filter, cancellationToken);

        [HttpGet("rider-performance")]
        public Task<IActionResult> RiderPerformance([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken) =>
            Send("rider-performance", filter, cancellationToken);

        [HttpGet("rider-performance/export")]
        public Task<IActionResult> ExportRiderPerformance([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken) =>
            Export("rider-performance", filter, cancellationToken);

        [HttpGet("registrations")]
        public Task<IActionResult> Registrations([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken) =>
            Send("registrations", filter, cancellationToken);

        [HttpGet("registrations/export")]
        public Task<IActionResult> ExportRegistrations([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken) =>
            Export("registrations", filter, cancellationToken);

        [HttpGet("damages")]
        public Task<IActionResult> Damages([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken) =>
            Send("damages", filter, cancellationToken);

        [HttpGet("damages/export")]
        public Task<IActionResult> ExportDamages([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken) =>
            Export("damages", filter, cancellationToken);

        [HttpGet("geofencing")]
        public Task<IActionResult> Geofencing([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken) =>
            Send("geofencing", filter, cancellationToken);

        [HttpGet("geofencing/export")]
        public Task<IActionResult> ExportGeofencing([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken) =>
            Export("geofencing", filter, cancellationToken);

        private async Task<IActionResult> Send(
            string reportType,
            ReportFilterDto filter,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                var unauthorized = Result<object>.Fail("Unauthorized.", statusCode: StatusCodes.Status401Unauthorized);
                return StatusCode(unauthorized.StatusCode, unauthorized);
            }

            var result = await _mediator.Send(new GetReportQuery(userId, reportType, filter), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        private async Task<IActionResult> Export(
            string reportType,
            ReportFilterDto filter,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                var unauthorized = Result<object>.Fail("Unauthorized.", statusCode: StatusCodes.Status401Unauthorized);
                return StatusCode(unauthorized.StatusCode, unauthorized);
            }

            var result = await _mediator.Send(new ExportReportQuery(userId, reportType, filter), cancellationToken);
            if (!result.Success || result.Data is null)
            {
                return StatusCode(result.StatusCode, result);
            }

            return File(result.Data.Content, result.Data.ContentType, result.Data.FileName);
        }

        private bool TryGetUserId(out Guid userId)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(userIdValue, out userId);
        }
    }
}
