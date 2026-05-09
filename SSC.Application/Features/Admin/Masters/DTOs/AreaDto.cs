namespace SSC.Application.Features.Admin.Masters.DTOs
{
    public sealed class AreaDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Code { get; init; }
        public string? PostalCode { get; init; }
        public Guid CityId { get; init; }
        public string CityName { get; init; } = string.Empty;
        public bool IsActive { get; init; }
    }
}
