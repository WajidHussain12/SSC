using MediatR;
using SSC.Application.Features.Admin.Access.DTOs;
using SSC.Application.Features.Admin.Access.Queries;
using SSC.Application.Interfaces.Admin;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Admin.Access.Handlers
{
    public sealed class GetAdminRolesQueryHandler
        : IRequestHandler<GetAdminRolesQuery, Result<IReadOnlyList<RoleAccessDto>>>
    {
        private readonly IAdminAccessService _service;

        public GetAdminRolesQueryHandler(IAdminAccessService service)
        {
            _service = service;
        }

        public Task<Result<IReadOnlyList<RoleAccessDto>>> Handle(
            GetAdminRolesQuery request,
            CancellationToken cancellationToken)
        {
            return _service.GetRolesAsync(cancellationToken);
        }
    }

    public sealed class GetAdminPermissionsQueryHandler
        : IRequestHandler<GetAdminPermissionsQuery, Result<IReadOnlyList<PermissionAccessDto>>>
    {
        private readonly IAdminAccessService _service;

        public GetAdminPermissionsQueryHandler(IAdminAccessService service)
        {
            _service = service;
        }

        public Task<Result<IReadOnlyList<PermissionAccessDto>>> Handle(
            GetAdminPermissionsQuery request,
            CancellationToken cancellationToken)
        {
            return _service.GetPermissionsAsync(cancellationToken);
        }
    }
}
