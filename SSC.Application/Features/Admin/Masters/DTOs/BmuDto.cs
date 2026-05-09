namespace SSC.Application.Features.Admin.Masters.DTOs
{
    public sealed class BmuDto
    {
        public Guid Id { get; init; }
        public string Code { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string Address { get; init; } = string.Empty;
        public string? ContactPersonName { get; init; }
        public string? ContactNumber { get; init; }
        public Guid CityId { get; init; }
        public string CityName { get; init; } = string.Empty;
        public Guid? AreaId { get; init; }
        public string? AreaName { get; init; }
        public Guid? ConnectedLaboratoryId { get; init; }
        public string? ConnectedLaboratoryName { get; init; }
        public bool IsActive { get; init; }
    }
}
