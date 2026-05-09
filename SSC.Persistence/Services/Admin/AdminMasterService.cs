using Microsoft.EntityFrameworkCore;
using SSC.Application.Features.Admin.Common.DTOs;
using SSC.Application.Features.Admin.Masters.DTOs;
using SSC.Application.Interfaces.Admin;
using SSC.Application.ResultPattern;
using SSC.Domain.Entities;
using SSC.Persistence.Context;
using BmuEntity = SSC.Domain.Entities.Bmu;
using LaboratoryEntity = SSC.Domain.Entities.Laboratory;

namespace SSC.Persistence.Services.Admin
{
    public sealed class AdminMasterService : IAdminMasterService
    {
        private readonly ApplicationDbContext _context;

        public AdminMasterService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<IReadOnlyList<CityDto>>> GetCitiesAsync(CancellationToken cancellationToken = default)
        {
            var cities = await _context.Cities
                .AsNoTracking()
                .OrderBy(city => city.Name)
                .Select(city => new CityDto
                {
                    Id = city.Id,
                    Name = city.Name,
                    Code = city.Code,
                    IsActive = city.IsActive
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<CityDto>>.Ok(cities);
        }

        public async Task<Result<CityDto>> SaveCityAsync(SaveCityRequest request, CancellationToken cancellationToken = default)
        {
            var nameExists = await _context.Cities.AnyAsync(
                city => city.Name == request.Name && (!request.Id.HasValue || city.Id != request.Id.Value),
                cancellationToken);

            if (nameExists)
            {
                return Result<CityDto>.Fail("City already exists.", statusCode: 409);
            }

            City? city;
            if (request.Id.HasValue)
            {
                city = await _context.Cities.FirstOrDefaultAsync(
                    item => item.Id == request.Id.Value,
                    cancellationToken);

                if (city is null)
                {
                    return Result<CityDto>.Fail("City was not found.", statusCode: 404);
                }
            }
            else
            {
                city = new City();
                _context.Cities.Add(city);
            }

            city.Name = request.Name.Trim();
            city.Code = NormalizeOptional(request.Code);
            city.IsActive = request.IsActive;

            await _context.SaveChangesAsync(cancellationToken);

            return Result<CityDto>.Ok(ToCityDto(city), "City saved successfully.");
        }

        public async Task<Result<IReadOnlyList<AreaDto>>> GetAreasAsync(CancellationToken cancellationToken = default)
        {
            var areas = await _context.Areas
                .AsNoTracking()
                .Include(area => area.City)
                .OrderBy(area => area.City.Name)
                .ThenBy(area => area.Name)
                .Select(area => new AreaDto
                {
                    Id = area.Id,
                    Name = area.Name,
                    Code = area.Code,
                    PostalCode = area.PostalCode,
                    CityId = area.CityId,
                    CityName = area.City.Name,
                    IsActive = area.IsActive
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<AreaDto>>.Ok(areas);
        }

        public async Task<Result<AreaDto>> SaveAreaAsync(SaveAreaRequest request, CancellationToken cancellationToken = default)
        {
            if (!await _context.Cities.AnyAsync(city => city.Id == request.CityId, cancellationToken))
            {
                return Result<AreaDto>.Fail("City was not found.", statusCode: 404);
            }

            var nameExists = await _context.Areas.AnyAsync(
                area => area.CityId == request.CityId &&
                        area.Name == request.Name &&
                        (!request.Id.HasValue || area.Id != request.Id.Value),
                cancellationToken);

            if (nameExists)
            {
                return Result<AreaDto>.Fail("Area already exists for this city.", statusCode: 409);
            }

            Area? area;
            if (request.Id.HasValue)
            {
                area = await _context.Areas.FirstOrDefaultAsync(
                    item => item.Id == request.Id.Value,
                    cancellationToken);

                if (area is null)
                {
                    return Result<AreaDto>.Fail("Area was not found.", statusCode: 404);
                }
            }
            else
            {
                area = new Area();
                _context.Areas.Add(area);
            }

            area.Name = request.Name.Trim();
            area.Code = NormalizeOptional(request.Code);
            area.PostalCode = NormalizeOptional(request.PostalCode);
            area.CityId = request.CityId;
            area.IsActive = request.IsActive;

            await _context.SaveChangesAsync(cancellationToken);

            var saved = await _context.Areas
                .AsNoTracking()
                .Include(item => item.City)
                .Where(item => item.Id == area.Id)
                .Select(item => new AreaDto
                {
                    Id = item.Id,
                    Name = item.Name,
                    Code = item.Code,
                    PostalCode = item.PostalCode,
                    CityId = item.CityId,
                    CityName = item.City.Name,
                    IsActive = item.IsActive
                })
                .FirstAsync(cancellationToken);

            return Result<AreaDto>.Ok(saved, "Area saved successfully.");
        }

        public async Task<Result<IReadOnlyList<BmuDto>>> GetBmusAsync(CancellationToken cancellationToken = default)
        {
            var bmus = await _context.Bmus
                .AsNoTracking()
                .Include(bmu => bmu.City)
                .Include(bmu => bmu.Area)
                .Include(bmu => bmu.ConnectedLaboratory)
                .OrderBy(bmu => bmu.Name)
                .Select(bmu => new BmuDto
                {
                    Id = bmu.Id,
                    Code = bmu.Code,
                    Name = bmu.Name,
                    Address = bmu.Address,
                    ContactPersonName = bmu.ContactPersonName,
                    ContactNumber = bmu.ContactNumber,
                    CityId = bmu.CityId,
                    CityName = bmu.City.Name,
                    AreaId = bmu.AreaId,
                    AreaName = bmu.Area == null ? null : bmu.Area.Name,
                    ConnectedLaboratoryId = bmu.ConnectedLaboratoryId,
                    ConnectedLaboratoryName = bmu.ConnectedLaboratory == null ? null : bmu.ConnectedLaboratory.Name,
                    IsActive = bmu.IsActive
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<BmuDto>>.Ok(bmus);
        }

        public async Task<Result<BmuDto>> SaveBmuAsync(SaveBmuRequest request, CancellationToken cancellationToken = default)
        {
            var relationCheck = await ValidateLocationAsync(
                request.CityId,
                request.AreaId,
                request.ConnectedLaboratoryId,
                cancellationToken);

            if (!relationCheck.Success)
            {
                return Result<BmuDto>.Fail(relationCheck.Message, relationCheck.Errors, relationCheck.StatusCode);
            }

            var duplicateCode = await _context.Bmus.AnyAsync(
                bmu => bmu.Code == request.Code && (!request.Id.HasValue || bmu.Id != request.Id.Value),
                cancellationToken);

            if (duplicateCode)
            {
                return Result<BmuDto>.Fail("BMU code already exists.", statusCode: 409);
            }

            BmuEntity? bmu;
            if (request.Id.HasValue)
            {
                bmu = await _context.Bmus.FirstOrDefaultAsync(
                    item => item.Id == request.Id.Value,
                    cancellationToken);

                if (bmu is null)
                {
                    return Result<BmuDto>.Fail("BMU was not found.", statusCode: 404);
                }
            }
            else
            {
                bmu = new BmuEntity();
                _context.Bmus.Add(bmu);
            }

            bmu.Code = request.Code.Trim();
            bmu.Name = request.Name.Trim();
            bmu.Address = request.Address.Trim();
            bmu.ContactPersonName = NormalizeOptional(request.ContactPersonName);
            bmu.ContactNumber = NormalizeOptional(request.ContactNumber);
            bmu.CityId = request.CityId;
            bmu.AreaId = request.AreaId;
            bmu.ConnectedLaboratoryId = request.ConnectedLaboratoryId;
            bmu.IsActive = request.IsActive;

            await _context.SaveChangesAsync(cancellationToken);

            var saved = await _context.Bmus
                .AsNoTracking()
                .Include(item => item.City)
                .Include(item => item.Area)
                .Include(item => item.ConnectedLaboratory)
                .Where(item => item.Id == bmu.Id)
                .Select(item => new BmuDto
                {
                    Id = item.Id,
                    Code = item.Code,
                    Name = item.Name,
                    Address = item.Address,
                    ContactPersonName = item.ContactPersonName,
                    ContactNumber = item.ContactNumber,
                    CityId = item.CityId,
                    CityName = item.City.Name,
                    AreaId = item.AreaId,
                    AreaName = item.Area == null ? null : item.Area.Name,
                    ConnectedLaboratoryId = item.ConnectedLaboratoryId,
                    ConnectedLaboratoryName = item.ConnectedLaboratory == null ? null : item.ConnectedLaboratory.Name,
                    IsActive = item.IsActive
                })
                .FirstAsync(cancellationToken);

            return Result<BmuDto>.Ok(saved, "BMU saved successfully.");
        }

        public async Task<Result<IReadOnlyList<LaboratoryDto>>> GetLaboratoriesAsync(CancellationToken cancellationToken = default)
        {
            var laboratories = await _context.Laboratories
                .AsNoTracking()
                .Include(lab => lab.City)
                .Include(lab => lab.Area)
                .OrderBy(lab => lab.Name)
                .Select(lab => new LaboratoryDto
                {
                    Id = lab.Id,
                    Code = lab.Code,
                    Name = lab.Name,
                    Address = lab.Address,
                    ContactPersonName = lab.ContactPersonName,
                    ContactNumber = lab.ContactNumber,
                    CityId = lab.CityId,
                    CityName = lab.City.Name,
                    AreaId = lab.AreaId,
                    AreaName = lab.Area == null ? null : lab.Area.Name,
                    IsActive = lab.IsActive
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<LaboratoryDto>>.Ok(laboratories);
        }

        public async Task<Result<LaboratoryDto>> SaveLaboratoryAsync(SaveLaboratoryRequest request, CancellationToken cancellationToken = default)
        {
            var relationCheck = await ValidateLocationAsync(
                request.CityId,
                request.AreaId,
                laboratoryId: null,
                cancellationToken);

            if (!relationCheck.Success)
            {
                return Result<LaboratoryDto>.Fail(relationCheck.Message, relationCheck.Errors, relationCheck.StatusCode);
            }

            var duplicateCode = await _context.Laboratories.AnyAsync(
                lab => lab.Code == request.Code && (!request.Id.HasValue || lab.Id != request.Id.Value),
                cancellationToken);

            if (duplicateCode)
            {
                return Result<LaboratoryDto>.Fail("Laboratory code already exists.", statusCode: 409);
            }

            LaboratoryEntity? laboratory;
            if (request.Id.HasValue)
            {
                laboratory = await _context.Laboratories.FirstOrDefaultAsync(
                    item => item.Id == request.Id.Value,
                    cancellationToken);

                if (laboratory is null)
                {
                    return Result<LaboratoryDto>.Fail("Laboratory was not found.", statusCode: 404);
                }
            }
            else
            {
                laboratory = new LaboratoryEntity();
                _context.Laboratories.Add(laboratory);
            }

            laboratory.Code = request.Code.Trim();
            laboratory.Name = request.Name.Trim();
            laboratory.Address = request.Address.Trim();
            laboratory.ContactPersonName = NormalizeOptional(request.ContactPersonName);
            laboratory.ContactNumber = NormalizeOptional(request.ContactNumber);
            laboratory.CityId = request.CityId;
            laboratory.AreaId = request.AreaId;
            laboratory.IsActive = request.IsActive;

            await _context.SaveChangesAsync(cancellationToken);

            var saved = await _context.Laboratories
                .AsNoTracking()
                .Include(item => item.City)
                .Include(item => item.Area)
                .Where(item => item.Id == laboratory.Id)
                .Select(item => new LaboratoryDto
                {
                    Id = item.Id,
                    Code = item.Code,
                    Name = item.Name,
                    Address = item.Address,
                    ContactPersonName = item.ContactPersonName,
                    ContactNumber = item.ContactNumber,
                    CityId = item.CityId,
                    CityName = item.City.Name,
                    AreaId = item.AreaId,
                    AreaName = item.Area == null ? null : item.Area.Name,
                    IsActive = item.IsActive
                })
                .FirstAsync(cancellationToken);

            return Result<LaboratoryDto>.Ok(saved, "Laboratory saved successfully.");
        }

        public async Task<Result<AdminLookupDataDto>> GetLookupsAsync(CancellationToken cancellationToken = default)
        {
            var cities = await _context.Cities
                .AsNoTracking()
                .Where(city => city.IsActive && !city.IsDeleted)
                .OrderBy(city => city.Name)
                .Select(city => new LookupDto { Id = city.Id, Name = city.Name })
                .ToListAsync(cancellationToken);

            var areas = await _context.Areas
                .AsNoTracking()
                .Where(area => area.IsActive && !area.IsDeleted)
                .OrderBy(area => area.Name)
                .Select(area => new LookupDto { Id = area.Id, Name = area.Name })
                .ToListAsync(cancellationToken);

            var bmus = await _context.Bmus
                .AsNoTracking()
                .Where(bmu => bmu.IsActive && !bmu.IsDeleted)
                .OrderBy(bmu => bmu.Name)
                .Select(bmu => new LookupDto { Id = bmu.Id, Name = bmu.Name })
                .ToListAsync(cancellationToken);

            var laboratories = await _context.Laboratories
                .AsNoTracking()
                .Where(lab => lab.IsActive && !lab.IsDeleted)
                .OrderBy(lab => lab.Name)
                .Select(lab => new LookupDto { Id = lab.Id, Name = lab.Name })
                .ToListAsync(cancellationToken);

            return Result<AdminLookupDataDto>.Ok(new AdminLookupDataDto
            {
                Cities = cities,
                Areas = areas,
                Bmus = bmus,
                Laboratories = laboratories
            });
        }

        private async Task<Result> ValidateLocationAsync(
            Guid cityId,
            Guid? areaId,
            Guid? laboratoryId,
            CancellationToken cancellationToken)
        {
            if (!await _context.Cities.AnyAsync(city => city.Id == cityId, cancellationToken))
            {
                return Result.Fail("City was not found.", statusCode: 404);
            }

            if (areaId.HasValue &&
                !await _context.Areas.AnyAsync(area => area.Id == areaId.Value && area.CityId == cityId, cancellationToken))
            {
                return Result.Fail("Area was not found for the selected city.", statusCode: 404);
            }

            if (laboratoryId.HasValue &&
                !await _context.Laboratories.AnyAsync(lab => lab.Id == laboratoryId.Value, cancellationToken))
            {
                return Result.Fail("Connected laboratory was not found.", statusCode: 404);
            }

            return Result.Ok();
        }

        private static CityDto ToCityDto(City city)
        {
            return new CityDto
            {
                Id = city.Id,
                Name = city.Name,
                Code = city.Code,
                IsActive = city.IsActive
            };
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
