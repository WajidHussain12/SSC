using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SSC.Application.Features.Auth.DTOs;
using SSC.Application.Interfaces.Identity;
using SSC.Application.ResultPattern;
using SSC.Domain.Constants;
using SSC.Domain.Enums;
using SSC.Persistence.Context;
using SSC.Persistence.IdentityModels;

namespace SSC.Persistence.Services.Auth
{
    internal sealed class AuthService : IAuthService
    {
        private static readonly string[] RolePriority =
        {
            SystemRoles.Admin,
            SystemRoles.ProjectManager,
            SystemRoles.BmuAdmin,
            SystemRoles.BmuStaff,
            SystemRoles.Rider,
            SystemRoles.LabStaff
        };

        private readonly ApplicationDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtTokenService _jwtTokenService;

        public AuthService(
            ApplicationDbContext dbContext,
            UserManager<ApplicationUser> userManager,
            IJwtTokenService jwtTokenService)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _jwtTokenService = jwtTokenService;
        }

        public async Task<Result<LoginResponseDto>> LoginAsync(
            LoginRequestDto request,
            CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user is null || user.IsDeleted || !user.IsActive)
            {
                return InvalidLogin();
            }

            var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);

            if (!passwordValid)
            {
                return InvalidLogin();
            }

            var roles = (await _userManager.GetRolesAsync(user)).ToArray();
            var permissions = await GetPermissionCodesAsync(user.Id, roles, cancellationToken);
            var dashboardRoute = GetDefaultDashboardRoute(roles);

            var token = _jwtTokenService.GenerateToken(new AuthUserTokenDto
            {
                UserId = user.Id,
                Email = user.Email ?? string.Empty,
                FullName = user.FullName,
                Roles = roles
            });

            return Result<LoginResponseDto>.Ok(
                new LoginResponseDto
                {
                    Token = token.Token,
                    ExpiresAt = token.ExpiresAt,
                    UserId = user.Id,
                    FullName = user.FullName,
                    Email = user.Email ?? string.Empty,
                    Roles = roles,
                    Permissions = permissions,
                    DefaultDashboardRoute = dashboardRoute
                },
                "Login successful.");
        }

        public async Task<Result<CurrentUserDto>> GetCurrentUserAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user is null || user.IsDeleted || !user.IsActive)
            {
                return Result<CurrentUserDto>.Fail("User was not found.", statusCode: 404);
            }

            var roles = (await _userManager.GetRolesAsync(user)).ToArray();
            var permissions = await GetPermissionCodesAsync(user.Id, roles, cancellationToken);

            return Result<CurrentUserDto>.Ok(new CurrentUserDto
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Roles = roles,
                Permissions = permissions,
                DefaultDashboardRoute = GetDefaultDashboardRoute(roles)
            });
        }

        private async Task<IReadOnlyList<string>> GetPermissionCodesAsync(
            Guid userId,
            IReadOnlyCollection<string> roles,
            CancellationToken cancellationToken)
        {
            if (roles.Contains(SystemRoles.Admin, StringComparer.OrdinalIgnoreCase))
            {
                return await _dbContext.Permissions
                    .Where(permission => permission.IsActive && !permission.IsDeleted)
                    .OrderBy(permission => permission.Code)
                    .Select(permission => permission.Code)
                    .ToArrayAsync(cancellationToken);
            }

            var roleIds = await _dbContext.Roles
                .Where(role => roles.Contains(role.Name!))
                .Select(role => role.Id)
                .ToArrayAsync(cancellationToken);

            var permissionCodes = await _dbContext.RolePermissions
                .Where(rolePermission =>
                    roleIds.Contains(rolePermission.RoleId) &&
                    rolePermission.Effect == PermissionEffect.Allow &&
                    rolePermission.IsActive &&
                    !rolePermission.IsDeleted &&
                    rolePermission.Permission.IsActive &&
                    !rolePermission.Permission.IsDeleted)
                .Select(rolePermission => rolePermission.Permission.Code)
                .Distinct()
                .ToListAsync(cancellationToken);

            var userOverrides = await _dbContext.UserPermissions
                .Where(userPermission =>
                    userPermission.UserId == userId &&
                    userPermission.IsActive &&
                    !userPermission.IsDeleted &&
                    userPermission.Permission.IsActive &&
                    !userPermission.Permission.IsDeleted)
                .Select(userPermission => new
                {
                    userPermission.Permission.Code,
                    userPermission.Effect
                })
                .ToListAsync(cancellationToken);

            foreach (var overridePermission in userOverrides)
            {
                if (overridePermission.Effect == PermissionEffect.Deny)
                {
                    permissionCodes.RemoveAll(code =>
                        string.Equals(code, overridePermission.Code, StringComparison.OrdinalIgnoreCase));
                    continue;
                }

                if (!permissionCodes.Contains(overridePermission.Code, StringComparer.OrdinalIgnoreCase))
                {
                    permissionCodes.Add(overridePermission.Code);
                }
            }

            return permissionCodes
                .OrderBy(code => code)
                .ToArray();
        }

        private static string GetDefaultDashboardRoute(IEnumerable<string> roles)
        {
            var roleSet = roles.ToHashSet(StringComparer.OrdinalIgnoreCase);
            var primaryRole = RolePriority.FirstOrDefault(roleSet.Contains);

            return primaryRole switch
            {
                SystemRoles.Admin => "/Admin/Dashboard",
                SystemRoles.ProjectManager => "/ProjectManager/Dashboard",
                SystemRoles.BmuAdmin => "/BmuAdmin/Dashboard",
                SystemRoles.BmuStaff => "/BmuStaff/Dashboard",
                SystemRoles.Rider => "/Rider/Dashboard",
                SystemRoles.LabStaff => "/LabStaff/Dashboard",
                _ => "/Auth/AccessDenied"
            };
        }

        private static Result<LoginResponseDto> InvalidLogin()
        {
            return Result<LoginResponseDto>.Fail(
                "Invalid email or password.",
                statusCode: 401);
        }
    }
}
