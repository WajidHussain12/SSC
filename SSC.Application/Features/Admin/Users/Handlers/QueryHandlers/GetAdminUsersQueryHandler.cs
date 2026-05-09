using MediatR;
using SSC.Application.Features.Admin.Users.DTOs;
using SSC.Application.Features.Admin.Users.Queries;
using SSC.Application.Interfaces.Admin;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Admin.Users.Handlers.QueryHandlers
{
    public sealed class GetAdminUsersQueryHandler
        : IRequestHandler<GetAdminUsersQuery, Result<IReadOnlyList<UserListDto>>>
    {
        private readonly IAdminUserService _service;
        public GetAdminUsersQueryHandler(IAdminUserService service) => _service = service;
        public Task<Result<IReadOnlyList<UserListDto>>> Handle(GetAdminUsersQuery request, CancellationToken cancellationToken) =>
            _service.GetUsersAsync(request.UserType, cancellationToken);
    }
}
