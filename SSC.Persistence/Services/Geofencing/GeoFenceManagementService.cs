using Microsoft.EntityFrameworkCore;
using SSC.Application.Features.Geofencing.DTOs;
using SSC.Application.Interfaces.Geofencing;
using SSC.Application.ResultPattern;
using SSC.Domain.Entities;
using SSC.Domain.Enums;
using SSC.Persistence.Context;

namespace SSC.Persistence.Services.Geofencing
{
    public sealed class GeoFenceManagementService : IGeoFenceManagementService
    {
        private readonly ApplicationDbContext _context;

        public GeoFenceManagementService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<IReadOnlyList<GeoFenceLocationDto>>> GetLocationsAsync(
            Guid currentUserId,
            GeoFenceFilterDto filter,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, cancellationToken);
            if (!scope.Success)
            {
                return Result<IReadOnlyList<GeoFenceLocationDto>>.Fail(scope.Message, scope.Errors, scope.StatusCode);
            }

            var query = ApplyScope(_context.GeoFenceLocations.AsNoTracking(), scope);
            if (filter.EntityType.HasValue) query = query.Where(item => item.EntityType == filter.EntityType.Value);
            if (filter.EntityId.HasValue) query = query.Where(item => item.EntityId == filter.EntityId.Value);
            if (filter.IsActive.HasValue) query = query.Where(item => item.IsActive == filter.IsActive.Value);

            var locations = await query
                .OrderBy(item => item.EntityType)
                .ThenBy(item => item.Name)
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<GeoFenceLocationDto>>.Ok(locations.Select(ToDto).ToList());
        }

        public async Task<Result<GeoFenceLocationDto>> GetLocationAsync(
            Guid currentUserId,
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, cancellationToken);
            if (!scope.Success)
            {
                return Result<GeoFenceLocationDto>.Fail(scope.Message, scope.Errors, scope.StatusCode);
            }

            var location = await ApplyScope(_context.GeoFenceLocations.AsNoTracking(), scope)
                .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

