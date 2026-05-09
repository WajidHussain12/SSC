using MediatR;
using SSC.Application.Features.ProjectManager.Assignments.Commands;
using SSC.Application.Features.ProjectManager.Assignments.DTOs;
using SSC.Application.Features.ProjectManager.Assignments.Queries;
using SSC.Application.Features.ProjectManager.AutoAssignmentRules.Commands;
using SSC.Application.Features.ProjectManager.AutoAssignmentRules.DTOs;
using SSC.Application.Features.ProjectManager.AutoAssignmentRules.Queries;
using SSC.Application.Features.ProjectManager.TargetTimes.Commands;
using SSC.Application.Features.ProjectManager.TargetTimes.DTOs;
using SSC.Application.Features.ProjectManager.TargetTimes.Queries;
using SSC.Application.Interfaces.ProjectManager;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.ProjectManager.Assignments.Handlers
{
    public sealed class ProjectManagerAssignmentHandlers :
        IRequestHandler<GetProjectManagerAssignmentsQuery, Result<IReadOnlyList<BmuRiderAssignmentDto>>>,
        IRequestHandler<GetProjectManagerAssignmentDetailsQuery, Result<BmuRiderAssignmentDto>>,
        IRequestHandler<GetBmusWithPendingSamplesQuery, Result<IReadOnlyList<BmuPendingSampleSummaryDto>>>,
        IRequestHandler<GetActiveRidersQuery, Result<IReadOnlyList<ActiveRiderDto>>>,
        IRequestHandler<CreateBmuRiderAssignmentCommand, Result<BmuRiderAssignmentDto>>,
        IRequestHandler<GetTargetDeliveryTimesQuery, Result<IReadOnlyList<TargetDeliveryTimeDto>>>,
        IRequestHandler<SaveTargetDeliveryTimeCommand, Result<TargetDeliveryTimeDto>>,
        IRequestHandler<GetAutoAssignmentRulesQuery, Result<IReadOnlyList<AutoAssignmentRuleDto>>>,
        IRequestHandler<SaveAutoAssignmentRuleCommand, Result<AutoAssignmentRuleDto>>
    {
        private readonly IProjectManagerAssignmentService _service;

        public ProjectManagerAssignmentHandlers(IProjectManagerAssignmentService service)
        {
            _service = service;
        }

        public Task<Result<IReadOnlyList<BmuRiderAssignmentDto>>> Handle(GetProjectManagerAssignmentsQuery request, CancellationToken cancellationToken) =>
            _service.GetAssignmentsAsync(cancellationToken);

        public Task<Result<BmuRiderAssignmentDto>> Handle(GetProjectManagerAssignmentDetailsQuery request, CancellationToken cancellationToken) =>
            _service.GetAssignmentDetailsAsync(request.AssignmentId, cancellationToken);

        public Task<Result<IReadOnlyList<BmuPendingSampleSummaryDto>>> Handle(GetBmusWithPendingSamplesQuery request, CancellationToken cancellationToken) =>
            _service.GetBmusWithPendingSamplesAsync(cancellationToken);

        public Task<Result<IReadOnlyList<ActiveRiderDto>>> Handle(GetActiveRidersQuery request, CancellationToken cancellationToken) =>
            _service.GetActiveRidersAsync(cancellationToken);

        public Task<Result<BmuRiderAssignmentDto>> Handle(CreateBmuRiderAssignmentCommand request, CancellationToken cancellationToken) =>
            _service.CreateAssignmentAsync(request.ProjectManagerUserId, request.Request, cancellationToken);

        public Task<Result<IReadOnlyList<TargetDeliveryTimeDto>>> Handle(GetTargetDeliveryTimesQuery request, CancellationToken cancellationToken) =>
            _service.GetTargetTimesAsync(cancellationToken);

        public Task<Result<TargetDeliveryTimeDto>> Handle(SaveTargetDeliveryTimeCommand request, CancellationToken cancellationToken) =>
            _service.SaveTargetTimeAsync(request.Request, cancellationToken);

        public Task<Result<IReadOnlyList<AutoAssignmentRuleDto>>> Handle(GetAutoAssignmentRulesQuery request, CancellationToken cancellationToken) =>
            _service.GetAutoAssignmentRulesAsync(cancellationToken);

        public Task<Result<AutoAssignmentRuleDto>> Handle(SaveAutoAssignmentRuleCommand request, CancellationToken cancellationToken) =>
            _service.SaveAutoAssignmentRuleAsync(request.Request, cancellationToken);
    }
}
