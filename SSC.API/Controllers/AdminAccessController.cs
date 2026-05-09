using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Application.Features.Admin.Access.Queries;
using SSC.Domain.Constants;

namespace SSC.API.Controllers
{
    [Authorize(Roles = SystemRoles.Admin)]
    [ApiController]
    [Route("api/admin/access")]
    public sealed class AdminAccessController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdminAccessController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("roles")]
        public async Task<IActionResult> Roles(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAdminRolesQuery(), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("permissions")]
        public async Task<IActionResult> Permissions(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAdminPermissionsQuery(), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
    }
}
