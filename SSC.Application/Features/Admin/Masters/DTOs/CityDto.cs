namespace SSC.Application.Features.Admin.Masters.DTOs
{
    public sealed class CityDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Code { get; init; }
        public bool IsActive { get; init; }
    }
}
