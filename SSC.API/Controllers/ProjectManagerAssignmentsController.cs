using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Application.Features.ProjectManager.Assignments.Commands;
using SSC.Application.Features.ProjectManager.Assignments.DTOs;
using SSC.Application.Features.ProjectManager.Assignments.Queries;
using SSC.Application.Features.ProjectManager.AutoAssignmentRules.Commands;
using SSC.Application.Features.ProjectManager.AutoAssignmentRules.DTOs;
using SSC.Application.Features.ProjectManager.AutoAssignmentRules.Queries;
using SSC.Application.Features.ProjectManager.TargetTimes.Commands;
using SSC.Application.Features.ProjectManager.TargetTimes.DTOs;
using SSC.Application.Features.ProjectManager.TargetTimes.Queries;
using SSC.Application.ResultPattern;
using SSC.Domain.Constants;

namespace SSC.API.Controllers
{
    [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.ProjectManager}")]
    [ApiController]
    [Route("api/project-manager")]
    public sealed class ProjectManagerAssignmentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProjectManagerAssignmentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("assignments")]
        public async Task<IActionResult> Assignments(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetProjectManagerAssignmentsQuery(), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("assignments")]
        public async Task<IActionResult> CreateAssignment(
            [FromBody] CreateBmuRiderAssignmentRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(
                new CreateBmuRiderAssignmentCommand(userId, request),
                cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("assignments/{id:guid}")]
        public async Task<IActionResult> AssignmentDetails(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetProjectManagerAssignmentDetailsQuery(id), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("bmus/pending-samples")]
        public async Task<IActionResult> PendingBmus(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetBmusWithPendingSamplesQuery(), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("riders/active")]
        public async Task<IActionResult> ActiveRiders(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetActiveRidersQuery(), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("target-times")]
        public async Task<IActionResult> TargetTimes(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetTargetDeliveryTimesQuery(), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("target-times")]
        public async Task<IActionResult> SaveTargetTime(
            [FromBody] SaveTargetDeliveryTimeRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new SaveTargetDeliveryTimeCommand(request), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("auto-assignment-rules")]
        public async Task<IActionResult> AutoAssignmentRules(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAutoAssignmentRulesQuery(), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("auto-assignment-rules")]
        public async Task<IActionResult> SaveAutoAssignmentRule(
            [FromBody] SaveAutoAssignmentRuleRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new SaveAutoAssignmentRuleCommand(request), cancellationToken);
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
