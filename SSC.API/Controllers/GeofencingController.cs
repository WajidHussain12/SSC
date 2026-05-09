using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Application.Features.Geofencing.Commands;
using SSC.Application.Features.Geofencing.DTOs;
using SSC.Application.Features.Geofencing.Queries;
using SSC.Application.ResultPattern;
using SSC.Domain.Constants;

namespace SSC.API.Controllers
{
    [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.ProjectManager},{SystemRoles.BmuAdmin},{SystemRoles.BmuStaff},{SystemRoles.LabStaff},{SystemRoles.Rider}")]
    [ApiController]
    [Route("api/geofencing")]
    public sealed class GeofencingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GeofencingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("locations")]
        public async Task<IActionResult> Locations([FromQuery] GeoFenceFilterDto filter, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId)) return UnauthorizedResult();
            var result = await _mediator.Send(new GetGeoFenceLocationsQuery(userId, filter), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("locations/{id:guid}")]
        public async Task<IActionResult> Location(Guid id, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId)) return UnauthorizedResult();
            var result = await _mediator.Send(new GetGeoFenceLocationQuery(userId, id), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = SystemRoles.Admin)]
        [HttpPost("locations")]
        public async Task<IActionResult> Create([FromBody] SaveGeoFenceLocationRequest request, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId)) return UnauthorizedResult();
            var result = await _mediator.Send(new CreateGeoFenceLocationCommand(userId, request), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = SystemRoles.Admin)]
        [HttpPut("locations/{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] SaveGeoFenceLocationRequest request, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId)) return UnauthorizedResult();
            var result = await _mediator.Send(new UpdateGeoFenceLocationCommand(userId, id, request), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = SystemRoles.Admin)]
        [HttpPost("locations/{id:guid}/activate")]
        public Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken) =>
            SetActive(id, true, cancellationToken);

        [Authorize(Roles = SystemRoles.Admin)]
        [HttpPost("locations/{id:guid}/deactivate")]
        public Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken) =>
            SetActive(id, false, cancellationToken);

        private async Task<IActionResult> SetActive(Guid id, bool isActive, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId)) return UnauthorizedResult();
            var result = await _mediator.Send(new SetGeoFenceLocationActiveCommand(userId, id, isActive), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        private bool TryGetUserId(out Guid userId)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(userIdValue, out userId);
        }

        private IActionResult UnauthorizedResult()
        {
            var result = Result<object>.Fail("Unauthorized.", statusCode: StatusCodes.Status401Unauthorized);
            return StatusCode(result.StatusCode, result);
        }
    }
}
