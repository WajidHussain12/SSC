using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SSC.Application.Features.Admin.Users.DTOs;
using SSC.Application.Interfaces.Admin;
using SSC.Application.ResultPattern;
using SSC.Domain.Constants;
using SSC.Domain.Entities;
using SSC.Domain.Enums;
using SSC.Persistence.Context;
using SSC.Persistence.IdentityModels;
using RiderEntity = SSC.Domain.Entities.Rider;

namespace SSC.Persistence.Services.Admin
{
    public sealed class AdminUserService : IAdminUserService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;

        public AdminUserService(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<Result<IReadOnlyList<UserListDto>>> GetUsersAsync(
            UserType? userType = null,
            CancellationToken cancellationToken = default)
        {
            var query = _context.UserProfiles
                .AsNoTracking()
                .Include(profile => profile.Bmu)
                .Include(profile => profile.Laboratory)
                .Include(profile => profile.Rider)
                .Where(profile => !profile.IsDeleted);

            if (userType.HasValue)
            {
                query = query.Where(profile => profile.UserType == userType.Value);
            }

            var profiles = await query
                .OrderBy(profile => profile.FullName)
                .ToListAsync(cancellationToken);

            var userIds = profiles.Select(profile => profile.UserId).ToArray();
            var users = await _userManager.Users
                .Where(user => userIds.Contains(user.Id))
                .ToListAsync(cancellationToken);
            var userMap = users.ToDictionary(user => user.Id);

            var roleRows = await (
                    from userRole in _context.UserRoles.AsNoTracking()
                    join role in _context.Roles.AsNoTracking()
                        on userRole.RoleId equals role.Id
                    where userIds.Contains(userRole.UserId)
                    select new { userRole.UserId, role.Name })
                .ToListAsync(cancellationToken);

            var roleMap = roleRows
                .GroupBy(row => row.UserId)
                .ToDictionary(
                    group => group.Key,
                    group => string.Join(", ", group.Select(row => row.Name).Where(name => name != null)));

            var result = profiles.Select(profile =>
            {
                userMap.TryGetValue(profile.UserId, out var user);
                roleMap.TryGetValue(profile.UserId, out var role);

                return new UserListDto
                {
                    UserId = profile.UserId,
                    FullName = profile.FullName,
                    Email = profile.Email,
                    ContactNumber = profile.ContactNumber,
                    Role = role ?? string.Empty,
                    UserType = profile.UserType,
                    BmuName = profile.Bmu?.Name,
                    LaboratoryName = profile.Laboratory?.Name,
                    RiderName = profile.Rider?.FullName,
                    IsActive = user?.IsActive ?? profile.IsActive
                };
            }).ToList();

            return Result<IReadOnlyList<UserListDto>>.Ok(result);
        }

        public async Task<Result<UserListDto>> RegisterUserAsync(
            UserType userType,
            RegisterUserRequest request,
            CancellationToken cancellationToken = default)
        {
            var roleName = GetRoleName(userType);

            if (roleName is null)
            {
                return Result<UserListDto>.Fail("Unsupported registration type.", statusCode: 400);
            }

            var validation = await ValidateRegistrationAsync(userType, request, cancellationToken);
            if (!validation.Success)
            {
                return Result<UserListDto>.Fail(validation.Message, validation.Errors, validation.StatusCode);
            }

            if (await _userManager.FindByEmailAsync(request.Email.Trim()) is not null)
            {
                return Result<UserListDto>.Fail("A user with this email already exists.", statusCode: 409);
            }

            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                return Result<UserListDto>.Fail("Required role is missing. Run the security seed first.", statusCode: 500);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var user = new ApplicationUser
            {
                UserName = request.Email.Trim(),
                Email = request.Email.Trim(),
                FullName = request.FullName.Trim(),
                PhoneNumber = NormalizeOptional(request.ContactNumber),
                IsActive = request.IsActive,
                CreatedAt = DateTimeOffset.UtcNow
            };

            var createResult = await _userManager.CreateAsync(user, request.Password);
            if (!createResult.Succeeded)
            {
                return Result<UserListDto>.Fail(
                    "User could not be created.",
                    createResult.Errors.Select(error => error.Description),
                    400);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, roleName);
            if (!roleResult.Succeeded)
            {
                return Result<UserListDto>.Fail(
                    "Role could not be assigned.",
                    roleResult.Errors.Select(error => error.Description),
                    400);
            }

            Guid? riderId = null;
            if (userType == UserType.Rider)
            {
                var rider = new RiderEntity
                {
                    RiderUserId = user.Id,
                    RiderType = request.RiderType ?? RiderType.SamplePickup,
                    FullName = request.FullName.Trim(),
                    ContactNumber = request.ContactNumber?.Trim() ?? string.Empty,
                    WhatsAppNumber = NormalizeOptional(request.WhatsAppNumber),
                    CityId = request.CityId,
                    AreaId = request.AreaId,
                    IsActive = request.IsActive
                };

                _context.Riders.Add(rider);
                await _context.SaveChangesAsync(cancellationToken);
                riderId = rider.Id;
            }

            var profile = new UserProfile
            {
                UserId = user.Id,
                UserType = userType,
                FullName = request.FullName.Trim(),
                Email = request.Email.Trim(),
                ContactNumber = NormalizeOptional(request.ContactNumber),
                WhatsAppNumber = NormalizeOptional(request.WhatsAppNumber),
                CityId = request.CityId,
                AreaId = request.AreaId,
                BmuId = request.BmuId,
                LaboratoryId = request.LaboratoryId,
                RiderId = riderId,
                IsActive = request.IsActive
            };

            _context.UserProfiles.Add(profile);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            var users = await GetUsersAsync(userType, cancellationToken);
            var created = users.Data?.FirstOrDefault(item => item.UserId == user.Id);

            return Result<UserListDto>.Ok(created, "User registered successfully.", 201);
        }

        public async Task<Result<UserListDto>> UpdateUserAsync(
            UpdateUserRequest request,
            CancellationToken cancellationToken = default)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(
                item => item.Id == request.UserId,
                cancellationToken);

            if (user is null)
            {
                return Result<UserListDto>.Fail("User was not found.", statusCode: 404);
            }

            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(item => item.UserId == request.UserId, cancellationToken);

            if (profile is null)
            {
                return Result<UserListDto>.Fail("User profile was not found.", statusCode: 404);
            }

            user.FullName = request.FullName.Trim();
            user.PhoneNumber = NormalizeOptional(request.ContactNumber);
            user.IsActive = request.IsActive;
            user.UpdatedAt = DateTimeOffset.UtcNow;

            profile.FullName = request.FullName.Trim();
            profile.ContactNumber = NormalizeOptional(request.ContactNumber);
            profile.WhatsAppNumber = NormalizeOptional(request.WhatsAppNumber);
            profile.IsActive = request.IsActive;

            if (profile.RiderId.HasValue)
            {
                var rider = await _context.Riders.FirstOrDefaultAsync(
                    item => item.Id == profile.RiderId.Value,
                    cancellationToken);

                if (rider is not null)
                {
                    rider.FullName = request.FullName.Trim();
                    rider.ContactNumber = request.ContactNumber?.Trim() ?? rider.ContactNumber;
                    rider.WhatsAppNumber = NormalizeOptional(request.WhatsAppNumber);
                    rider.IsActive = request.IsActive;
                }
            }

            var identityResult = await _userManager.UpdateAsync(user);
            if (!identityResult.Succeeded)
            {
                return Result<UserListDto>.Fail(
                    "User could not be updated.",
                    identityResult.Errors.Select(error => error.Description));
            }

            await _context.SaveChangesAsync(cancellationToken);

            var users = await GetUsersAsync(profile.UserType, cancellationToken);
            var updated = users.Data?.FirstOrDefault(item => item.UserId == request.UserId);

            return Result<UserListDto>.Ok(updated, "User updated successfully.");
        }

