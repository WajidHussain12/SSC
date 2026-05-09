using SSC.Application.Features.Admin.Users.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Interfaces.BmuAdmin
{
    public interface IBmuAdminUserService
    {
        Task<Result<IReadOnlyList<UserListDto>>> GetOwnBmuUsersAsync(Guid bmuAdminUserId, CancellationToken cancellationToken = default);
        Task<Result<UserListDto>> CreateOwnBmuStaffAsync(Guid bmuAdminUserId, RegisterUserRequest request, CancellationToken cancellationToken = default);
        Task<Result<UserListDto>> UpdateOwnBmuStaffAsync(Guid bmuAdminUserId, UpdateUserRequest request, CancellationToken cancellationToken = default);
        Task<Result> SetOwnBmuStaffActiveAsync(Guid bmuAdminUserId, SetUserActiveRequest request, CancellationToken cancellationToken = default);
    }
}
