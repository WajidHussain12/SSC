using MediatR;
using SSC.Application.Features.Admin.Users.DTOs;
using SSC.Application.Features.BmuAdmin.Users.Commands;
using SSC.Application.Interfaces.BmuAdmin;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.BmuAdmin.Users.Handlers.CommandHandlers
{
    public sealed class CreateOwnBmuStaffCommandHandler
        : IRequestHandler<CreateOwnBmuStaffCommand, Result<UserListDto>>
    {
        private readonly IBmuAdminUserService _service;

        public CreateOwnBmuStaffCommandHandler(IBmuAdminUserService service)
        {
            _service = service;
        }

        public Task<Result<UserListDto>> Handle(
            CreateOwnBmuStaffCommand request,
            CancellationToken cancellationToken)
        {
            return _service.CreateOwnBmuStaffAsync(
                request.BmuAdminUserId,
                request.Request,
                cancellationToken);
        }
    }

    public sealed class UpdateOwnBmuStaffCommandHandler
        : IRequestHandler<UpdateOwnBmuStaffCommand, Result<UserListDto>>
    {
        private readonly IBmuAdminUserService _service;

        public UpdateOwnBmuStaffCommandHandler(IBmuAdminUserService service)
        {
            _service = service;
        }

        public Task<Result<UserListDto>> Handle(
            UpdateOwnBmuStaffCommand request,
            CancellationToken cancellationToken)
        {
            return _service.UpdateOwnBmuStaffAsync(
                request.BmuAdminUserId,
                request.Request,
                cancellationToken);
        }
    }

    public sealed class SetOwnBmuStaffActiveCommandHandler
        : IRequestHandler<SetOwnBmuStaffActiveCommand, Result>
    {
        private readonly IBmuAdminUserService _service;

        public SetOwnBmuStaffActiveCommandHandler(IBmuAdminUserService service)
        {
            _service = service;
        }

        public Task<Result> Handle(
            SetOwnBmuStaffActiveCommand request,
            CancellationToken cancellationToken)
        {
            return _service.SetOwnBmuStaffActiveAsync(
                request.BmuAdminUserId,
                request.Request,
                cancellationToken);
        }
    }
}
