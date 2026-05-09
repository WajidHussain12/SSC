using SSC.Application.Features.Auth.DTOs;

namespace SSC.Application.Interfaces.Identity
{
    public interface IJwtTokenService
    {
        JwtTokenDto GenerateToken(AuthUserTokenDto user);
    }
}
