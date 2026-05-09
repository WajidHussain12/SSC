using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Application.Features.Bmu.PickupRequests.DTOs;
using SSC.Application.Features.ProjectManager.PickupQueue.Commands;
using SSC.Application.Features.ProjectManager.PickupQueue.DTOs;
using SSC.Application.Features.ProjectManager.PickupQueue.Queries;
using SSC.Application.ResultPattern;
using SSC.Domain.Constants;

namespace SSC.API.Controllers
{
    [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.ProjectManager}")]
    [ApiController]
    [Route("api/project-manager")]
    public sealed class ProjectManagerPickupQueueController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProjectManagerPickupQueueController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("pickup-queue")]
        public async Task<IActionResult> Queue([FromQuery] PickupRequestFilterDto filter, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new GetProjectManagerPickupQueueQuery(userId, filter), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("pickup-queue/{id:guid}")]
        public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new GetProjectManagerPickupRequestDetailQuery(userId, id), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("riders/available")]
        public async Task<IActionResult> AvailableRiders(
            [FromQuery] Guid? bmuId,
            [FromQuery] Guid? labId,
            [FromQuery] bool includeBusy,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new GetAvailableRidersForQueueQuery(userId, bmuId, labId, includeBusy), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("pickup-queue/assign")]
        public async Task<IActionResult> Assign([FromBody] AssignPickupRequestsDto request, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new AssignPickupRequestsCommand(userId, request), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPatch("assignments/{id:guid}/v02")]
        public async Task<IActionResult> Modify(Guid id, [FromBody] ModifyPickupAssignmentDto request, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new ModifyPickupAssignmentCommand(userId, id, request), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("pickup-queue/{id:guid}/cancel")]
        public async Task<IActionResult> CancelRequest(Guid id, [FromBody] CancelPickupRequestDto request, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new CancelProjectManagerPickupRequestCommand(userId, id, request), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("assignments/{id:guid}/cancel-v02")]
        public async Task<IActionResult> CancelAssignment(Guid id, [FromBody] CancelPickupRequestDto request, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new CancelProjectManagerAssignmentCommand(userId, id, request), cancellationToken);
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
