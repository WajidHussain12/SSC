using MediatR;
using SSC.Application.Features.Admin.Users.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.BmuAdmin.Users.Commands
{
    public sealed record UpdateOwnBmuStaffCommand(Guid BmuAdminUserId, UpdateUserRequest Request)
        : IRequest<Result<UserListDto>>;
}