        public async Task<Result> SetUserActiveAsync(
            SetUserActiveRequest request,
            CancellationToken cancellationToken = default)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(
                item => item.Id == request.UserId,
                cancellationToken);

            if (user is null)
            {
                return Result.Fail("User was not found.", statusCode: 404);
            }

            var profile = await _context.UserProfiles.FirstOrDefaultAsync(
                item => item.UserId == request.UserId,
                cancellationToken);

            user.IsActive = request.IsActive;
            user.UpdatedAt = DateTimeOffset.UtcNow;

            if (profile is not null)
            {
                profile.IsActive = request.IsActive;

                if (profile.RiderId.HasValue)
                {
                    var rider = await _context.Riders.FirstOrDefaultAsync(
                        item => item.Id == profile.RiderId.Value,
                        cancellationToken);

                    if (rider is not null)
                    {
                        rider.IsActive = request.IsActive;
                    }
                }
            }

            var identityResult = await _userManager.UpdateAsync(user);
            if (!identityResult.Succeeded)
            {
                return Result.Fail(
                    "User active status could not be updated.",
                    identityResult.Errors.Select(error => error.Description));
            }

            await _context.SaveChangesAsync(cancellationToken);
            return Result.Ok("User active status updated successfully.");
        }

        public async Task<Result> ResetPasswordAsync(
            ResetPasswordRequest request,
            CancellationToken cancellationToken = default)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(
                item => item.Id == request.UserId,
                cancellationToken);

            if (user is null)
            {
                return Result.Fail("User was not found.", statusCode: 404);
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, request.NewPassword);

            if (!result.Succeeded)
            {
                return Result.Fail(
                    "Password could not be reset.",
                    result.Errors.Select(error => error.Description),
                    400);
            }

            return Result.Ok("Password reset successfully.");
        }

        private async Task<Result> ValidateRegistrationAsync(
            UserType userType,
            RegisterUserRequest request,
            CancellationToken cancellationToken)
        {
            if (userType is UserType.BmuAdmin or UserType.BmuStaff &&
                (!request.BmuId.HasValue ||
                 !await _context.Bmus.AnyAsync(bmu => bmu.Id == request.BmuId.Value && bmu.IsActive, cancellationToken)))
            {
                return Result.Fail("A valid BMU assignment is required.", statusCode: 400);
            }

            if (userType == UserType.LabStaff &&
                (!request.LaboratoryId.HasValue ||
                 !await _context.Laboratories.AnyAsync(lab => lab.Id == request.LaboratoryId.Value && lab.IsActive, cancellationToken)))
            {
                return Result.Fail("A valid laboratory assignment is required.", statusCode: 400);
            }

            if (userType == UserType.Rider &&
                string.IsNullOrWhiteSpace(request.ContactNumber))
            {
                return Result.Fail("Rider contact number is required.", statusCode: 400);
            }

            if (request.CityId.HasValue &&
                !await _context.Cities.AnyAsync(city => city.Id == request.CityId.Value, cancellationToken))
            {
                return Result.Fail("City was not found.", statusCode: 404);
            }

            if (request.AreaId.HasValue &&
                !await _context.Areas.AnyAsync(area => area.Id == request.AreaId.Value, cancellationToken))
            {
                return Result.Fail("Area was not found.", statusCode: 404);
            }

            return Result.Ok();
        }

        private static string? GetRoleName(UserType userType)
        {
            return userType switch
            {
                UserType.Admin => SystemRoles.Admin,
                UserType.ProjectManager => SystemRoles.ProjectManager,
                UserType.BmuAdmin => SystemRoles.BmuAdmin,
                UserType.BmuStaff => SystemRoles.BmuStaff,
                UserType.Rider => SystemRoles.Rider,
                UserType.LabStaff => SystemRoles.LabStaff,
                _ => null
            };
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
