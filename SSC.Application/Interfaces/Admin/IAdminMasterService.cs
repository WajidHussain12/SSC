using SSC.Application.Features.Admin.Masters.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Interfaces.Admin
{
    public interface IAdminMasterService
    {
        Task<Result<IReadOnlyList<CityDto>>> GetCitiesAsync(CancellationToken cancellationToken = default);
        Task<Result<CityDto>> SaveCityAsync(SaveCityRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<AreaDto>>> GetAreasAsync(CancellationToken cancellationToken = default);
        Task<Result<AreaDto>> SaveAreaAsync(SaveAreaRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<BmuDto>>> GetBmusAsync(CancellationToken cancellationToken = default);
        Task<Result<BmuDto>> SaveBmuAsync(SaveBmuRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<LaboratoryDto>>> GetLaboratoriesAsync(CancellationToken cancellationToken = default);
        Task<Result<LaboratoryDto>> SaveLaboratoryAsync(SaveLaboratoryRequest request, CancellationToken cancellationToken = default);
        Task<Result<AdminLookupDataDto>> GetLookupsAsync(CancellationToken cancellationToken = default);
    }
}
