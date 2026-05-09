using MediatR;
using SSC.Application.Features.Dashboards.Shared;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Dashboards.Shared
{
    public sealed record GetAdminDashboardQuery(Guid CurrentUserId) : IRequest<Result<DashboardDto>>;
    public sealed record GetProjectManagerDashboardQuery(Guid CurrentUserId) : IRequest<Result<DashboardDto>>;
    public sealed record GetBmuAdminDashboardQuery(Guid CurrentUserId) : IRequest<Result<DashboardDto>>;
    public sealed record GetBmuStaffDashboardQuery(Guid CurrentUserId) : IRequest<Result<DashboardDto>>;
    public sealed record GetRiderDashboardQuery(Guid CurrentUserId) : IRequest<Result<DashboardDto>>;
    public sealed record GetLabStaffDashboardQuery(Guid CurrentUserId) : IRequest<Result<DashboardDto>>;
}
