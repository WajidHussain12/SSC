using Microsoft.AspNetCore.Identity;

namespace SSC.Persistence.IdentityModels
{
    public class ApplicationRole : IdentityRole<Guid>
    {
        public string? Description { get; set; }

        public bool IsSystemRole { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTimeOffset? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }

        public bool IsDeleted { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
