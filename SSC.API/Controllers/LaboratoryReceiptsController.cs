using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Application.Features.Laboratory.Receipt.Commands;
using SSC.Application.Features.Laboratory.Receipt.DTOs;
using SSC.Application.Features.Laboratory.Receipt.Queries;
using SSC.Application.ResultPattern;
using SSC.Domain.Constants;

namespace SSC.API.Controllers
{
    [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.ProjectManager},{SystemRoles.LabStaff}")]
    [ApiController]
    [Route("api/laboratory/receipts")]
    public sealed class LaboratoryReceiptsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LaboratoryReceiptsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("pending")]
        public async Task<IActionResult> Pending(CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new GetLabPendingReceiptsQuery(userId), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new GetLabReceiptDetailsQuery(userId, id), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.LabStaff}")]
        [HttpPost("{id:guid}/scan")]
        public async Task<IActionResult> Scan(
            Guid id,
            [FromBody] ScanLabSampleReceiptRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new ScanLabSampleReceiptCommand(userId, id, request), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.LabStaff}")]
        [HttpPost("{id:guid}/pod-scan")]
        public Task<IActionResult> PodScan(
            Guid id,
            [FromBody] ScanLabSampleReceiptRequest request,
            CancellationToken cancellationToken) =>
            Scan(id, request, cancellationToken);

        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.LabStaff}")]
        [HttpPost("{id:guid}/items/{itemId:guid}/condition")]
        public async Task<IActionResult> Condition(
            Guid id,
            Guid itemId,
            [FromBody] MarkLabReceiptItemConditionRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(
                new MarkLabReceiptItemConditionCommand(userId, id, request with { SampleBarcodeId = itemId }),
                cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.LabStaff}")]
        [HttpPost("{id:guid}/manual-confirm")]
        public async Task<IActionResult> ManualConfirm(
            Guid id,
            [FromBody] ManualLabReceiptConfirmationRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new ManualLabReceiptConfirmationCommand(userId, id, request), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.LabStaff}")]
        [HttpPost("{id:guid}/complete")]
        public async Task<IActionResult> Complete(
            Guid id,
            [FromBody] CompleteLabReceiptRequest? request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new CompleteLabReceiptConfirmationCommand(userId, id, request), cancellationToken);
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
