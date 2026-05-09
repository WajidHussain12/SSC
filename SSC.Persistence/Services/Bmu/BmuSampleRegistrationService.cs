using Microsoft.EntityFrameworkCore;
using SSC.Application.Features.Bmu.SampleRegistration.DTOs;
using SSC.Application.Interfaces.Bmu;
using SSC.Application.ResultPattern;
using SSC.Domain.Entities;
using SSC.Domain.Enums;
using SSC.Persistence.Context;

namespace SSC.Persistence.Services.Bmu
{
    public sealed class BmuSampleRegistrationService : IBmuSampleRegistrationService
    {
        private static readonly IReadOnlyDictionary<string, string> SupportedTestTypes =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["HIV"] = "HIV",
                ["HEP"] = "HEP",
                ["TB"] = "TB"
            };

        private readonly ApplicationDbContext _context;

        public BmuSampleRegistrationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<SampleBarcodeDto>> ValidateBarcodeScanAsync(
            Guid currentUserId,
            BarcodeScanValidationRequest request,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveBmuScopeAsync(currentUserId, cancellationToken);
            if (!scope.Success)
            {
                return Result<SampleBarcodeDto>.Fail(scope.Message, scope.Errors, scope.StatusCode);
            }

            var barcode = request.BarcodeValue.Trim();
            var cn = request.CNNumber.Trim();

            var duplicate = await _context.SampleBarcodes.AnyAsync(
                item => item.BarcodeValue == barcode || item.CNNumber == cn,
                cancellationToken);

            if (duplicate)
            {
                return Result<SampleBarcodeDto>.Fail("Barcode or CN number is already registered.", statusCode: 409);
            }

            return Result<SampleBarcodeDto>.Ok(new SampleBarcodeDto
            {
                BarcodeValue = barcode,
                CNNumber = cn,
                BarcodeStatus = BarcodeStatus.Available,
                CurrentSampleStatus = SampleStatus.Registered
            });
        }

