using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SSC.Application.Features.Auth.DTOs;
using SSC.Application.Interfaces.Identity;

namespace SSC.Persistence.Services.Auth
{
    internal sealed class JwtTokenService : IJwtTokenService
    {
        private readonly IConfiguration _configuration;

        public JwtTokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public JwtTokenDto GenerateToken(AuthUserTokenDto user)
        {
            var jwtSection = _configuration.GetSection("JwtSettings");
            var key = jwtSection["Key"];

            if (string.IsNullOrWhiteSpace(key))
            {
                throw new InvalidOperationException("JWT signing key is not configured.");
            }

            var issuer = jwtSection["Issuer"] ?? "SSC_API";
            var audience = jwtSection["Audience"] ?? "SSC_WEB";
            var duration = int.TryParse(jwtSection["DurationInMinutes"], out var minutes)
                ? minutes
                : 60;

            var expiresAt = DateTimeOffset.UtcNow.AddMinutes(duration);
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Name, user.FullName)
            };

            claims.AddRange(user.Roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var signingCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer,
                audience,
                claims,
                expires: expiresAt.UtcDateTime,
                signingCredentials: signingCredentials);

            return new JwtTokenDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAt = expiresAt
            };
        }
    }
}
