using SSC.Domain.Enums;

namespace SSC.Application.Features.Admin.Users.DTOs
{
    public sealed class UserListDto
    {
        public Guid UserId { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string? ContactNumber { get; init; }
        public string Role { get; init; } = string.Empty;
        public UserType UserType { get; init; }
        public string? BmuName { get; init; }
        public string? LaboratoryName { get; init; }
        public string? RiderName { get; init; }
        public bool IsActive { get; init; }
    }

    public sealed record RegisterUserRequest
    {
        public string FullName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public string? ContactNumber { get; init; }
        public string? WhatsAppNumber { get; init; }
        public Guid? BmuId { get; init; }
        public Guid? LaboratoryId { get; init; }
        public Guid? CityId { get; init; }
        public Guid? AreaId { get; init; }
        public RiderType? RiderType { get; init; }
        public bool IsActive { get; init; } = true;
    }

    public sealed record UpdateUserRequest
    {
        public Guid UserId { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string? ContactNumber { get; init; }
        public string? WhatsAppNumber { get; init; }
        public bool IsActive { get; init; } = true;
    }

    public sealed record SetUserActiveRequest
    {
        public Guid UserId { get; init; }
        public bool IsActive { get; init; }
    }

    public sealed record ResetPasswordRequest
    {
        public Guid UserId { get; init; }
        public string NewPassword { get; init; } = string.Empty;
    }
}
