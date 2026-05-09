using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Application.Features.Dashboards.Shared;
using SSC.Application.ResultPattern;
using SSC.Domain.Constants;

namespace SSC.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/dashboards")]
    public sealed class DashboardsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DashboardsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = SystemRoles.Admin)]
        [HttpGet("admin")]
        public async Task<IActionResult> Admin(CancellationToken cancellationToken) =>
            await SendDashboard(new GetAdminDashboardQuery(GetUserId()), cancellationToken);

        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.ProjectManager}")]
        [HttpGet("project-manager")]
        public async Task<IActionResult> ProjectManager(CancellationToken cancellationToken) =>
            await SendDashboard(new GetProjectManagerDashboardQuery(GetUserId()), cancellationToken);

        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.BmuAdmin}")]
        [HttpGet("bmu-admin")]
        public async Task<IActionResult> BmuAdmin(CancellationToken cancellationToken) =>
            await SendDashboard(new GetBmuAdminDashboardQuery(GetUserId()), cancellationToken);

        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.BmuAdmin},{SystemRoles.BmuStaff}")]
        [HttpGet("bmu-staff")]
        public async Task<IActionResult> BmuStaff(CancellationToken cancellationToken) =>
            await SendDashboard(new GetBmuStaffDashboardQuery(GetUserId()), cancellationToken);

        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Rider}")]
        [HttpGet("rider")]
        public async Task<IActionResult> Rider(CancellationToken cancellationToken) =>
            await SendDashboard(new GetRiderDashboardQuery(GetUserId()), cancellationToken);

        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.LabStaff}")]
        [HttpGet("lab-staff")]
        public async Task<IActionResult> LabStaff(CancellationToken cancellationToken) =>
            await SendDashboard(new GetLabStaffDashboardQuery(GetUserId()), cancellationToken);

        private async Task<IActionResult> SendDashboard<TRequest>(
            TRequest request,
            CancellationToken cancellationToken)
            where TRequest : IRequest<Result<DashboardDto>>
        {
            if (!TryGetUserId(out _))
            {
                return UnauthorizedResult();
            }

            var result = await _mediator.Send(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        private Guid GetUserId()
        {
            return TryGetUserId(out var userId) ? userId : Guid.Empty;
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
