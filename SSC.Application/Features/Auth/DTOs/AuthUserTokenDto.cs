namespace SSC.Application.Features.Auth.DTOs
{
    public sealed class AuthUserTokenDto
    {
        public Guid UserId { get; init; }

        public string Email { get; init; } = string.Empty;

        public string FullName { get; init; } = string.Empty;

        public IReadOnlyList<string> Roles { get; init; } = Array.Empty<string>();
    }
}
