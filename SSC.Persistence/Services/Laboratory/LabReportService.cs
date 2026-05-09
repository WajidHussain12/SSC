using Microsoft.EntityFrameworkCore;
using SSC.Application.Features.Laboratory.Reports.DTOs;
using SSC.Application.Interfaces.Files;
using SSC.Application.Interfaces.Laboratory;
using SSC.Application.Interfaces.Notifications;
using SSC.Application.Interfaces.Realtime;
using SSC.Application.ResultPattern;
using SSC.Application.Features.Realtime;
using SSC.Domain.Entities;
using SSC.Domain.Enums;
using SSC.Persistence.Context;

namespace SSC.Persistence.Services.Laboratory
{
    public sealed class LabReportService : ILabReportService
    {
        private readonly ApplicationDbContext _context;
        private readonly IReportFileService _reportFileService;
        private readonly INotificationService _notificationService;
        private readonly IRealtimeEventPublisher _realtimeEventPublisher;

        public LabReportService(
            ApplicationDbContext context,
            IReportFileService reportFileService,
            INotificationService notificationService,
            IRealtimeEventPublisher realtimeEventPublisher)
        {
            _context = context;
            _reportFileService = reportFileService;
            _notificationService = notificationService;
            _realtimeEventPublisher = realtimeEventPublisher;
        }

        public async Task<Result<IReadOnlyList<LabReportWorklistItemDto>>> GetWorklistAsync(
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, mutation: false, cancellationToken);
            if (!scope.Success)
            {
                return Result<IReadOnlyList<LabReportWorklistItemDto>>.Fail(scope.Message, scope.Errors, scope.StatusCode);
            }

            var receivedItems = await ReceivedItemQuery(asTracking: false)
                .Where(item => item.Condition == LabSampleCondition.Received)
                .Where(item => !scope.LaboratoryId.HasValue ||
                               item.LaboratorySampleReceiving.LaboratoryId == scope.LaboratoryId.Value)
                .OrderByDescending(item => item.ReceivedAt ?? item.LaboratorySampleReceiving.ReceivedAt)
                .ToListAsync(cancellationToken);

            var ticketIds = receivedItems
                .Select(item => item.SampleTicketId)
                .Distinct()
                .ToArray();

            var reports = await _context.LabReports
                .AsNoTracking()
                .Include(report => report.Uploads)
                .Where(report => ticketIds.Contains(report.SampleTicketId))
                .ToDictionaryAsync(report => report.SampleTicketId, cancellationToken);

            var worklist = receivedItems
                .Select(item =>
                {
                    reports.TryGetValue(item.SampleTicketId, out var report);

                    return new LabReportWorklistItemDto
                    {
                        SampleTicketId = item.SampleTicketId,
                        SampleBarcodeId = item.SampleBarcodeId,
                        LabReportId = report?.Id,
                        PatientName = item.SampleTicket.Patient.FullName,
                        PatientMobileNumber = item.SampleTicket.Patient.ContactNumber,
                        TicketNumber = item.SampleTicket.TicketNumber,
                        BarcodeValue = item.SampleBarcode.BarcodeValue,
                        CNNumber = item.SampleBarcode.CNNumber,
                        LabCondition = item.Condition,
                        LabReceivedAt = item.ReceivedAt,
                        ReportStatus = report?.Status ?? LabReportStatus.Pending,
                        HasUpload = report?.Uploads.Any() == true,
                        IsFinalized = report?.IsFinalized == true
                    };
                })
                .ToList();

            return Result<IReadOnlyList<LabReportWorklistItemDto>>.Ok(worklist);
        }

        public async Task<Result<LabReportDetailsDto>> GetDetailsAsync(
            Guid currentUserId,
            Guid labReportId,
            CancellationToken cancellationToken = default)
        {
            var loaded = await LoadAuthorizedReportAsync(
                currentUserId,
                labReportId,
                mutation: false,
                asTracking: false,
                cancellationToken);

            if (!loaded.Success || loaded.Report is null)
            {
                return Result<LabReportDetailsDto>.Fail(loaded.Message, loaded.Errors, loaded.StatusCode);
            }

            return Result<LabReportDetailsDto>.Ok(await ToDetailsDtoAsync(loaded.Report, cancellationToken));
        }