            return location is null
                ? Result<GeoFenceLocationDto>.Fail("Geofence location was not found.", statusCode: 404)
                : Result<GeoFenceLocationDto>.Ok(ToDto(location));
        }

        public async Task<Result<GeoFenceLocationDto>> CreateLocationAsync(
            Guid currentUserId,
            SaveGeoFenceLocationRequest request,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, cancellationToken);
            if (!CanManage(scope))
            {
                return Result<GeoFenceLocationDto>.Fail("You are not allowed to manage geofence locations.", statusCode: 403);
            }

            var validation = Validate(request);
            if (!validation.Success)
            {
                return Result<GeoFenceLocationDto>.Fail(validation.Message, validation.Errors, validation.StatusCode);
            }

            if (request.IsActive)
            {
                await DeactivateExistingAsync(request.EntityType, request.EntityId, cancellationToken);
            }

            var location = new GeoFenceLocation
            {
                EntityType = request.EntityType,
                EntityId = request.EntityId,
                Name = request.Name.Trim(),
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                RadiusMeters = request.RadiusMeters,
                IsActive = request.IsActive
            };

            _context.GeoFenceLocations.Add(location);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<GeoFenceLocationDto>.Ok(ToDto(location), "Geofence location created.");
        }

        public async Task<Result<GeoFenceLocationDto>> UpdateLocationAsync(
            Guid currentUserId,
            Guid id,
            SaveGeoFenceLocationRequest request,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, cancellationToken);
            if (!CanManage(scope))
            {
                return Result<GeoFenceLocationDto>.Fail("You are not allowed to manage geofence locations.", statusCode: 403);
            }

            var validation = Validate(request);
            if (!validation.Success)
            {
                return Result<GeoFenceLocationDto>.Fail(validation.Message, validation.Errors, validation.StatusCode);
            }

            var location = await _context.GeoFenceLocations.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
            if (location is null)
            {
                return Result<GeoFenceLocationDto>.Fail("Geofence location was not found.", statusCode: 404);
            }

            if (request.IsActive)
            {
                await DeactivateExistingAsync(request.EntityType, request.EntityId, cancellationToken, excludeId: id);
            }

            location.EntityType = request.EntityType;
            location.EntityId = request.EntityId;
            location.Name = request.Name.Trim();
            location.Latitude = request.Latitude;
            location.Longitude = request.Longitude;
            location.RadiusMeters = request.RadiusMeters;
            location.IsActive = request.IsActive;

            await _context.SaveChangesAsync(cancellationToken);
            return Result<GeoFenceLocationDto>.Ok(ToDto(location), "Geofence location updated.");
        }

        public async Task<Result<GeoFenceLocationDto>> SetActiveAsync(
            Guid currentUserId,
            Guid id,
            bool isActive,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, cancellationToken);
            if (!CanManage(scope))
            {
                return Result<GeoFenceLocationDto>.Fail("You are not allowed to manage geofence locations.", statusCode: 403);
            }

            var location = await _context.GeoFenceLocations.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
            if (location is null)
            {
                return Result<GeoFenceLocationDto>.Fail("Geofence location was not found.", statusCode: 404);
            }

            if (isActive)
            {
                await DeactivateExistingAsync(location.EntityType, location.EntityId, cancellationToken, excludeId: id);
            }

            location.IsActive = isActive;
            await _context.SaveChangesAsync(cancellationToken);
            return Result<GeoFenceLocationDto>.Ok(ToDto(location), isActive ? "Geofence activated." : "Geofence deactivated.");
        }

        private async Task DeactivateExistingAsync(
            GeoFenceEntityType entityType,
            Guid entityId,
            CancellationToken cancellationToken,
            Guid? excludeId = null)
        {
            var active = await _context.GeoFenceLocations
                .Where(item => item.EntityType == entityType &&
                               item.EntityId == entityId &&
                               item.IsActive &&
                               (!excludeId.HasValue || item.Id != excludeId.Value))
                .ToListAsync(cancellationToken);
            foreach (var location in active)
            {
                location.IsActive = false;
            }
        }

        private static Result Validate(SaveGeoFenceLocationRequest request)
        {
            if (request.EntityId == Guid.Empty) return Result.Fail("Target entity is required.", statusCode: 400);
            if (string.IsNullOrWhiteSpace(request.Name)) return Result.Fail("Geofence name is required.", statusCode: 400);
            if (request.Latitude is < -90 or > 90) return Result.Fail("Latitude must be between -90 and 90.", statusCode: 400);
            if (request.Longitude is < -180 or > 180) return Result.Fail("Longitude must be between -180 and 180.", statusCode: 400);
            if (request.RadiusMeters <= 0) return Result.Fail("Radius must be greater than zero.", statusCode: 400);
            return Result.Ok();
        }

        private IQueryable<GeoFenceLocation> ApplyScope(IQueryable<GeoFenceLocation> query, ScopeResult scope)
        {
            if (scope.UserType is UserType.Admin or UserType.ProjectManager)
            {
                return query;
            }

            if (scope.UserType is UserType.BmuAdmin or UserType.BmuStaff && scope.BmuId.HasValue)
            {
                return query.Where(item => item.EntityType == GeoFenceEntityType.Bmu && item.EntityId == scope.BmuId.Value);
            }

            if (scope.UserType == UserType.LabStaff && scope.LaboratoryId.HasValue)
            {
                return query.Where(item => item.EntityType == GeoFenceEntityType.Lab && item.EntityId == scope.LaboratoryId.Value);
            }

            return query.Where(_ => false);
        }

        private static bool CanManage(ScopeResult scope) => scope.Success && scope.UserType == UserType.Admin;

        private async Task<ScopeResult> ResolveScopeAsync(Guid currentUserId, CancellationToken cancellationToken)
        {
            var profile = await _context.UserProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.UserId == currentUserId && item.IsActive && !item.IsDeleted, cancellationToken);

            return profile is null
                ? ScopeResult.Fail("Active user profile was not found.", 403)
                : ScopeResult.Ok(profile.UserType, profile.BmuId, profile.LaboratoryId);
        }

        private static GeoFenceLocationDto ToDto(GeoFenceLocation location) =>
            new()
            {
                Id = location.Id,
                EntityType = location.EntityType,
                EntityId = location.EntityId,
                Name = location.Name,
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                RadiusMeters = location.RadiusMeters,
                IsActive = location.IsActive
            };

        private sealed class ScopeResult : Result
        {
            public UserType UserType { get; init; }
            public Guid? BmuId { get; init; }
            public Guid? LaboratoryId { get; init; }

            public static ScopeResult Ok(UserType userType, Guid? bmuId, Guid? laboratoryId)
            {
                return new ScopeResult
                {
                    Success = true,
                    StatusCode = 200,
                    UserType = userType,
                    BmuId = bmuId,
                    LaboratoryId = laboratoryId
                };
            }

            public static ScopeResult Fail(string message, int statusCode)
            {
                return new ScopeResult
                {
                    Success = false,
                    StatusCode = statusCode,
                    Message = message
                };
            }
        }
    }
}
