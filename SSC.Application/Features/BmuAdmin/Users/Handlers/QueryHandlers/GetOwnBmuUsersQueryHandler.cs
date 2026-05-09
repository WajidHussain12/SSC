using MediatR;
using SSC.Application.Features.Admin.Users.DTOs;
using SSC.Application.Features.BmuAdmin.Users.Queries;
using SSC.Application.Interfaces.BmuAdmin;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.BmuAdmin.Users.Handlers.QueryHandlers
{
    public sealed class GetOwnBmuUsersQueryHandler
        : IRequestHandler<GetOwnBmuUsersQuery, Result<IReadOnlyList<UserListDto>>>
    {
        private readonly IBmuAdminUserService _service;

        public GetOwnBmuUsersQueryHandler(IBmuAdminUserService service)
        {
            _service = service;
        }

        public Task<Result<IReadOnlyList<UserListDto>>> Handle(
            GetOwnBmuUsersQuery request,
            CancellationToken cancellationToken)
        {
            return _service.GetOwnBmuUsersAsync(request.BmuAdminUserId, cancellationToken);
        }
    }
}
