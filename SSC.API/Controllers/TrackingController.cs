using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Application.Features.Tracking;
using SSC.Application.ResultPattern;
using SSC.Domain.Constants;

namespace SSC.API.Controllers
{
    [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.ProjectManager},{SystemRoles.BmuAdmin},{SystemRoles.BmuStaff},{SystemRoles.Rider},{SystemRoles.LabStaff}")]
    [ApiController]
    [Route("api/tracking")]
    public sealed class TrackingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TrackingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("sample")]
        public async Task<IActionResult> Sample(
            [FromQuery] string? ticketNumber,
            [FromQuery] string? barcodeValue,
            [FromQuery] string? cnNumber,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                var unauthorized = Result<object>.Fail("Unauthorized.", statusCode: StatusCodes.Status401Unauthorized);
                return StatusCode(unauthorized.StatusCode, unauthorized);
            }

            var result = await _mediator.Send(
                new GetSampleTrackingQuery(userId, new SampleTrackingRequestDto
                {
                    TicketNumber = ticketNumber,
                    BarcodeValue = barcodeValue,
                    CNNumber = cnNumber
                }),
                cancellationToken);

            return StatusCode(result.StatusCode, result);
        }

        private bool TryGetUserId(out Guid userId)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(userIdValue, out userId);
        }
    }
}
