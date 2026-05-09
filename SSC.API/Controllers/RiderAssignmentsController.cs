using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Application.Features.Rider.Assignments.Commands;
using SSC.Application.Features.Rider.Assignments.Queries;
using SSC.Application.Features.Rider.Pickup.DTOs;
using SSC.Application.ResultPattern;
using SSC.Domain.Constants;

namespace SSC.API.Controllers
{
    [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Rider}")]
    [ApiController]
    [Route("api/rider/assignments")]
    public sealed class RiderAssignmentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RiderAssignmentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Assignments(CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new GetMyRiderAssignmentsQuery(userId), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("active")]
        public Task<IActionResult> Active(CancellationToken cancellationToken) => Assignments(cancellationToken);

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new GetMyRiderAssignmentDetailsQuery(userId, id), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("{id:guid}/start-pickup")]
        public Task<IActionResult> StartPickup(Guid id, CancellationToken cancellationToken) =>
            Send(id, userId => new StartPickupCommand(userId, id), cancellationToken);

        [HttpPost("{id:guid}/scan-barcode")]
        public async Task<IActionResult> ScanBarcode(
            Guid id,
            [FromBody] RiderBarcodeScanRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new ScanPickupBarcodeCommand(userId, id, request), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("{id:guid}/pickup-scan")]
        public Task<IActionResult> PickupScan(
            Guid id,
            [FromBody] RiderBarcodeScanRequest request,
            CancellationToken cancellationToken) =>
            ScanBarcode(id, request, cancellationToken);

        [HttpPost("{id:guid}/pickup-complete")]
        public Task<IActionResult> PickupComplete(Guid id, CancellationToken cancellationToken) =>
            Send(id, userId => new CompletePickupCommand(userId, id), cancellationToken);

        [HttpPost("{id:guid}/complete-pickup")]
        public Task<IActionResult> CompletePickup(Guid id, CancellationToken cancellationToken) =>
            PickupComplete(id, cancellationToken);

        [HttpPost("{id:guid}/depart-to-lab")]
        public Task<IActionResult> DepartToLab(Guid id, CancellationToken cancellationToken) =>
            Send(id, userId => new DepartToLabCommand(userId, id), cancellationToken);

        [HttpPost("{id:guid}/arrived-at-lab")]
        public Task<IActionResult> ArrivedAtLab(Guid id, CancellationToken cancellationToken) =>
            Send(id, userId => new ArrivedAtLabCommand(userId, id), cancellationToken);

        [HttpPost("{id:guid}/mark-delivered")]
        public async Task<IActionResult> MarkDelivered(
            Guid id,
            [FromBody] RiderWorkflowActionRequest? request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(
                new MarkDeliveredCommand(userId, id, request ?? new RiderWorkflowActionRequest()),
                cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        private async Task<IActionResult> Send(
            Guid id,
            Func<Guid, IRequest<Result<SSC.Application.Features.ProjectManager.Assignments.DTOs.BmuRiderAssignmentDto>>> commandFactory,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(commandFactory(userId), cancellationToken);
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
