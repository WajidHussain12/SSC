using MediatR;
using SSC.Application.Features.Admin.Users.DTOs;
using SSC.Application.ResultPattern;
using SSC.Domain.Enums;

namespace SSC.Application.Features.Admin.Users.Queries
{
    public sealed record GetAdminUsersQuery(UserType? UserType = null)
        : IRequest<Result<IReadOnlyList<UserListDto>>>;
}
