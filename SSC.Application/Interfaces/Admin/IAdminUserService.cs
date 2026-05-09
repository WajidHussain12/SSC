using SSC.Application.Features.Admin.Users.DTOs;
using SSC.Application.ResultPattern;
using SSC.Domain.Enums;

namespace SSC.Application.Interfaces.Admin
{
    public interface IAdminUserService
    {
        Task<Result<IReadOnlyList<UserListDto>>> GetUsersAsync(UserType? userType = null, CancellationToken cancellationToken = default);
        Task<Result<UserListDto>> RegisterUserAsync(UserType userType, RegisterUserRequest request, CancellationToken cancellationToken = default);
        Task<Result<UserListDto>> UpdateUserAsync(UpdateUserRequest request, CancellationToken cancellationToken = default);
        Task<Result> SetUserActiveAsync(SetUserActiveRequest request, CancellationToken cancellationToken = default);
        Task<Result> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default);
    }
}
