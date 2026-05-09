using MediatR;
using SSC.Application.Features.Admin.Users.Commands;
using SSC.Application.Features.Admin.Users.DTOs;
using SSC.Application.Interfaces.Admin;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Admin.Users.Handlers.CommandHandlers
{
    public sealed class RegisterAdminUserCommandHandler
        : IRequestHandler<RegisterAdminUserCommand, Result<UserListDto>>
    {
        private readonly IAdminUserService _service;
        public RegisterAdminUserCommandHandler(IAdminUserService service) => _service = service;
        public Task<Result<UserListDto>> Handle(RegisterAdminUserCommand request, CancellationToken cancellationToken) =>
            _service.RegisterUserAsync(request.UserType, request.Request, cancellationToken);
    }

    public sealed class UpdateAdminUserCommandHandler
        : IRequestHandler<UpdateAdminUserCommand, Result<UserListDto>>
    {
        private readonly IAdminUserService _service;
        public UpdateAdminUserCommandHandler(IAdminUserService service) => _service = service;
        public Task<Result<UserListDto>> Handle(UpdateAdminUserCommand request, CancellationToken cancellationToken) =>
            _service.UpdateUserAsync(request.Request, cancellationToken);
    }

    public sealed class SetUserActiveCommandHandler : IRequestHandler<SetUserActiveCommand, Result>
    {
        private readonly IAdminUserService _service;
        public SetUserActiveCommandHandler(IAdminUserService service) => _service = service;
        public Task<Result> Handle(SetUserActiveCommand request, CancellationToken cancellationToken) =>
            _service.SetUserActiveAsync(request.Request, cancellationToken);
    }

    public sealed class ResetUserPasswordCommandHandler : IRequestHandler<ResetUserPasswordCommand, Result>
    {
        private readonly IAdminUserService _service;
        public ResetUserPasswordCommandHandler(IAdminUserService service) => _service = service;
        public Task<Result> Handle(ResetUserPasswordCommand request, CancellationToken cancellationToken) =>
            _service.ResetPasswordAsync(request.Request, cancellationToken);
    }
}