        public async Task<Result<LabReportDetailsDto>> MarkReadyAsync(
            Guid currentUserId,
            MarkLabReportReadyRequest request,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, mutation: true, cancellationToken);
            if (!scope.Success)
            {
                return Result<LabReportDetailsDto>.Fail(scope.Message, scope.Errors, scope.StatusCode);
            }

            var receivedItem = await ReceivedItemQuery(asTracking: true)
                .FirstOrDefaultAsync(
                    item => item.SampleTicketId == request.SampleTicketId &&
                            (!request.SampleBarcodeId.HasValue || item.SampleBarcodeId == request.SampleBarcodeId.Value) &&
                            item.Condition == LabSampleCondition.Received,
                    cancellationToken);

            if (receivedItem is null)
            {
                return Result<LabReportDetailsDto>.Fail("Sample must be received by the lab before marking report ready.", statusCode: 400);
            }

            if (scope.LaboratoryId.HasValue &&
                receivedItem.LaboratorySampleReceiving.LaboratoryId != scope.LaboratoryId.Value)
            {
                return Result<LabReportDetailsDto>.Fail("You cannot manage reports for another laboratory.", statusCode: 403);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            var now = DateTimeOffset.UtcNow;
            var report = await ReportQuery(asTracking: true)
                .FirstOrDefaultAsync(
                    item => item.SampleTicketId == receivedItem.SampleTicketId,
                    cancellationToken);

            if (report?.IsFinalized == true)
            {
                return Result<LabReportDetailsDto>.Fail("Finalized reports cannot be changed by Lab Staff.", statusCode: 409);
            }

            var oldStatus = report?.Status;
            if (report is null)
            {
                report = new LabReport
                {
                    ReportNumber = GenerateReference("RPT"),
                    PatientId = receivedItem.SampleTicket.PatientId,
                    Patient = receivedItem.SampleTicket.Patient,
                    SampleTicketId = receivedItem.SampleTicketId,
                    SampleTicket = receivedItem.SampleTicket,
                    SampleBarcodeId = receivedItem.SampleBarcodeId,
                    SampleBarcode = receivedItem.SampleBarcode,
                    LaboratoryId = receivedItem.LaboratorySampleReceiving.LaboratoryId,
                    Laboratory = receivedItem.LaboratorySampleReceiving.Laboratory,
                    Status = LabReportStatus.Ready,
                    MarkedReadyByUserId = currentUserId,
                    MarkedReadyAt = now
                };

                _context.LabReports.Add(report);
            }
            else
            {
                report.Status = LabReportStatus.Ready;
                report.MarkedReadyByUserId = currentUserId;
                report.MarkedReadyAt = now;
            }

            AddReportStatusHistory(
                report,
                oldStatus,
                LabReportStatus.Ready,
                currentUserId,
                now,
                NormalizeOptional(request.Remarks) ?? "Report marked ready.");

            ApplySampleStatus(
                receivedItem.SampleTicket,
                report.SampleBarcodeId,
                SampleStatus.ReportReady,
                currentUserId,
                now,
                "Lab report marked ready.");

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return await GetDetailsAsync(currentUserId, report.Id, cancellationToken);
        }

