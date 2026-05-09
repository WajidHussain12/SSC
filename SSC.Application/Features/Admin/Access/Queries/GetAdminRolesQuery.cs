using MediatR;
using SSC.Application.Features.Admin.Access.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Admin.Access.Queries
{
    public sealed record GetAdminRolesQuery()
        : IRequest<Result<IReadOnlyList<RoleAccessDto>>>;
}