        public async Task<Result<SampleRegistrationDto>> CreateRegistrationAsync(
            Guid currentUserId,
            CreateSampleRegistrationRequest request,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveBmuScopeAsync(currentUserId, cancellationToken);
            if (!scope.Success || !scope.BmuId.HasValue)
            {
                return Result<SampleRegistrationDto>.Fail(scope.Message, scope.Errors, scope.StatusCode);
            }

            var barcodes = request.Barcodes
                .Select(item => new BarcodeScanRequest
                {
                    BarcodeValue = item.BarcodeValue.Trim(),
                    CNNumber = item.CNNumber.Trim(),
                    ScanSource = item.ScanSource
                })
                .ToList();

            var duplicateInDatabase = await _context.SampleBarcodes.AnyAsync(
                item => barcodes.Select(x => x.BarcodeValue).Contains(item.BarcodeValue) ||
                        barcodes.Select(x => x.CNNumber).Contains(item.CNNumber),
                cancellationToken);

            if (duplicateInDatabase)
            {
                return Result<SampleRegistrationDto>.Fail("One or more Barcode/CN values are already registered.", statusCode: 409);
            }

            var now = DateTimeOffset.UtcNow;
            var testCode = request.TestTypeCode.Trim().ToUpperInvariant();
            if (!SupportedTestTypes.ContainsKey(testCode))
            {
                return Result<SampleRegistrationDto>.Fail("Test Type must be HIV, HEP, or TB.", statusCode: 400);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var patient = new Patient
            {
                FullName = request.PatientName.Trim(),
                ContactNumber = request.PatientMobileNumber.Trim(),
                RegisteredAt = now,
                RegisteredByUserId = currentUserId,
                ExternalReference = GenerateReference("PAT")
            };

            _context.Patients.Add(patient);

            var ticket = new SampleTicket
            {
                TicketNumber = GenerateReference("SRT"),
                Patient = patient,
                BmuId = scope.BmuId.Value,
                LaboratoryId = scope.ConnectedLaboratoryId,
                BmuUserId = currentUserId,
                RegistrationTime = now,
                Status = SampleStatus.PendingPickup,
                CollectionStatus = SampleCollectionStatus.Confirmed
            };

            _context.SampleTickets.Add(ticket);

            var medicalTest = await GetOrCreateMedicalTestAsync(testCode, cancellationToken);
            _context.PatientTests.Add(new PatientTest
            {
                Patient = patient,
                SampleTicket = ticket,
                MedicalTest = medicalTest,
                ReportStatus = LabReportStatus.Pending,
                IsReportRequired = true
            });

            _context.SampleCollectionConfirmations.Add(new SampleCollectionConfirmation
            {
                SampleTicket = ticket,
                ConfirmedByUserId = currentUserId,
                ConfirmedAt = now,
                Status = SampleCollectionStatus.Confirmed,
                Remarks = "BMU patient registration with pre-generated Barcode/CN stickers."
            });

            _context.SampleStatusHistories.Add(new SampleStatusHistory
            {
                SampleTicket = ticket,
                OldStatus = null,
                NewStatus = SampleStatus.PendingPickup,
                ChangedByUserId = currentUserId,
                ChangedAt = now,
                Remarks = "Patient registered by BMU staff."
            });

            for (var index = 0; index < barcodes.Count; index++)
            {
                var bottle = new SampleBottle
                {
                    SampleTicket = ticket,
                    BottleNumber = index + 1,
                    CollectionStatus = SampleCollectionStatus.Confirmed
                };

                var barcode = new SampleBarcode
                {
                    SampleTicket = ticket,
                    Patient = patient,
                    SampleBottle = bottle,
                    BarcodeValue = barcodes[index].BarcodeValue,
                    CNNumber = barcodes[index].CNNumber,
                    BarcodeStatus = BarcodeStatus.AssignedToPatient,
                    CurrentSampleStatus = SampleStatus.PendingPickup,
                    IsUsed = true,
                    UsedByBmuUserId = currentUserId,
                    UsedAt = now
                };

                _context.SampleBottles.Add(bottle);
                _context.SampleBarcodes.Add(barcode);
                _context.SampleBarcodeScanHistories.Add(new SampleBarcodeScanHistory
                {
                    SampleBarcode = barcode,
                    SampleTicket = ticket,
                    BarcodeValue = barcode.BarcodeValue,
                    CNNumber = barcode.CNNumber,
                    ScanStage = SampleScanStage.BmuRegistration,
                    ScanSource = barcodes[index].ScanSource,
                    ScanResult = ScanResult.Success,
                    ScannedByUserId = currentUserId,
                    BmuId = scope.BmuId.Value,
                    ScannedAt = now,
                    Remarks = "Barcode/CN scanned during BMU patient registration."
                });
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return await GetRegistrationDetailsAsync(currentUserId, ticket.Id, cancellationToken);
        }

        public Task<Result<IReadOnlyList<TestTypeDto>>> GetTestTypesAsync(
            CancellationToken cancellationToken = default)
        {
            IReadOnlyList<TestTypeDto> result = SupportedTestTypes
                .Select(item => new TestTypeDto
                {
                    Code = item.Key,
                    Name = item.Value
                })
                .OrderBy(item => item.Code)
                .ToList();

            return Task.FromResult(Result<IReadOnlyList<TestTypeDto>>.Ok(result));
        }

        public async Task<Result<IReadOnlyList<SampleRegistrationDto>>> GetTodayRegistrationsAsync(
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveBmuScopeAsync(currentUserId, cancellationToken, allowAdmin: true);
            if (!scope.Success)
            {
                return Result<IReadOnlyList<SampleRegistrationDto>>.Fail(scope.Message, scope.Errors, scope.StatusCode);
            }

            var (start, end) = GetPakistanDateWindowUtc();
            var query = _context.SampleTickets
                .AsNoTracking()
                .Include(ticket => ticket.Patient)
                .Include(ticket => ticket.PatientTests)
                    .ThenInclude(patientTest => patientTest.MedicalTest)
                .Include(ticket => ticket.Bmu)
                .Include(ticket => ticket.SampleBarcodes)
                .Where(ticket => ticket.RegistrationTime >= start && ticket.RegistrationTime < end);

            if (scope.BmuId.HasValue)
            {
                query = query.Where(ticket => ticket.BmuId == scope.BmuId.Value);
            }

            var registrations = await query
                .OrderByDescending(ticket => ticket.RegistrationTime)
                .Select(ticket => ToDto(ticket))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<SampleRegistrationDto>>.Ok(registrations);
        }

        public async Task<Result<SampleRegistrationDto>> GetRegistrationDetailsAsync(
            Guid currentUserId,
            Guid sampleTicketId,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveBmuScopeAsync(currentUserId, cancellationToken, allowAdmin: true);
            if (!scope.Success)
            {
                return Result<SampleRegistrationDto>.Fail(scope.Message, scope.Errors, scope.StatusCode);
            }

            var query = _context.SampleTickets
                .AsNoTracking()
                .Include(ticket => ticket.Patient)
                .Include(ticket => ticket.PatientTests)
                    .ThenInclude(patientTest => patientTest.MedicalTest)
                .Include(ticket => ticket.Bmu)
                .Include(ticket => ticket.SampleBarcodes)
                .Where(ticket => ticket.Id == sampleTicketId);

            if (scope.BmuId.HasValue)
            {
                query = query.Where(ticket => ticket.BmuId == scope.BmuId.Value);
            }

            var ticket = await query.FirstOrDefaultAsync(cancellationToken);
            if (ticket is null)
            {
                return Result<SampleRegistrationDto>.Fail("Sample registration was not found.", statusCode: 404);
            }

            return Result<SampleRegistrationDto>.Ok(ToDto(ticket));
        }

        private async Task<BmuScopeResult> ResolveBmuScopeAsync(
            Guid currentUserId,
            CancellationToken cancellationToken,
            bool allowAdmin = false)
        {
            var profile = await _context.UserProfiles
                .AsNoTracking()
                .Include(item => item.Bmu)
                .FirstOrDefaultAsync(
                    item => item.UserId == currentUserId && item.IsActive && !item.IsDeleted,
                    cancellationToken);

            if (profile is null)
            {
                return BmuScopeResult.Fail("Active user profile was not found.", 403);
            }

            if (allowAdmin && profile.UserType == UserType.Admin)
            {
                return BmuScopeResult.Ok(null, null);
            }

            if (profile.UserType is not (UserType.BmuStaff or UserType.BmuAdmin))
            {
                return BmuScopeResult.Fail("Only BMU users can access this operation.", 403);
            }

            if (!profile.BmuId.HasValue)
            {
                return BmuScopeResult.Fail("User is not assigned to a BMU.", 403);
            }

            return BmuScopeResult.Ok(profile.BmuId, profile.Bmu?.ConnectedLaboratoryId);
        }

        private static SampleRegistrationDto ToDto(SampleTicket ticket)
        {
            return new SampleRegistrationDto
            {
                SampleTicketId = ticket.Id,
                TicketNumber = ticket.TicketNumber,
                PatientId = ticket.PatientId,
                PatientName = ticket.Patient.FullName,
                PatientMobileNumber = ticket.Patient.ContactNumber,
                TestTypeCode = ticket.PatientTests
                    .Select(item => item.MedicalTest.Code)
                    .FirstOrDefault() ?? string.Empty,
                TestTypeName = ticket.PatientTests
                    .Select(item => item.MedicalTest.Name)
                    .FirstOrDefault() ?? string.Empty,
                BmuId = ticket.BmuId,
                BmuName = ticket.Bmu.Name,
                RegistrationTime = ticket.RegistrationTime,
                Status = ticket.Status,
                BarcodeCount = ticket.SampleBarcodes.Count,
                Barcodes = ticket.SampleBarcodes
                    .OrderBy(item => item.CNNumber)
                    .Select(item => new SampleBarcodeDto
                    {
                        Id = item.Id,
                        BarcodeValue = item.BarcodeValue,
                        CNNumber = item.CNNumber,
                        BarcodeStatus = item.BarcodeStatus,
                        CurrentSampleStatus = item.CurrentSampleStatus
                    })
                    .ToList()
            };
        }

        private async Task<MedicalTest> GetOrCreateMedicalTestAsync(
            string testCode,
            CancellationToken cancellationToken)
        {
            var medicalTest = await _context.MedicalTests
                .FirstOrDefaultAsync(item => item.Code == testCode && !item.IsDeleted, cancellationToken);

            if (medicalTest is not null)
            {
                return medicalTest;
            }

            medicalTest = new MedicalTest
            {
                Code = testCode,
                Name = SupportedTestTypes[testCode],
                Description = "BRD V.02 required test type.",
                DefaultBottleQuantity = 1
            };

            _context.MedicalTests.Add(medicalTest);
            return medicalTest;
        }

        private static (DateTimeOffset Start, DateTimeOffset End) GetPakistanDateWindowUtc()
        {
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time");
            var localNow = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, timeZone);
            var localStart = new DateTimeOffset(localNow.Date, localNow.Offset);
            return (localStart.ToUniversalTime(), localStart.AddDays(1).ToUniversalTime());
        }

        private static string GenerateReference(string prefix)
        {
            return $"{prefix}-{DateTimeOffset.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}"[..(prefix.Length + 1 + 17 + 1 + 8)];
        }

        private sealed class BmuScopeResult : Result
        {
            public Guid? BmuId { get; init; }
            public Guid? ConnectedLaboratoryId { get; init; }

            public static BmuScopeResult Ok(Guid? bmuId, Guid? connectedLaboratoryId)
            {
                return new BmuScopeResult
                {
                    Success = true,
                    StatusCode = 200,
                    BmuId = bmuId,
                    ConnectedLaboratoryId = connectedLaboratoryId
                };
            }

            public static BmuScopeResult Fail(string message, int statusCode)
            {
                return new BmuScopeResult
                {
                    Success = false,
                    Message = message,
                    StatusCode = statusCode
                };
            }
        }
    }
}