        public async Task<Result<LabReportDetailsDto>> UploadAsync(
            Guid currentUserId,
            UploadLabReportFileRequest request,
            CancellationToken cancellationToken = default)
        {
            var loaded = await LoadAuthorizedReportAsync(
                currentUserId,
                request.LabReportId,
                mutation: true,
                asTracking: true,
                cancellationToken);

            if (!loaded.Success || loaded.Report is null)
            {
                return Result<LabReportDetailsDto>.Fail(loaded.Message, loaded.Errors, loaded.StatusCode);
            }

            var report = loaded.Report;
            if (report.IsFinalized)
            {
                return Result<LabReportDetailsDto>.Fail("Finalized reports cannot be changed by Lab Staff.", statusCode: 409);
            }

            if (report.Uploads.Any(upload => !upload.IsDeleted))
            {
                return Result<LabReportDetailsDto>.Fail("A report file has already been uploaded. Finalize the existing upload or contact Admin for an exception.", statusCode: 409);
            }

            var stored = await _reportFileService.StoreLabReportAsync(
                request.Content,
                request.FileName,
                request.ContentType,
                request.FileSize,
                cancellationToken);

            if (!stored.Success || stored.Data is null)
            {
                return Result<LabReportDetailsDto>.Fail(stored.Message, stored.Errors, stored.StatusCode);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            var now = DateTimeOffset.UtcNow;
            var oldStatus = report.Status;
            var upload = new LabReportUpload
            {
                LabReportId = report.Id,
                LabReport = report,
                FileStorageType = FileStorageType.LocalFileSystem,
                UploadSource = request.UploadSource,
                FileName = stored.Data.FileName,
                OriginalFileName = stored.Data.OriginalFileName,
                FilePath = stored.Data.RelativePath,
                ContentType = stored.Data.ContentType,
                FileSize = stored.Data.FileSize,
                UploadedByUserId = currentUserId,
                UploadedAt = now,
                IsFinal = false
            };

            _context.LabReportUploads.Add(upload);
            report.Status = LabReportStatus.Uploaded;

            AddReportStatusHistory(
                report,
                oldStatus,
                LabReportStatus.Uploaded,
                currentUserId,
                now,
                stored.Data.ConversionPending
                    ? "Report uploaded. PDF conversion is pending provider/package approval."
                    : NormalizeOptional(request.Remarks) ?? "Report uploaded.");

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return await GetDetailsAsync(currentUserId, report.Id, cancellationToken);
        }

        public async Task<Result<LabReportNotificationSummaryDto>> FinalizeAsync(
            Guid currentUserId,
            FinalizeLabReportRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!request.Confirmed)
            {
                return Result<LabReportNotificationSummaryDto>.Fail("Confirmation is required before finalizing the report.", statusCode: 400);
            }

            var loaded = await LoadAuthorizedReportAsync(
                currentUserId,
                request.LabReportId,
                mutation: true,
                asTracking: true,
                cancellationToken);

            if (!loaded.Success || loaded.Report is null)
            {
                return Result<LabReportNotificationSummaryDto>.Fail(loaded.Message, loaded.Errors, loaded.StatusCode);
            }

            var report = loaded.Report;
            if (report.IsFinalized)
            {
                return Result<LabReportNotificationSummaryDto>.Fail("Report is already finalized.", statusCode: 409);
            }

            var upload = report.Uploads.FirstOrDefault(item => item.Id == request.LabReportUploadId && !item.IsDeleted);
            if (upload is null)
            {
                return Result<LabReportNotificationSummaryDto>.Fail("Report upload was not found.", statusCode: 404);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var now = DateTimeOffset.UtcNow;
            var oldStatus = report.Status;
            report.Status = LabReportStatus.SentToPatient;
            report.IsFinalized = true;
            report.FinalizedByUserId = currentUserId;
            report.FinalizedAt = now;
            upload.IsFinal = true;

            AddReportStatusHistory(
                report,
                oldStatus,
                LabReportStatus.SentToPatient,
                currentUserId,
                now,
                "Report finalized and patient notifications queued.");

            ApplySampleStatus(
                report.SampleTicket,
                report.SampleBarcodeId,
                SampleStatus.ReportUploaded,
                currentUserId,
                now,
                "Lab report finalized.");

            var summary = await _notificationService.QueueReportFinalizedNotificationsAsync(
                report,
                upload,
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            summary = await _notificationService.ProcessReportNotificationLogsAsync(report.Id, cancellationToken);
            await _realtimeEventPublisher.PublishAsync(new StatusEventDto
            {
                EventType = "ReportFinalized",
                Title = "Report finalized",
                Message = "A lab report was finalized and notification logs were updated.",
                Scope = "Laboratory",
                BmuId = report.SampleTicket.BmuId,
                LaboratoryId = report.LaboratoryId,
                UserId = currentUserId
            }, cancellationToken);

            return Result<LabReportNotificationSummaryDto>.Ok(summary, "Report finalized successfully.");
        }

        public async Task<Result<LabReportNotificationSummaryDto>> NotifyResultAsync(
            Guid currentUserId,
            NotifyLabReportResultRequest request,
            CancellationToken cancellationToken = default)
        {
            var loaded = await LoadAuthorizedReportAsync(
                currentUserId,
                request.LabReportId,
                mutation: true,
                asTracking: true,
                cancellationToken);

            if (!loaded.Success || loaded.Report is null)
            {
                return Result<LabReportNotificationSummaryDto>.Fail(loaded.Message, loaded.Errors, loaded.StatusCode);
            }

            var report = loaded.Report;
            if (report.Status is not (LabReportStatus.Ready or LabReportStatus.Uploaded or LabReportStatus.SentToPatient))
            {
                return Result<LabReportNotificationSummaryDto>.Fail("Result notification requires a ready or finalized lab report.", statusCode: 400);
            }

            var latestSms = await _context.SmsNotificationLogs
                .AsNoTracking()
                .Where(item => item.LabReportId == report.Id)
                .OrderByDescending(item => item.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);
            var latestWhatsApp = await _context.WhatsAppNotificationLogs
                .AsNoTracking()
                .Where(item => item.LabReportId == report.Id)
                .OrderByDescending(item => item.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (latestSms?.Status == NotificationStatus.Sent &&
                latestWhatsApp?.Status == NotificationStatus.Sent)
            {
                return Result<LabReportNotificationSummaryDto>.Ok(new LabReportNotificationSummaryDto
                {
                    SmsStatus = latestSms.Status,
                    WhatsAppStatus = latestWhatsApp.Status,
                    SmsMessage = "SMS notification was already sent.",
                    WhatsAppMessage = "WhatsApp notification was already sent."
                }, "Result notification already completed.");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            var now = request.CapturedAt ?? DateTimeOffset.UtcNow;
            var oldStatus = report.Status;
            report.Status = LabReportStatus.SentToPatient;

            AddReportStatusHistory(
                report,
                oldStatus,
                LabReportStatus.SentToPatient,
                currentUserId,
                now,
                NormalizeOptional(request.Remarks) ?? "Result notification requested.");

            ApplySampleStatus(
                report.SampleTicket,
                report.SampleBarcodeId,
                SampleStatus.ResultNotified,
                currentUserId,
                now,
                "Result notification logged.");

            await UpdateOperationalStatusAsync(
                report.SampleTicketId,
                SampleStatus.ResultNotified,
                BmuRiderAssignmentStatus.ResultNotified,
                PickupRequestStatus.ResultNotified,
                now,
                cancellationToken);

            var queued = await _notificationService.QueueResultReadyNotificationsAsync(report, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            var summary = await _notificationService.ProcessReportNotificationLogsAsync(report.Id, cancellationToken);
            return Result<LabReportNotificationSummaryDto>.Ok(summary, queued.SmsMessage + " " + queued.WhatsAppMessage);
        }

        public async Task<Result<LabReportDetailsDto>> CompleteTaskAsync(
            Guid currentUserId,
            CompleteLabReportTaskRequest request,
            CancellationToken cancellationToken = default)
        {
            var loaded = await LoadAuthorizedReportAsync(
                currentUserId,
                request.LabReportId,
                mutation: true,
                asTracking: true,
                cancellationToken);

            if (!loaded.Success || loaded.Report is null)
            {
                return Result<LabReportDetailsDto>.Fail(loaded.Message, loaded.Errors, loaded.StatusCode);
            }

            var report = loaded.Report;
            var notificationLogged = await _context.SmsNotificationLogs
                    .AsNoTracking()
                    .AnyAsync(item => item.LabReportId == report.Id, cancellationToken) ||
                await _context.WhatsAppNotificationLogs
                    .AsNoTracking()
                    .AnyAsync(item => item.LabReportId == report.Id, cancellationToken);

            if (report.SampleTicket.Status != SampleStatus.ResultNotified && !notificationLogged)
            {
                return Result<LabReportDetailsDto>.Fail("Task completion requires result notification to be attempted or logged.", statusCode: 400);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            var now = request.CapturedAt ?? DateTimeOffset.UtcNow;
            ApplySampleStatus(
                report.SampleTicket,
                report.SampleBarcodeId,
                SampleStatus.Completed,
                currentUserId,
                now,
                NormalizeOptional(request.Remarks) ?? "Workflow completed.");

            await UpdateOperationalStatusAsync(
                report.SampleTicketId,
                SampleStatus.Completed,
                BmuRiderAssignmentStatus.Completed,
                PickupRequestStatus.Completed,
                now,
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return await GetDetailsAsync(currentUserId, report.Id, cancellationToken);
        }

        public async Task<Result<LabReportFileDto>> DownloadAsync(
            Guid currentUserId,
            Guid labReportId,
            CancellationToken cancellationToken = default)
        {
            var loaded = await LoadAuthorizedReportAsync(
                currentUserId,
                labReportId,
                mutation: false,
                asTracking: false,
                cancellationToken);

            if (!loaded.Success || loaded.Report is null)
            {
                return Result<LabReportFileDto>.Fail(loaded.Message, loaded.Errors, loaded.StatusCode);
            }

            var upload = loaded.Report.Uploads.FirstOrDefault(item => item.IsFinal);
            if (upload is null || !loaded.Report.IsFinalized)
            {
                return Result<LabReportFileDto>.Fail("Finalized report file is not available.", statusCode: 404);
            }

            return await _reportFileService.ReadLabReportAsync(
                upload.FilePath,
                upload.OriginalFileName,
                upload.ContentType,
                cancellationToken);
        }

        private async Task<ReportLoadResult> LoadAuthorizedReportAsync(
            Guid currentUserId,
            Guid labReportId,
            bool mutation,
            bool asTracking,
            CancellationToken cancellationToken)
        {
            var scope = await ResolveScopeAsync(currentUserId, mutation, cancellationToken);
            if (!scope.Success)
            {
                return ReportLoadResult.Fail(scope.Message, scope.StatusCode);
            }

            var report = await ReportQuery(asTracking)
                .FirstOrDefaultAsync(item => item.Id == labReportId, cancellationToken);

            if (report is null)
            {
                return ReportLoadResult.Fail("Lab report was not found.", 404);
            }

            if (scope.LaboratoryId.HasValue && report.LaboratoryId != scope.LaboratoryId.Value)
            {
                return ReportLoadResult.Fail("You cannot access reports for another laboratory.", 403);
            }

            return ReportLoadResult.Ok(report);
        }

        private async Task<LabScopeResult> ResolveScopeAsync(
            Guid currentUserId,
            bool mutation,
            CancellationToken cancellationToken)
        {
            var profile = await _context.UserProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    item => item.UserId == currentUserId && item.IsActive && !item.IsDeleted,
                    cancellationToken);

            if (profile is null)
            {
                return LabScopeResult.Fail("Active user profile was not found.", 403);
            }

            if (profile.UserType == UserType.Admin)
            {
                return LabScopeResult.Ok(null);
            }

            if (profile.UserType != UserType.LabStaff)
            {
                return LabScopeResult.Fail("Only Lab Staff can manage lab reports.", 403);
            }

            if (!profile.LaboratoryId.HasValue)
            {
                return LabScopeResult.Fail("Lab Staff user is not assigned to a laboratory.", 403);
            }

            return LabScopeResult.Ok(profile.LaboratoryId);
        }

        private IQueryable<LaboratorySampleReceivingItem> ReceivedItemQuery(bool asTracking)
        {
            var query = _context.LaboratorySampleReceivingItems
                .Include(item => item.LaboratorySampleReceiving)
                    .ThenInclude(receiving => receiving.Laboratory)
                .Include(item => item.SampleTicket)
                    .ThenInclude(ticket => ticket.Patient)
                .Include(item => item.SampleTicket)
                    .ThenInclude(ticket => ticket.SampleBarcodes)
                .Include(item => item.SampleBarcode)
                .AsQueryable();

            return asTracking ? query : query.AsNoTracking();
        }

        private IQueryable<LabReport> ReportQuery(bool asTracking)
        {
            var query = _context.LabReports
                .Include(report => report.Patient)
                .Include(report => report.SampleTicket)
                    .ThenInclude(ticket => ticket.Patient)
                .Include(report => report.SampleTicket)
                    .ThenInclude(ticket => ticket.SampleBarcodes)
                .Include(report => report.SampleBarcode)
                .Include(report => report.Laboratory)
                .Include(report => report.Uploads)
                .AsQueryable();

            return asTracking ? query : query.AsNoTracking();
        }

        private async Task<LabReportDetailsDto> ToDetailsDtoAsync(
            LabReport report,
            CancellationToken cancellationToken)
        {
            var lastSmsStatus = await _context.SmsNotificationLogs
                .AsNoTracking()
                .Where(item => item.LabReportId == report.Id)
                .OrderByDescending(item => item.CreatedAt)
                .Select(item => (NotificationStatus?)item.Status)
                .FirstOrDefaultAsync(cancellationToken);

            var lastWhatsAppStatus = await _context.WhatsAppNotificationLogs
                .AsNoTracking()
                .Where(item => item.LabReportId == report.Id)
                .OrderByDescending(item => item.CreatedAt)
                .Select(item => (NotificationStatus?)item.Status)
                .FirstOrDefaultAsync(cancellationToken);

            var uploads = report.Uploads
                .Where(upload => !upload.IsDeleted)
                .OrderByDescending(upload => upload.UploadedAt)
                .Select(ToUploadDto)
                .ToList();

            return new LabReportDetailsDto
            {
                LabReportId = report.Id,
                ReportNumber = report.ReportNumber,
                SampleTicketId = report.SampleTicketId,
                SampleBarcodeId = report.SampleBarcodeId,
                PatientName = report.Patient.FullName,
                PatientMobileNumber = report.Patient.ContactNumber,
                TicketNumber = report.SampleTicket.TicketNumber,
                BarcodeValue = report.SampleBarcode?.BarcodeValue,
                CNNumber = report.SampleBarcode?.CNNumber,
                LaboratoryName = report.Laboratory.Name,
                Status = report.Status,
                IsFinalized = report.IsFinalized,
                MarkedReadyAt = report.MarkedReadyAt,
                FinalizedAt = report.FinalizedAt,
                Uploads = uploads,
                FinalUpload = uploads.FirstOrDefault(upload => upload.IsFinal),
                LastSmsStatus = lastSmsStatus,
                LastWhatsAppStatus = lastWhatsAppStatus
            };
        }

        private static LabReportUploadDto ToUploadDto(LabReportUpload upload)
        {
            return new LabReportUploadDto
            {
                Id = upload.Id,
                FileName = upload.FileName,
                OriginalFileName = upload.OriginalFileName,
                ContentType = upload.ContentType,
                FileSize = upload.FileSize,
                UploadedAt = upload.UploadedAt,
                IsFinal = upload.IsFinal,
                UploadSource = upload.UploadSource
            };
        }

        private async Task UpdateOperationalStatusAsync(
            Guid sampleTicketId,
            SampleStatus itemStatus,
            BmuRiderAssignmentStatus assignmentStatus,
            PickupRequestStatus pickupRequestStatus,
            DateTimeOffset changedAt,
            CancellationToken cancellationToken)
        {
            var assignments = await _context.BmuRiderAssignments
                .Include(assignment => assignment.PickupRequests)
                .Include(assignment => assignment.Items)
                    .ThenInclude(item => item.SampleTicket)
                .Where(assignment => assignment.Items.Any(item => item.SampleTicketId == sampleTicketId))
                .ToListAsync(cancellationToken);

            foreach (var assignment in assignments)
            {
                foreach (var item in assignment.Items.Where(item => item.SampleTicketId == sampleTicketId))
                {
                    item.Status = itemStatus;
                    item.SampleTicket.Status = itemStatus;
                }

                if (assignment.Items.All(item =>
                        item.Status == itemStatus ||
                        item.Status is SampleStatus.Damaged or SampleStatus.Leaked or SampleStatus.Missing or SampleStatus.Broken or SampleStatus.Rejected or SampleStatus.OtherIssue))
                {
                    assignment.Status = assignmentStatus;
                    if (assignmentStatus == BmuRiderAssignmentStatus.ResultNotified)
                    {
                        foreach (var request in assignment.PickupRequests.Where(request => !request.IsCancelled))
                        {
                            request.Status = pickupRequestStatus;
                            request.ResultNotifiedAt ??= changedAt;
                        }
                    }
                    else if (assignmentStatus == BmuRiderAssignmentStatus.Completed)
                    {
                        foreach (var request in assignment.PickupRequests.Where(request => !request.IsCancelled))
                        {
                            request.Status = pickupRequestStatus;
                            request.CompletedAt ??= changedAt;
                        }
                    }
                }
            }
        }

        private void ApplySampleStatus(
            SampleTicket ticket,
            Guid? sampleBarcodeId,
            SampleStatus newStatus,
            Guid changedByUserId,
            DateTimeOffset changedAt,
            string remarks)
        {
            var oldStatus = ticket.Status;
            ticket.Status = newStatus;

            if (oldStatus != newStatus)
            {
                _context.SampleStatusHistories.Add(new SampleStatusHistory
                {
                    SampleTicketId = ticket.Id,
                    OldStatus = oldStatus,
                    NewStatus = newStatus,
                    ChangedByUserId = changedByUserId,
                    ChangedAt = changedAt,
                    Remarks = remarks
                });
            }

            var barcodes = sampleBarcodeId.HasValue
                ? ticket.SampleBarcodes.Where(item => item.Id == sampleBarcodeId.Value)
                : ticket.SampleBarcodes;

            foreach (var barcode in barcodes)
            {
                barcode.CurrentSampleStatus = newStatus;
            }
        }

        private void AddReportStatusHistory(
            LabReport report,
            LabReportStatus? oldStatus,
            LabReportStatus newStatus,
            Guid changedByUserId,
            DateTimeOffset changedAt,
            string remarks)
        {
            if (oldStatus == newStatus)
            {
                return;
            }

            _context.LabReportStatusHistories.Add(new LabReportStatusHistory
            {
                LabReportId = report.Id,
                OldStatus = oldStatus,
                NewStatus = newStatus,
                ChangedByUserId = changedByUserId,
                ChangedAt = changedAt,
                Remarks = remarks
            });
        }

        private static string GenerateReference(string prefix)
        {
            return $"{prefix}-{DateTimeOffset.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}"[..(prefix.Length + 1 + 17 + 1 + 8)];
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private sealed class LabScopeResult : Result
        {
            public Guid? LaboratoryId { get; init; }

            public static LabScopeResult Ok(Guid? laboratoryId)
            {
                return new LabScopeResult
                {
                    Success = true,
                    StatusCode = 200,
                    LaboratoryId = laboratoryId
                };
            }

            public static LabScopeResult Fail(string message, int statusCode)
            {
                return new LabScopeResult
                {
                    Success = false,
                    Message = message,
                    StatusCode = statusCode
                };
            }
        }

        private sealed class ReportLoadResult : Result
        {
            public LabReport? Report { get; init; }

            public static ReportLoadResult Ok(LabReport report)
            {
                return new ReportLoadResult
                {
                    Success = true,
                    StatusCode = 200,
                    Report = report
                };
            }

            public static ReportLoadResult Fail(string message, int statusCode)
            {
                return new ReportLoadResult
                {
                    Success = false,
                    Message = message,
                    StatusCode = statusCode
                };
            }
        }
    }
}
