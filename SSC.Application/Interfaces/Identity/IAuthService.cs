using SSC.Application.Features.Auth.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Interfaces.Identity
{
    public interface IAuthService
    {
        Task<Result<LoginResponseDto>> LoginAsync(
            LoginRequestDto request,
            CancellationToken cancellationToken = default);

        Task<Result<CurrentUserDto>> GetCurrentUserAsync(
            Guid userId,
            CancellationToken cancellationToken = default);
    }
}
