namespace SSC.Application.Features.Auth.DTOs
{
    public sealed class JwtTokenDto
    {
        public string Token { get; init; } = string.Empty;

        public DateTimeOffset ExpiresAt { get; init; }
    }
}
