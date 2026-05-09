using Microsoft.EntityFrameworkCore;
using SSC.Application.Features.Admin.Users.DTOs;
using SSC.Application.Interfaces.Admin;
using SSC.Application.Interfaces.BmuAdmin;
using SSC.Application.ResultPattern;
using SSC.Domain.Enums;
using SSC.Persistence.Context;

namespace SSC.Persistence.Services.BmuAdmin
{
    public sealed class BmuAdminUserService : IBmuAdminUserService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAdminUserService _adminUserService;

        public BmuAdminUserService(
            ApplicationDbContext context,
            IAdminUserService adminUserService)
        {
            _context = context;
            _adminUserService = adminUserService;
        }

        public async Task<Result<IReadOnlyList<UserListDto>>> GetOwnBmuUsersAsync(
            Guid bmuAdminUserId,
            CancellationToken cancellationToken = default)
        {
            if (await IsAdminAsync(bmuAdminUserId, cancellationToken))
            {
                return await _adminUserService.GetUsersAsync(UserType.BmuStaff, cancellationToken);
            }

            var bmuIdResult = await GetBmuIdAsync(bmuAdminUserId, cancellationToken);
            if (!bmuIdResult.Success || !bmuIdResult.Data.HasValue)
            {
                return Result<IReadOnlyList<UserListDto>>.Fail(
                    bmuIdResult.Message,
                    bmuIdResult.Errors,
                    bmuIdResult.StatusCode);
            }

            var users = await _adminUserService.GetUsersAsync(UserType.BmuStaff, cancellationToken);
            if (!users.Success || users.Data is null)
            {
                return users;
            }

            var allowedUserIds = await _context.UserProfiles
                .AsNoTracking()
                .Where(profile => profile.BmuId == bmuIdResult.Data.Value &&
                                  profile.UserType == UserType.BmuStaff &&
                                  !profile.IsDeleted)
                .Select(profile => profile.UserId)
                .ToListAsync(cancellationToken);

            var filtered = users.Data
                .Where(user => allowedUserIds.Contains(user.UserId))
                .ToList();

            return Result<IReadOnlyList<UserListDto>>.Ok(filtered);
        }

        public async Task<Result<UserListDto>> CreateOwnBmuStaffAsync(
            Guid bmuAdminUserId,
            RegisterUserRequest request,
            CancellationToken cancellationToken = default)
        {
            if (await IsAdminAsync(bmuAdminUserId, cancellationToken))
            {
                return request.BmuId.HasValue
                    ? await _adminUserService.RegisterUserAsync(UserType.BmuStaff, request, cancellationToken)
                    : Result<UserListDto>.Fail("BMU is required when Admin creates BMU Staff from this screen.", statusCode: 400);
            }

            var bmuIdResult = await GetBmuIdAsync(bmuAdminUserId, cancellationToken);
            if (!bmuIdResult.Success || !bmuIdResult.Data.HasValue)
            {
                return Result<UserListDto>.Fail(
                    bmuIdResult.Message,
                    bmuIdResult.Errors,
                    bmuIdResult.StatusCode);
            }

            var scopedRequest = new RegisterUserRequest
            {
                FullName = request.FullName,
                Email = request.Email,
                Password = request.Password,
                ContactNumber = request.ContactNumber,
                WhatsAppNumber = request.WhatsAppNumber,
                BmuId = bmuIdResult.Data.Value,
                IsActive = request.IsActive
            };

            return await _adminUserService.RegisterUserAsync(
                UserType.BmuStaff,
                scopedRequest,
                cancellationToken);
        }

        public async Task<Result<UserListDto>> UpdateOwnBmuStaffAsync(
            Guid bmuAdminUserId,
            UpdateUserRequest request,
            CancellationToken cancellationToken = default)
        {
            var ownership = await EnsureOwnBmuStaffAsync(
                bmuAdminUserId,
                request.UserId,
                cancellationToken);

            if (!ownership.Success)
            {
                return Result<UserListDto>.Fail(
                    ownership.Message,
                    ownership.Errors,
                    ownership.StatusCode);
            }

            return await _adminUserService.UpdateUserAsync(request, cancellationToken);
        }

        public async Task<Result> SetOwnBmuStaffActiveAsync(
            Guid bmuAdminUserId,
            SetUserActiveRequest request,
            CancellationToken cancellationToken = default)
        {
            var ownership = await EnsureOwnBmuStaffAsync(
                bmuAdminUserId,
                request.UserId,
                cancellationToken);

            if (!ownership.Success)
            {
                return ownership;
            }

            return await _adminUserService.SetUserActiveAsync(request, cancellationToken);
        }

        private async Task<Result<Guid?>> GetBmuIdAsync(Guid bmuAdminUserId, CancellationToken cancellationToken)
        {
            var profile = await _context.UserProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    item => item.UserId == bmuAdminUserId &&
                            item.UserType == UserType.BmuAdmin &&
                            item.IsActive &&
                            !item.IsDeleted,
                    cancellationToken);

            if (profile is null)
            {
                return Result<Guid?>.Fail("BMU Admin profile was not found.", statusCode: 403);
            }

            if (!profile.BmuId.HasValue)
            {
                return Result<Guid?>.Fail("BMU Admin is not assigned to a BMU.", statusCode: 403);
            }

            return Result<Guid?>.Ok(profile.BmuId);
        }

        private async Task<bool> IsAdminAsync(Guid userId, CancellationToken cancellationToken)
        {
            return await _context.UserProfiles
                .AsNoTracking()
                .AnyAsync(
                    profile => profile.UserId == userId &&
                               profile.UserType == UserType.Admin &&
                               profile.IsActive &&
                               !profile.IsDeleted,
                    cancellationToken);
        }

        private async Task<Result> EnsureOwnBmuStaffAsync(
            Guid bmuAdminUserId,
            Guid targetUserId,
            CancellationToken cancellationToken)
        {
            var bmuIdResult = await GetBmuIdAsync(bmuAdminUserId, cancellationToken);
            if (!bmuIdResult.Success || !bmuIdResult.Data.HasValue)
            {
                return Result.Fail(bmuIdResult.Message, bmuIdResult.Errors, bmuIdResult.StatusCode);
            }

            var belongsToOwnBmu = await _context.UserProfiles.AnyAsync(
                profile => profile.UserId == targetUserId &&
                           profile.UserType == UserType.BmuStaff &&
                           profile.BmuId == bmuIdResult.Data.Value &&
                           !profile.IsDeleted,
                cancellationToken);

            return belongsToOwnBmu
                ? Result.Ok()
                : Result.Fail("User is not under your BMU.", statusCode: 403);
        }
    }
}
