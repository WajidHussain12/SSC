namespace SSC.Application.Features.Auth.DTOs
{
    public sealed class LoginResponseDto
    {
        public string Token { get; init; } = string.Empty;

        public DateTimeOffset ExpiresAt { get; init; }

        public Guid UserId { get; init; }

        public string FullName { get; init; } = string.Empty;

        public string Email { get; init; } = string.Empty;

        public IReadOnlyList<string> Roles { get; init; } = Array.Empty<string>();

        public IReadOnlyList<string> Permissions { get; init; } = Array.Empty<string>();

        public string DefaultDashboardRoute { get; init; } = string.Empty;
    }
}
