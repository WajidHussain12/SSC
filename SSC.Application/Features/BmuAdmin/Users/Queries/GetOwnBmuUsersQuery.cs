using MediatR;
using SSC.Application.Features.Admin.Users.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.BmuAdmin.Users.Queries
{
    public sealed record GetOwnBmuUsersQuery(Guid BmuAdminUserId)
        : IRequest<Result<IReadOnlyList<UserListDto>>>;
}
