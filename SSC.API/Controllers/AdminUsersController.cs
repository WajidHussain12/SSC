using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSC.Application.Features.Admin.Users.Commands;
using SSC.Application.Features.Admin.Users.DTOs;
using SSC.Application.Features.Admin.Users.Queries;
using SSC.Domain.Constants;
using SSC.Domain.Enums;

namespace SSC.API.Controllers
{
    [Authorize(Roles = SystemRoles.Admin)]
    [ApiController]
    [Route("api/admin/users")]
    public sealed class AdminUsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdminUsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Users([FromQuery] UserType? userType, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAdminUsersQuery(userType), cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("bmu-admins")]
        public Task<IActionResult> BmuAdmins(CancellationToken cancellationToken) =>
            Users(UserType.BmuAdmin, cancellationToken);

        [HttpGet("bmu-staff")]
        public Task<IActionResult> BmuStaff(CancellationToken cancellationToken) =>
            Users(UserType.BmuStaff, cancellationToken);

        [HttpGet("riders")]
        public Task<IActionResult> Riders(CancellationToken cancellationToken) =>
            Users(UserType.Rider, cancellationToken);

        [HttpGet("lab-staff")]
        public Task<IActionResult> LabStaff(CancellationToken cancellationToken) =>
            Users(UserType.LabStaff, cancellationToken);

        [HttpGet("project-managers")]
        public Task<IActionResult> ProjectManagers(CancellationToken cancellationToken) =>
            Users(UserType.ProjectManager, cancellationToken);

        [HttpPost("bmu-admins")]
        public Task<IActionResult> CreateBmuAdmin(
            [FromBody] RegisterUserRequest request,
            CancellationToken cancellationToken) =>
            Register(UserType.BmuAdmin, request, cancellationToken);

        [HttpPost("bmu-staff")]
        public Task<IActionResult> CreateBmuStaff(
            [FromBody] RegisterUserRequest request,
            CancellationToken cancellationToken) =>
            Register(UserType.BmuStaff, request, cancellationToken);

        [HttpPost("riders")]
        public Task<IActionResult> CreateRider(
            [FromBody] RegisterUserRequest request,
            CancellationToken cancellationToken) =>
            Register(UserType.Rider, request, cancellationToken);

        [HttpPost("lab-staff")]
        public Task<IActionResult> CreateLabStaff(
            [FromBody] RegisterUserRequest request,
            CancellationToken cancellationToken) =>
            Register(UserType.LabStaff, request, cancellationToken);

        [HttpPost("project-managers")]
        public Task<IActionResult> CreateProjectManager(
            [FromBody] RegisterUserRequest request,
            CancellationToken cancellationToken) =>
            Register(UserType.ProjectManager, request, cancellationToken);

        [HttpPut("{userId:guid}")]
        public async Task<IActionResult> Update(
            Guid userId,
            [FromBody] UpdateUserRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new UpdateAdminUserCommand(request with { UserId = userId }),
                cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPatch("{userId:guid}/active")]
        public async Task<IActionResult> SetActive(
            Guid userId,
            [FromBody] SetUserActiveRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new SetUserActiveCommand(request with { UserId = userId }),
                cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("{userId:guid}/reset-password")]
        public async Task<IActionResult> ResetPassword(
            Guid userId,
            [FromBody] ResetPasswordRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new ResetUserPasswordCommand(request with { UserId = userId }),
                cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        private async Task<IActionResult> Register(
            UserType userType,
            RegisterUserRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new RegisterAdminUserCommand(userType, request),
                cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
    }
}
