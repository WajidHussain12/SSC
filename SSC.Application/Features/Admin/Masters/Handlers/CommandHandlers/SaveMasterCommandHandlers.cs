using MediatR;
using SSC.Application.Features.Admin.Masters.Commands;
using SSC.Application.Features.Admin.Masters.DTOs;
using SSC.Application.Interfaces.Admin;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Admin.Masters.Handlers.CommandHandlers
{
    public sealed class SaveCityCommandHandler : IRequestHandler<SaveCityCommand, Result<CityDto>>
    {
        private readonly IAdminMasterService _service;
        public SaveCityCommandHandler(IAdminMasterService service) => _service = service;
        public Task<Result<CityDto>> Handle(SaveCityCommand request, CancellationToken cancellationToken) =>
            _service.SaveCityAsync(request.Request, cancellationToken);
    }

    public sealed class SaveAreaCommandHandler : IRequestHandler<SaveAreaCommand, Result<AreaDto>>
    {
        private readonly IAdminMasterService _service;
        public SaveAreaCommandHandler(IAdminMasterService service) => _service = service;
        public Task<Result<AreaDto>> Handle(SaveAreaCommand request, CancellationToken cancellationToken) =>
            _service.SaveAreaAsync(request.Request, cancellationToken);
    }

    public sealed class SaveBmuCommandHandler : IRequestHandler<SaveBmuCommand, Result<BmuDto>>
    {
        private readonly IAdminMasterService _service;
        public SaveBmuCommandHandler(IAdminMasterService service) => _service = service;
        public Task<Result<BmuDto>> Handle(SaveBmuCommand request, CancellationToken cancellationToken) =>
            _service.SaveBmuAsync(request.Request, cancellationToken);
    }

    public sealed class SaveLaboratoryCommandHandler : IRequestHandler<SaveLaboratoryCommand, Result<LaboratoryDto>>
    {
        private readonly IAdminMasterService _service;
        public SaveLaboratoryCommandHandler(IAdminMasterService service) => _service = service;
        public Task<Result<LaboratoryDto>> Handle(SaveLaboratoryCommand request, CancellationToken cancellationToken) =>
            _service.SaveLaboratoryAsync(request.Request, cancellationToken);
    }
}
