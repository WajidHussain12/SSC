namespace SSC.Application.Features.Admin.Masters.DTOs
{
    public sealed record SaveCityRequest
    {
        public Guid? Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Code { get; init; }
        public bool IsActive { get; init; } = true;
    }

    public sealed record SaveAreaRequest
    {
        public Guid? Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Code { get; init; }
        public string? PostalCode { get; init; }
        public Guid CityId { get; init; }
        public bool IsActive { get; init; } = true;
    }

    public sealed record SaveBmuRequest
    {
        public Guid? Id { get; init; }
        public string Code { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string Address { get; init; } = string.Empty;
        public string? ContactPersonName { get; init; }
        public string? ContactNumber { get; init; }
        public Guid CityId { get; init; }
        public Guid? AreaId { get; init; }
        public Guid? ConnectedLaboratoryId { get; init; }
        public bool IsActive { get; init; } = true;
    }

    public sealed record SaveLaboratoryRequest
    {
        public Guid? Id { get; init; }
        public string Code { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string Address { get; init; } = string.Empty;
        public string? ContactPersonName { get; init; }
        public string? ContactNumber { get; init; }
        public Guid CityId { get; init; }
        public Guid? AreaId { get; init; }
        public bool IsActive { get; init; } = true;
    }
}
