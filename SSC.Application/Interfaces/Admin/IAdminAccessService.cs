using SSC.Application.Features.Admin.Access.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Interfaces.Admin
{
    public interface IAdminAccessService
    {
        Task<Result<IReadOnlyList<RoleAccessDto>>> GetRolesAsync(CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<PermissionAccessDto>>> GetPermissionsAsync(CancellationToken cancellationToken = default);
    }
}
