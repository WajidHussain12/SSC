using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Application.Features.Bmu.SampleRegistration.Commands;
using SSC.Application.Features.Bmu.SampleRegistration.DTOs;
using SSC.Application.Features.Bmu.SampleRegistration.Queries;
using SSC.Application.ResultPattern;
using SSC.Domain.Constants;

namespace SSC.API.Controllers
{
    [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.BmuAdmin},{SystemRoles.BmuStaff}")]
    [ApiController]
    [Route("api/bmu/sample-registrations")]
    public sealed class BmuSampleRegistrationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BmuSampleRegistrationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateSampleRegistrationRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(
                new CreateSampleRegistrationCommand(userId, request),
                cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("validate-scan")]
        public async Task<IActionResult> ValidateScan(
            [FromBody] BarcodeScanValidationRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(
                new ValidateBarcodeScanCommand(userId, request),
                cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("today")]
        public async Task<IActionResult> Today(CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(new GetTodaySampleRegistrationsQuery(userId), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("test-types")]
        public async Task<IActionResult> TestTypes(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetBmuTestTypesQuery(), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(
                new GetSampleRegistrationDetailsQuery(userId, id),
                cancellationToken);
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
