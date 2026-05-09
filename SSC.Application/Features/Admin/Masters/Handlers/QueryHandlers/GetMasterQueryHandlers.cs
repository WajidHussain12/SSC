using MediatR;
using SSC.Application.Features.Admin.Masters.DTOs;
using SSC.Application.Features.Admin.Masters.Queries;
using SSC.Application.Interfaces.Admin;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Admin.Masters.Handlers.QueryHandlers
{
    public sealed class GetCitiesQueryHandler : IRequestHandler<GetCitiesQuery, Result<IReadOnlyList<CityDto>>>
    {
        private readonly IAdminMasterService _service;
        public GetCitiesQueryHandler(IAdminMasterService service) => _service = service;
        public Task<Result<IReadOnlyList<CityDto>>> Handle(GetCitiesQuery request, CancellationToken cancellationToken) =>
            _service.GetCitiesAsync(cancellationToken);
    }

    public sealed class GetAreasQueryHandler : IRequestHandler<GetAreasQuery, Result<IReadOnlyList<AreaDto>>>
    {
        private readonly IAdminMasterService _service;
        public GetAreasQueryHandler(IAdminMasterService service) => _service = service;
        public Task<Result<IReadOnlyList<AreaDto>>> Handle(GetAreasQuery request, CancellationToken cancellationToken) =>
            _service.GetAreasAsync(cancellationToken);
    }

    public sealed class GetBmusQueryHandler : IRequestHandler<GetBmusQuery, Result<IReadOnlyList<BmuDto>>>
    {
        private readonly IAdminMasterService _service;
        public GetBmusQueryHandler(IAdminMasterService service) => _service = service;
        public Task<Result<IReadOnlyList<BmuDto>>> Handle(GetBmusQuery request, CancellationToken cancellationToken) =>
            _service.GetBmusAsync(cancellationToken);
    }

    public sealed class GetLaboratoriesQueryHandler : IRequestHandler<GetLaboratoriesQuery, Result<IReadOnlyList<LaboratoryDto>>>
    {
        private readonly IAdminMasterService _service;
        public GetLaboratoriesQueryHandler(IAdminMasterService service) => _service = service;
        public Task<Result<IReadOnlyList<LaboratoryDto>>> Handle(GetLaboratoriesQuery request, CancellationToken cancellationToken) =>
            _service.GetLaboratoriesAsync(cancellationToken);
    }

    public sealed class GetAdminLookupsQueryHandler : IRequestHandler<GetAdminLookupsQuery, Result<AdminLookupDataDto>>
    {
        private readonly IAdminMasterService _service;
        public GetAdminLookupsQueryHandler(IAdminMasterService service) => _service = service;
        public Task<Result<AdminLookupDataDto>> Handle(GetAdminLookupsQuery request, CancellationToken cancellationToken) =>
            _service.GetLookupsAsync(cancellationToken);
    }
}
