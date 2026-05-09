using SSC.Application.Features.Admin.Common.DTOs;

namespace SSC.Application.Features.Admin.Masters.DTOs
{
    public sealed class AdminLookupDataDto
    {
        public IReadOnlyList<LookupDto> Cities { get; init; } = Array.Empty<LookupDto>();
        public IReadOnlyList<LookupDto> Areas { get; init; } = Array.Empty<LookupDto>();
        public IReadOnlyList<LookupDto> Bmus { get; init; } = Array.Empty<LookupDto>();
        public IReadOnlyList<LookupDto> Laboratories { get; init; } = Array.Empty<LookupDto>();
    }
}
