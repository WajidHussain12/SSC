using MediatR;
using SSC.Application.Interfaces.Reporting;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Dashboards.Shared
{
    public sealed class GetAdminDashboardQueryHandler
        : IRequestHandler<GetAdminDashboardQuery, Result<DashboardDto>>
    {
        private readonly IReportingDashboardService _service;
        public GetAdminDashboardQueryHandler(IReportingDashboardService service) => _service = service;
        public Task<Result<DashboardDto>> Handle(GetAdminDashboardQuery request, CancellationToken cancellationToken) =>
            _service.GetDashboardAsync("Admin", request.CurrentUserId, cancellationToken);
    }

    public sealed class GetProjectManagerDashboardQueryHandler
        : IRequestHandler<GetProjectManagerDashboardQuery, Result<DashboardDto>>
    {
        private readonly IReportingDashboardService _service;
        public GetProjectManagerDashboardQueryHandler(IReportingDashboardService service) => _service = service;
        public Task<Result<DashboardDto>> Handle(GetProjectManagerDashboardQuery request, CancellationToken cancellationToken) =>
            _service.GetDashboardAsync("ProjectManager", request.CurrentUserId, cancellationToken);
    }

    public sealed class GetBmuAdminDashboardQueryHandler
        : IRequestHandler<GetBmuAdminDashboardQuery, Result<DashboardDto>>
    {
        private readonly IReportingDashboardService _service;
        public GetBmuAdminDashboardQueryHandler(IReportingDashboardService service) => _service = service;
        public Task<Result<DashboardDto>> Handle(GetBmuAdminDashboardQuery request, CancellationToken cancellationToken) =>
            _service.GetDashboardAsync("BmuAdmin", request.CurrentUserId, cancellationToken);
    }

    public sealed class GetBmuStaffDashboardQueryHandler
        : IRequestHandler<GetBmuStaffDashboardQuery, Result<DashboardDto>>
    {
        private readonly IReportingDashboardService _service;
        public GetBmuStaffDashboardQueryHandler(IReportingDashboardService service) => _service = service;
        public Task<Result<DashboardDto>> Handle(GetBmuStaffDashboardQuery request, CancellationToken cancellationToken) =>
            _service.GetDashboardAsync("BmuStaff", request.CurrentUserId, cancellationToken);
    }

    public sealed class GetRiderDashboardQueryHandler
        : IRequestHandler<GetRiderDashboardQuery, Result<DashboardDto>>
    {
        private readonly IReportingDashboardService _service;
        public GetRiderDashboardQueryHandler(IReportingDashboardService service) => _service = service;
        public Task<Result<DashboardDto>> Handle(GetRiderDashboardQuery request, CancellationToken cancellationToken) =>
            _service.GetDashboardAsync("Rider", request.CurrentUserId, cancellationToken);
    }

    public sealed class GetLabStaffDashboardQueryHandler
        : IRequestHandler<GetLabStaffDashboardQuery, Result<DashboardDto>>
    {
        private readonly IReportingDashboardService _service;
        public GetLabStaffDashboardQueryHandler(IReportingDashboardService service) => _service = service;
        public Task<Result<DashboardDto>> Handle(GetLabStaffDashboardQuery request, CancellationToken cancellationToken) =>
            _service.GetDashboardAsync("LabStaff", request.CurrentUserId, cancellationToken);
    }
}
