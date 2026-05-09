using SSC.Domain.Common;
using SSC.Domain.Enums;

namespace SSC.Domain.Entities
{
    public class UserProfile : AuditableEntity
    {
        public Guid UserId { get; set; }

        public UserType UserType { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? ContactNumber { get; set; }

        public string? WhatsAppNumber { get; set; }

        public string? Address { get; set; }

        public Guid? CityId { get; set; }

        public City? City { get; set; }

        public Guid? AreaId { get; set; }

        public Area? Area { get; set; }

        public Guid? BmuId { get; set; }

        public Bmu? Bmu { get; set; }

        public Guid? LaboratoryId { get; set; }

        public Laboratory? Laboratory { get; set; }

        public Guid? RiderId { get; set; }

        public Rider? Rider { get; set; }
    }
}
