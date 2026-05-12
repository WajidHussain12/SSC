using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SSC.Application.Features.Dashboards.Shared;
using SSC.Application.Features.Reports.Shared;
using SSC.Application.Features.Tracking;
using SSC.Application.Interfaces.Reporting;
using SSC.Application.ResultPattern;
using SSC.Domain.Entities;
using SSC.Domain.Enums;
using SSC.Persistence.Context;
using SSC.Persistence.Options;
using System.Text;

namespace SSC.Persistence.Services.Reporting
{
    public sealed class ReportingDashboardService : IReportingDashboardService
    {
        private static readonly BmuRiderAssignmentStatus[] MileageCountedStatuses =
        {
            BmuRiderAssignmentStatus.ArrivedAtLab,
            BmuRiderAssignmentStatus.LabConfirmationInProgress,
            BmuRiderAssignmentStatus.LabConfirmed,
            BmuRiderAssignmentStatus.Delivered,
            BmuRiderAssignmentStatus.Completed,
            BmuRiderAssignmentStatus.ResultNotified
        };

        private readonly ApplicationDbContext _context;
        private readonly ReportExportSettings _exportSettings;

        public ReportingDashboardService(
            ApplicationDbContext context,
            IOptions<ReportExportSettings> exportOptions)
        {
            _context = context;
            _exportSettings = exportOptions.Value;
        }

        public async Task<Result<DashboardDto>> GetDashboardAsync(
            string dashboardType,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, cancellationToken);
            if (!scope.Success)
            {
                return Result<DashboardDto>.Fail(scope.Message, scope.Errors, scope.StatusCode);
            }

            return dashboardType switch
            {
                "Admin" when scope.UserType == UserType.Admin => await GetAdminDashboardAsync(cancellationToken),
                "ProjectManager" when scope.UserType is UserType.Admin or UserType.ProjectManager => await GetProjectManagerDashboardAsync(cancellationToken),
                "BmuAdmin" when scope.UserType is UserType.Admin or UserType.BmuAdmin => await GetBmuDashboardAsync("BMU Admin Dashboard", "Own BMU users, sample status, and assigned rider monitoring.", scope, cancellationToken),
                "BmuStaff" when scope.UserType is UserType.Admin or UserType.BmuAdmin or UserType.BmuStaff => await GetBmuDashboardAsync("BMU Staff Dashboard", "Own BMU registrations, barcode scans, and delivery status.", scope, cancellationToken),
                "Rider" when scope.UserType is UserType.Admin or UserType.Rider => await GetRiderDashboardAsync(scope, cancellationToken),
                "LabStaff" when scope.UserType is UserType.Admin or UserType.LabStaff => await GetLabStaffDashboardAsync(scope, cancellationToken),
                _ => Result<DashboardDto>.Fail("You are not allowed to view this dashboard.", statusCode: 403)
            };
        }

        public async Task<Result<PagedResultDto<ReportRowDto>>> GetReportAsync(
            Guid currentUserId,
            string reportType,
            ReportFilterDto filter,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, cancellationToken);
            if (!scope.Success)
            {
                return Result<PagedResultDto<ReportRowDto>>.Fail(scope.Message, scope.Errors, scope.StatusCode);
            }

            var rows = await GetReportRowsAsync(scope, reportType, filter, cancellationToken);
            return rows.Success
                ? Result<PagedResultDto<ReportRowDto>>.Ok(Page(rows.Data ?? Array.Empty<ReportRowDto>(), filter))
                : Result<PagedResultDto<ReportRowDto>>.Fail(rows.Message, rows.Errors, rows.StatusCode);
        }

        public async Task<Result<ReportExportDto>> ExportReportAsync(
            Guid currentUserId,
            string reportType,
            ReportFilterDto filter,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, cancellationToken);
            if (!scope.Success)
            {
                return Result<ReportExportDto>.Fail(scope.Message, scope.Errors, scope.StatusCode);
            }

            var rowsResult = await GetReportRowsAsync(scope, reportType, ApplyExportDefaults(filter), cancellationToken);
            if (!rowsResult.Success)
            {
                return Result<ReportExportDto>.Fail(rowsResult.Message, rowsResult.Errors, rowsResult.StatusCode);
            }

            var maxRows = _exportSettings.MaxRows <= 0 ? 5000 : _exportSettings.MaxRows;
            var rows = (rowsResult.Data ?? Array.Empty<ReportRowDto>())
                .Take(maxRows)
                .ToList();

            var csv = BuildCsv(rows);
            return Result<ReportExportDto>.Ok(new ReportExportDto
            {
                FileName = $"{NormalizeReportType(reportType)}-{DateTimeOffset.UtcNow:yyyyMMddHHmmss}.csv",
                ContentType = "text/csv",
                Content = Encoding.UTF8.GetBytes(csv),
                RowCount = rows.Count
            });
        }

        private async Task<Result<IReadOnlyList<ReportRowDto>>> GetReportRowsAsync(
            ScopeResult scope,
            string reportType,
            ReportFilterDto filter,
            CancellationToken cancellationToken)
        {
            return reportType.ToLowerInvariant() switch
            {
                "samples" when CanViewSamples(scope) => Result<IReadOnlyList<ReportRowDto>>.Ok(
                    await GetSampleRowsAsync(scope, filter, cancellationToken)),
                "assignments" when CanViewAssignments(scope) => Result<IReadOnlyList<ReportRowDto>>.Ok(
                    await GetAssignmentRowsAsync(scope, filter, cancellationToken)),
                "lab-receipts" when CanViewLabReceipts(scope) => Result<IReadOnlyList<ReportRowDto>>.Ok(
                    await GetLabReceiptRowsAsync(scope, filter, cancellationToken)),
                "lab-reports" when CanViewLabReports(scope) => Result<IReadOnlyList<ReportRowDto>>.Ok(
                    await GetLabReportRowsAsync(scope, filter, cancellationToken)),
                "notifications" when scope.UserType is UserType.Admin or UserType.ProjectManager or UserType.BmuAdmin or UserType.BmuStaff or UserType.LabStaff => Result<IReadOnlyList<ReportRowDto>>.Ok(
                    await GetNotificationRowsAsync(scope, filter, cancellationToken)),
                "rider-performance" when scope.UserType is UserType.Admin or UserType.ProjectManager or UserType.Rider => Result<IReadOnlyList<ReportRowDto>>.Ok(
                    await GetRiderPerformanceRowsAsync(scope, filter, cancellationToken)),
                "registrations" when CanViewSamples(scope) => Result<IReadOnlyList<ReportRowDto>>.Ok(
                    await GetRegistrationRowsAsync(scope, filter, cancellationToken)),
                "damages" when scope.UserType is UserType.Admin or UserType.ProjectManager or UserType.BmuAdmin or UserType.BmuStaff or UserType.LabStaff or UserType.Rider => Result<IReadOnlyList<ReportRowDto>>.Ok(
                    await GetDamageRowsAsync(scope, filter, cancellationToken)),
                "geofencing" when scope.UserType is UserType.Admin or UserType.ProjectManager or UserType.BmuAdmin or UserType.BmuStaff or UserType.LabStaff or UserType.Rider => Result<IReadOnlyList<ReportRowDto>>.Ok(
                    await GetGeofenceRowsAsync(scope, filter, cancellationToken)),
                _ => Result<IReadOnlyList<ReportRowDto>>.Fail("You are not allowed to view this report.", statusCode: 403)
            };
        }

        public async Task<Result<SampleTrackingDto>> GetSampleTrackingAsync(
            Guid currentUserId,
            SampleTrackingRequestDto request,
            CancellationToken cancellationToken = default)
        {
            var scope = await ResolveScopeAsync(currentUserId, cancellationToken);
            if (!scope.Success)
            {
                return Result<SampleTrackingDto>.Fail(scope.Message, scope.Errors, scope.StatusCode);
            }

            var ticketNumber = Normalize(request.TicketNumber);
            var barcodeValue = Normalize(request.BarcodeValue);
            var cnNumber = Normalize(request.CNNumber);

            if (string.IsNullOrWhiteSpace(ticketNumber) &&
                string.IsNullOrWhiteSpace(barcodeValue) &&
                string.IsNullOrWhiteSpace(cnNumber))
            {
                return Result<SampleTrackingDto>.Fail("Ticket number, barcode value, or CN number is required.", statusCode: 400);
            }

            var ticket = await _context.SampleTickets
                .AsNoTracking()
                .Include(item => item.Patient)
                .Include(item => item.Bmu)
                .Include(item => item.Laboratory)
                .Include(item => item.SampleBarcodes)
                .FirstOrDefaultAsync(item =>
                    (!string.IsNullOrWhiteSpace(ticketNumber) && item.TicketNumber == ticketNumber) ||
                    item.SampleBarcodes.Any(barcode =>
                        (!string.IsNullOrWhiteSpace(barcodeValue) && barcode.BarcodeValue == barcodeValue) ||
                        (!string.IsNullOrWhiteSpace(cnNumber) && barcode.CNNumber == cnNumber)),
                    cancellationToken);

            if (ticket is null)
            {
                return Result<SampleTrackingDto>.Fail("No sample was found for the supplied search value.", statusCode: 404);
            }

            var barcode = ticket.SampleBarcodes.FirstOrDefault(item =>
                              (!string.IsNullOrWhiteSpace(barcodeValue) && item.BarcodeValue == barcodeValue) ||
                              (!string.IsNullOrWhiteSpace(cnNumber) && item.CNNumber == cnNumber))
                          ?? ticket.SampleBarcodes.FirstOrDefault();

            if (!await CanAccessTicketAsync(scope, ticket.Id, cancellationToken))
            {
                return Result<SampleTrackingDto>.Fail("You are not allowed to view this sample timeline.", statusCode: 403);
            }

            var timeline = new List<TrackingTimelineItemDto>
            {
                new()
                {
                    Title = "Patient registered",
                    Description = $"{ticket.Patient.FullName} registered at {ticket.Bmu.Name}.",
                    Status = ticket.Status.ToString(),
                    OccurredAt = ticket.RegistrationTime,
                    IconCssClass = "fa-solid fa-user-plus"
                }
            };

            if (barcode is not null)
            {
                timeline.Add(new TrackingTimelineItemDto
                {
                    Title = "BMU barcode scanned",
                    Description = $"{barcode.BarcodeValue} / {barcode.CNNumber}",
                    Status = barcode.BarcodeStatus.ToString(),
                    OccurredAt = barcode.UsedAt,
                    IconCssClass = "fa-solid fa-barcode"
                });
            }

            timeline.AddRange(await AssignmentTimelineAsync(ticket.Id, barcode?.Id, cancellationToken));
            timeline.AddRange(await LabReceiptTimelineAsync(ticket.Id, barcode?.Id, cancellationToken));
            timeline.AddRange(await LabReportTimelineAsync(ticket.Id, cancellationToken));
            timeline.AddRange(await NotificationTimelineAsync(ticket.Id, cancellationToken));

            return Result<SampleTrackingDto>.Ok(new SampleTrackingDto
            {
                SampleTicketId = ticket.Id,
                SampleBarcodeId = barcode?.Id,
                TicketNumber = ticket.TicketNumber,
                BarcodeValue = barcode?.BarcodeValue ?? string.Empty,
                CNNumber = barcode?.CNNumber ?? string.Empty,
                PatientName = ticket.Patient.FullName,
                PatientMobile = ticket.Patient.ContactNumber,
                BmuName = ticket.Bmu.Name,
                LaboratoryName = ticket.Laboratory?.Name ?? string.Empty,
                CurrentStatus = ticket.Status.ToString(),
                Timeline = timeline
                    .OrderBy(item => item.OccurredAt ?? DateTimeOffset.MinValue)
                    .ToList()
            });
        }

        private async Task<Result<DashboardDto>> GetAdminDashboardAsync(CancellationToken cancellationToken)
        {
            var today = DateTimeOffset.UtcNow.Date;
            var metrics = new List<DashboardMetricDto>
            {
                Metric("Total BMUs", await _context.Bmus.CountAsync(cancellationToken), "fa-solid fa-building-flag", "blue"),
                Metric("Laboratories", await _context.Laboratories.CountAsync(cancellationToken), "fa-solid fa-flask-vial", "green"),
                Metric("Riders", await _context.Riders.CountAsync(cancellationToken), "fa-solid fa-motorcycle", "amber"),
                Metric("Users", await _context.Users.CountAsync(cancellationToken), "fa-solid fa-users", "slate"),
                Metric("Today Registrations", await _context.SampleTickets.CountAsync(item => item.RegistrationTime >= today, cancellationToken), "fa-solid fa-user-plus", "blue"),
                Metric("Today Barcodes", await _context.SampleBarcodes.CountAsync(item => item.UsedAt >= today, cancellationToken), "fa-solid fa-barcode", "blue"),
                Metric("Pickup Requests", await _context.PickupRequests.CountAsync(cancellationToken), "fa-solid fa-clipboard-list", "blue"),
                Metric("Assigned Tasks", await _context.BmuRiderAssignments.CountAsync(item => item.Status == BmuRiderAssignmentStatus.Assigned, cancellationToken), "fa-solid fa-user-check", "blue"),
                Metric("Picked Up", await _context.SampleTickets.CountAsync(item => item.Status == SampleStatus.PickedUp || item.Status == SampleStatus.PickupCompleted, cancellationToken), "fa-solid fa-hand-holding-medical", "blue"),
                Metric("Delivered", await _context.SampleTickets.CountAsync(item => item.Status == SampleStatus.Delivered || item.Status == SampleStatus.DeliveredToLabByRider, cancellationToken), "fa-solid fa-box-circle-check", "green"),
                Metric("Completed", await _context.SampleTickets.CountAsync(item => item.Status == SampleStatus.Completed, cancellationToken), "fa-solid fa-circle-check", "green"),
                Metric("Pending Pickup", await _context.SampleTickets.CountAsync(item => item.Status == SampleStatus.PendingPickup || item.Status == SampleStatus.Registered, cancellationToken), "fa-solid fa-hourglass-half", "amber"),
                Metric("In Transit", await _context.SampleTickets.CountAsync(item => item.Status == SampleStatus.InTransitToLab, cancellationToken), "fa-solid fa-truck-fast", "blue"),
                Metric("Lab Received", await _context.SampleTickets.CountAsync(item => item.Status == SampleStatus.ReceivedByLab, cancellationToken), "fa-solid fa-vial-circle-check", "green"),
                Metric("Issues", await _context.LaboratorySampleReceivingItems.CountAsync(item => item.Condition != LabSampleCondition.Received, cancellationToken), "fa-solid fa-triangle-exclamation", "red"),
                Metric("Total Damages Reported", await _context.SampleIssueFeedbacks.CountAsync(item => item.IssueType == SampleIssueType.Damaged, cancellationToken), "fa-solid fa-triangle-exclamation", "red"),
                Metric("SMS Sent", await _context.SmsNotificationLogs.CountAsync(item => item.Status == NotificationStatus.Sent, cancellationToken), "fa-solid fa-comment-sms", "green"),
                Metric("SMS Not Sent", await _context.SmsNotificationLogs.CountAsync(item => item.Status != NotificationStatus.Sent, cancellationToken), "fa-solid fa-comment-slash", "amber"),
                Metric("Geofence Inside", await _context.TaskGeoFenceLogs.CountAsync(item => item.IsInsideGeofence == true, cancellationToken), "fa-solid fa-location-dot", "green"),
                Metric("Geofence Outside", await _context.TaskGeoFenceLogs.CountAsync(item => item.IsInsideGeofence == false, cancellationToken), "fa-solid fa-location-crosshairs", "red"),
                MileageCoverageMetric(await _context.BmuRiderAssignments
                    .Where(item => item.RouteDistanceMeters.HasValue && MileageCountedStatuses.Contains(item.Status))
                    .SumAsync(item => (decimal?)item.RouteDistanceMeters ?? 0m, cancellationToken)),
                Metric("Reports Ready", await _context.LabReports.CountAsync(item => item.Status == LabReportStatus.Ready, cancellationToken), "fa-solid fa-clipboard-check", "blue"),
                Metric("Reports Finalized", await _context.LabReports.CountAsync(item => item.IsFinalized, cancellationToken), "fa-solid fa-file-circle-check", "green"),
                Metric("Delayed Assignments", await _context.BmuRiderAssignments.CountAsync(item => item.TimingStatus == DeliveryTimingStatus.Delayed, cancellationToken), "fa-solid fa-clock", "red"),
                Metric("On-time Assignments", await _context.BmuRiderAssignments.CountAsync(item => item.TimingStatus == DeliveryTimingStatus.OnTime, cancellationToken), "fa-solid fa-stopwatch", "green")
            };

            return Result<DashboardDto>.Ok(new DashboardDto
            {
                Title = "Admin Dashboard",
                Subtitle = "Full network monitoring across BMUs, riders, laboratories, reports, and notifications.",
                Metrics = metrics,
                StatusCounts = await SampleStatusCountsAsync(null, null, null, cancellationToken),
                RecentItems = await RecentSampleItemsAsync(null, null, null, cancellationToken)
            });
        }

        private async Task<Result<DashboardDto>> GetProjectManagerDashboardAsync(CancellationToken cancellationToken)
        {
            var metrics = new List<DashboardMetricDto>
            {
                Metric("BMUs With Pending Samples", await _context.SampleTickets.Select(item => item.BmuId).Distinct().CountAsync(cancellationToken), "fa-solid fa-building", "blue"),
                Metric("Active Riders", await _context.Riders.CountAsync(item => item.IsActive && !item.IsDeleted, cancellationToken), "fa-solid fa-motorcycle", "green"),
                Metric("Active Assignments", await _context.BmuRiderAssignments.CountAsync(item => item.Status != BmuRiderAssignmentStatus.Completed && item.Status != BmuRiderAssignmentStatus.Cancelled, cancellationToken), "fa-solid fa-route", "blue"),
                Metric("In Transit", await _context.BmuRiderAssignments.CountAsync(item => item.Status == BmuRiderAssignmentStatus.DepartedToLab || item.Status == BmuRiderAssignmentStatus.ArrivedAtLab, cancellationToken), "fa-solid fa-truck-fast", "amber"),
                Metric("Lab Confirmed", await _context.BmuRiderAssignments.CountAsync(item => item.Status == BmuRiderAssignmentStatus.LabConfirmed, cancellationToken), "fa-solid fa-circle-check", "green"),
                Metric("Delayed", await _context.BmuRiderAssignments.CountAsync(item => item.TimingStatus == DeliveryTimingStatus.Delayed, cancellationToken), "fa-solid fa-clock", "red"),
                Metric("On Time", await _context.BmuRiderAssignments.CountAsync(item => item.TimingStatus == DeliveryTimingStatus.OnTime, cancellationToken), "fa-solid fa-stopwatch", "green"),
                MileageCoverageMetric(await _context.BmuRiderAssignments
                    .Where(item => item.RouteDistanceMeters.HasValue && item.Status >= BmuRiderAssignmentStatus.Delivered)
                    .SumAsync(item => (decimal?)item.RouteDistanceMeters ?? 0m, cancellationToken))
            };

            return Result<DashboardDto>.Ok(new DashboardDto
            {
                Title = "Project Manager Dashboard",
                Subtitle = "Assignment, rider performance, target time, and BMU status monitoring.",
                Metrics = metrics,
                StatusCounts = await AssignmentStatusCountsAsync(null, null, null, cancellationToken),
                RecentItems = await RecentAssignmentItemsAsync(null, null, null, cancellationToken)
            });
        }

        private async Task<Result<DashboardDto>> GetBmuDashboardAsync(
            string title,
            string subtitle,
            ScopeResult scope,
            CancellationToken cancellationToken)
        {
            if (scope.UserType != UserType.Admin && !scope.BmuId.HasValue)
            {
                return Result<DashboardDto>.Fail("User is not assigned to a BMU.", statusCode: 403);
            }

            var bmuId = scope.UserType == UserType.Admin ? null : scope.BmuId;
            var today = DateTimeOffset.UtcNow.Date;
            var metrics = new List<DashboardMetricDto>
            {
                Metric("Own BMU Users", await _context.UserProfiles.CountAsync(item => (!bmuId.HasValue || item.BmuId == bmuId.Value) && item.IsActive && !item.IsDeleted, cancellationToken), "fa-solid fa-users", "blue"),
                Metric("Today Registrations", await _context.SampleTickets.CountAsync(item => (!bmuId.HasValue || item.BmuId == bmuId.Value) && item.RegistrationTime >= today, cancellationToken), "fa-solid fa-user-plus", "green"),
                Metric("Barcode Scans", await _context.SampleBarcodeScanHistories.CountAsync(item => (!bmuId.HasValue || item.BmuId == bmuId.Value) && item.ScanStage == SampleScanStage.BmuRegistration, cancellationToken), "fa-solid fa-barcode", "blue"),
                Metric("Pending Pickup", await _context.SampleTickets.CountAsync(item => (!bmuId.HasValue || item.BmuId == bmuId.Value) && (item.Status == SampleStatus.PendingPickup || item.Status == SampleStatus.Registered), cancellationToken), "fa-solid fa-hourglass-half", "amber"),
                Metric("Picked Up", await _context.SampleTickets.CountAsync(item => (!bmuId.HasValue || item.BmuId == bmuId.Value) && item.Status >= SampleStatus.PickupCompleted, cancellationToken), "fa-solid fa-hand-holding-medical", "blue"),
                Metric("Lab Received", await _context.SampleTickets.CountAsync(item => (!bmuId.HasValue || item.BmuId == bmuId.Value) && item.Status >= SampleStatus.ReceivedByLab, cancellationToken), "fa-solid fa-vial-circle-check", "green"),
                Metric("Issues", await _context.LaboratorySampleReceivingItems.CountAsync(item => (!bmuId.HasValue || item.SampleTicket.BmuId == bmuId.Value) && item.Condition != LabSampleCondition.Received, cancellationToken), "fa-solid fa-triangle-exclamation", "red")
            };

            return Result<DashboardDto>.Ok(new DashboardDto
            {
                Title = title,
                Subtitle = subtitle,
                Metrics = metrics,
                StatusCounts = await SampleStatusCountsAsync(bmuId, null, null, cancellationToken),
                RecentItems = await RecentSampleItemsAsync(bmuId, null, null, cancellationToken)
            });
        }

        private async Task<Result<DashboardDto>> GetRiderDashboardAsync(
            ScopeResult scope,
            CancellationToken cancellationToken)
        {
            var riderId = scope.UserType == UserType.Admin ? null : scope.RiderId;
            if (scope.UserType != UserType.Admin && !riderId.HasValue)
            {
                return Result<DashboardDto>.Fail("User is not assigned to a rider profile.", statusCode: 403);
            }

            var metrics = new List<DashboardMetricDto>
            {
                Metric("Active Assignment", await _context.BmuRiderAssignments.CountAsync(item => (!riderId.HasValue || item.RiderId == riderId.Value) && item.Status != BmuRiderAssignmentStatus.Completed && item.Status != BmuRiderAssignmentStatus.Cancelled, cancellationToken), "fa-solid fa-route", "blue"),
                Metric("Samples Assigned", await _context.BmuRiderAssignmentItems.CountAsync(item => !riderId.HasValue || item.BmuRiderAssignment.RiderId == riderId.Value, cancellationToken), "fa-solid fa-vials", "blue"),
                Metric("Pickup Scanned", await _context.BmuRiderAssignmentItems.CountAsync(item => (!riderId.HasValue || item.BmuRiderAssignment.RiderId == riderId.Value) && item.PickupScannedAt.HasValue, cancellationToken), "fa-solid fa-barcode", "green"),
                Metric("Pending Scans", await _context.BmuRiderAssignmentItems.CountAsync(item => (!riderId.HasValue || item.BmuRiderAssignment.RiderId == riderId.Value) && !item.PickupScannedAt.HasValue, cancellationToken), "fa-solid fa-hourglass-half", "amber"),
                Metric("Lab Confirmed", await _context.BmuRiderAssignments.CountAsync(item => (!riderId.HasValue || item.RiderId == riderId.Value) && item.LabConfirmedAt.HasValue, cancellationToken), "fa-solid fa-circle-check", "green")
            };

            return Result<DashboardDto>.Ok(new DashboardDto
            {
                Title = "Rider Dashboard",
                Subtitle = "Assigned BMU pickups, scan progress, lab handover, and recent assignment status.",
                Metrics = metrics,
                StatusCounts = await AssignmentStatusCountsAsync(null, null, riderId, cancellationToken),
                RecentItems = await RecentAssignmentItemsAsync(null, null, riderId, cancellationToken)
            });
        }

        private async Task<Result<DashboardDto>> GetLabStaffDashboardAsync(
            ScopeResult scope,
            CancellationToken cancellationToken)
        {
            var laboratoryId = scope.UserType == UserType.Admin ? null : scope.LaboratoryId;
            if (scope.UserType != UserType.Admin && !laboratoryId.HasValue)
            {
                return Result<DashboardDto>.Fail("User is not assigned to a laboratory.", statusCode: 403);
            }

            var today = DateTimeOffset.UtcNow.Date;
            var metrics = new List<DashboardMetricDto>
            {
                Metric("Pending Receipts", await _context.BmuRiderAssignments.CountAsync(item => (!laboratoryId.HasValue || item.LaboratoryId == laboratoryId.Value) && item.Status == BmuRiderAssignmentStatus.ArrivedAtLab, cancellationToken), "fa-solid fa-vial-circle-check", "amber"),
                Metric("Received Today", await _context.LaboratorySampleReceivingItems.CountAsync(item => (!laboratoryId.HasValue || item.LaboratorySampleReceiving.LaboratoryId == laboratoryId.Value) && item.ReceivedAt >= today, cancellationToken), "fa-solid fa-check", "green"),
                Metric("Issues", await _context.LaboratorySampleReceivingItems.CountAsync(item => (!laboratoryId.HasValue || item.LaboratorySampleReceiving.LaboratoryId == laboratoryId.Value) && item.Condition != LabSampleCondition.Received, cancellationToken), "fa-solid fa-triangle-exclamation", "red"),
                Metric("Pending Upload", await _context.LabReports.CountAsync(item => (!laboratoryId.HasValue || item.LaboratoryId == laboratoryId.Value) && item.Status == LabReportStatus.Ready, cancellationToken), "fa-solid fa-file-arrow-up", "amber"),
                Metric("Reports Ready", await _context.LabReports.CountAsync(item => (!laboratoryId.HasValue || item.LaboratoryId == laboratoryId.Value) && item.Status == LabReportStatus.Ready, cancellationToken), "fa-solid fa-clipboard-check", "blue"),
                Metric("Reports Finalized", await _context.LabReports.CountAsync(item => (!laboratoryId.HasValue || item.LaboratoryId == laboratoryId.Value) && item.IsFinalized, cancellationToken), "fa-solid fa-file-circle-check", "green")
            };

            return Result<DashboardDto>.Ok(new DashboardDto
            {
                Title = "Lab Staff Dashboard",
                Subtitle = "Lab receipt, POD condition, report upload, finalization, and notification monitoring.",
                Metrics = metrics,
                StatusCounts = await LabReportStatusCountsAsync(laboratoryId, cancellationToken),
                RecentItems = await RecentLabReportItemsAsync(laboratoryId, cancellationToken)
            });
        }

        private async Task<IReadOnlyList<ReportRowDto>> GetSampleRowsAsync(
            ScopeResult scope,
            ReportFilterDto filter,
            CancellationToken cancellationToken)
        {
            var query = _context.SampleBarcodes
                .AsNoTracking()
                .Include(item => item.Patient)
                .Include(item => item.SampleTicket)
                    .ThenInclude(ticket => ticket.Bmu)
                .Include(item => item.SampleTicket)
                    .ThenInclude(ticket => ticket.Laboratory)
                .AsQueryable();

            query = ApplyScope(query, scope, item => item.SampleTicket.BmuId, item => item.SampleTicket.LaboratoryId, null);
            query = ApplySampleFilters(query, filter);

            return await query
                .OrderByDescending(item => item.CreatedAt)
                .Select(item => new ReportRowDto
                {
                    Id = item.Id,
                    PrimaryText = item.Patient.FullName,
                    SecondaryText = item.SampleTicket.Bmu.Name,
                    TicketNumber = item.SampleTicket.TicketNumber,
                    BarcodeValue = item.BarcodeValue,
                    CNNumber = item.CNNumber,
                    PatientName = item.Patient.FullName,
                    PatientMobile = item.Patient.ContactNumber,
                    BmuName = item.SampleTicket.Bmu.Name,
                    LaboratoryName = item.SampleTicket.Laboratory != null ? item.SampleTicket.Laboratory.Name : string.Empty,
                    Status = item.CurrentSampleStatus.ToString(),
                    OccurredAt = item.UsedAt ?? item.CreatedAt
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<IReadOnlyList<ReportRowDto>> GetAssignmentRowsAsync(
            ScopeResult scope,
            ReportFilterDto filter,
            CancellationToken cancellationToken)
        {
            var query = _context.BmuRiderAssignments
                .AsNoTracking()
                .Include(item => item.Bmu)
                .Include(item => item.Laboratory)
                .Include(item => item.Rider)
                .AsQueryable();

            query = ApplyScope(query, scope, item => item.BmuId, item => item.LaboratoryId, item => item.RiderId);
            if (filter.BmuId.HasValue) query = query.Where(item => item.BmuId == filter.BmuId.Value);
            if (filter.LaboratoryId.HasValue) query = query.Where(item => item.LaboratoryId == filter.LaboratoryId.Value);
            if (filter.RiderId.HasValue) query = query.Where(item => item.RiderId == filter.RiderId.Value);
            if (filter.DateFrom.HasValue) query = query.Where(item => item.AssignedAt >= filter.DateFrom.Value);
            if (filter.DateTo.HasValue) query = query.Where(item => item.AssignedAt <= filter.DateTo.Value);
            if (!string.IsNullOrWhiteSpace(filter.Status)) query = query.Where(item => item.Status.ToString() == filter.Status);
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();
                query = query.Where(item => item.AssignmentNumber.Contains(search) || item.Bmu.Name.Contains(search) || item.Rider.FullName.Contains(search));
            }

            return await query
                .OrderByDescending(item => item.AssignedAt)
                .Select(item => new ReportRowDto
                {
                    Id = item.Id,
                    PrimaryText = item.AssignmentNumber,
                    SecondaryText = item.Bmu.Name,
                    BmuName = item.Bmu.Name,
                    LaboratoryName = item.Laboratory.Name,
                    RiderName = item.Rider.FullName,
                    Status = item.Status.ToString(),
                    OccurredAt = item.AssignedAt
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<IReadOnlyList<ReportRowDto>> GetLabReceiptRowsAsync(
            ScopeResult scope,
            ReportFilterDto filter,
            CancellationToken cancellationToken)
        {
            var query = _context.LaboratorySampleReceivingItems
                .AsNoTracking()
                .Include(item => item.LaboratorySampleReceiving)
                    .ThenInclude(receiving => receiving.Laboratory)
                .Include(item => item.SampleTicket)
                    .ThenInclude(ticket => ticket.Patient)
                .Include(item => item.SampleTicket)
                    .ThenInclude(ticket => ticket.Bmu)
                .Include(item => item.SampleBarcode)
                .AsQueryable();

            query = ApplyScope(query, scope, item => item.SampleTicket.BmuId, item => item.LaboratorySampleReceiving.LaboratoryId, null);
            query = ApplyReceiptFilters(query, filter);

            return await query
                .OrderByDescending(item => item.ReceivedAt ?? item.CreatedAt)
                .Select(item => new ReportRowDto
                {
                    Id = item.Id,
                    PrimaryText = item.SampleTicket.Patient.FullName,
                    SecondaryText = item.LaboratorySampleReceiving.ReceivingNumber,
                    TicketNumber = item.SampleTicket.TicketNumber,
                    BarcodeValue = item.BarcodeValue,
                    CNNumber = item.CNNumber,
                    PatientName = item.SampleTicket.Patient.FullName,
                    PatientMobile = item.SampleTicket.Patient.ContactNumber,
                    BmuName = item.SampleTicket.Bmu.Name,
                    LaboratoryName = item.LaboratorySampleReceiving.Laboratory.Name,
                    Status = item.Condition.ToString(),
                    OccurredAt = item.ReceivedAt
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<IReadOnlyList<ReportRowDto>> GetLabReportRowsAsync(
            ScopeResult scope,
            ReportFilterDto filter,
            CancellationToken cancellationToken)
        {
            var query = _context.LabReports
                .AsNoTracking()
                .Include(item => item.Patient)
                .Include(item => item.SampleTicket)
                    .ThenInclude(ticket => ticket.Bmu)
                .Include(item => item.SampleBarcode)
                .Include(item => item.Laboratory)
                .AsQueryable();

            query = ApplyScope(query, scope, item => item.SampleTicket.BmuId, item => item.LaboratoryId, null);
            if (filter.BmuId.HasValue) query = query.Where(item => item.SampleTicket.BmuId == filter.BmuId.Value);
            if (filter.LaboratoryId.HasValue) query = query.Where(item => item.LaboratoryId == filter.LaboratoryId.Value);
            if (filter.DateFrom.HasValue) query = query.Where(item => (item.MarkedReadyAt ?? item.CreatedAt) >= filter.DateFrom.Value);
            if (filter.DateTo.HasValue) query = query.Where(item => (item.MarkedReadyAt ?? item.CreatedAt) <= filter.DateTo.Value);
            if (!string.IsNullOrWhiteSpace(filter.Status)) query = query.Where(item => item.Status.ToString() == filter.Status);
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();
                query = query.Where(item =>
                    item.ReportNumber.Contains(search) ||
                    item.SampleTicket.TicketNumber.Contains(search) ||
                    item.Patient.FullName.Contains(search) ||
                    item.Patient.ContactNumber.Contains(search) ||
                    (item.SampleBarcode != null && (item.SampleBarcode.BarcodeValue.Contains(search) || item.SampleBarcode.CNNumber.Contains(search))));
            }

            return await query
                .OrderByDescending(item => item.MarkedReadyAt ?? item.CreatedAt)
                .Select(item => new ReportRowDto
                {
                    Id = item.Id,
                    PrimaryText = item.ReportNumber,
                    SecondaryText = item.Patient.FullName,
                    TicketNumber = item.SampleTicket.TicketNumber,
                    BarcodeValue = item.SampleBarcode != null ? item.SampleBarcode.BarcodeValue : string.Empty,
                    CNNumber = item.SampleBarcode != null ? item.SampleBarcode.CNNumber : string.Empty,
                    PatientName = item.Patient.FullName,
                    PatientMobile = item.Patient.ContactNumber,
                    BmuName = item.SampleTicket.Bmu.Name,
                    LaboratoryName = item.Laboratory.Name,
                    Status = item.IsFinalized ? "Finalized" : item.Status.ToString(),
                    OccurredAt = item.FinalizedAt ?? item.MarkedReadyAt ?? item.CreatedAt
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<IReadOnlyList<ReportRowDto>> GetNotificationRowsAsync(
            ScopeResult scope,
            ReportFilterDto filter,
            CancellationToken cancellationToken)
        {
            var smsRows = await _context.SmsNotificationLogs
                .AsNoTracking()
                .Include(item => item.Patient)
                .Include(item => item.SampleTicket)
                .Where(item => !filter.DateFrom.HasValue || item.CreatedAt >= filter.DateFrom.Value)
                .Where(item => !filter.DateTo.HasValue || item.CreatedAt <= filter.DateTo.Value)
                .Where(item => string.IsNullOrWhiteSpace(filter.Status) || item.Status.ToString() == filter.Status)
                .Select(item => new ReportRowDto
                {
                    Id = item.Id,
                    PrimaryText = "SMS",
                    SecondaryText = item.Recipient,
                    TicketNumber = item.SampleTicket != null ? item.SampleTicket.TicketNumber : string.Empty,
                    PatientName = item.Patient != null ? item.Patient.FullName : string.Empty,
                    PatientMobile = item.Patient != null ? item.Patient.ContactNumber : string.Empty,
                    Status = item.Status.ToString(),
                    OccurredAt = item.SentAt ?? item.CreatedAt
                })
                .ToListAsync(cancellationToken);

            var whatsAppRows = await _context.WhatsAppNotificationLogs
                .AsNoTracking()
                .Include(item => item.Patient)
                .Include(item => item.SampleTicket)
                .Where(item => !filter.DateFrom.HasValue || item.CreatedAt >= filter.DateFrom.Value)
                .Where(item => !filter.DateTo.HasValue || item.CreatedAt <= filter.DateTo.Value)
                .Where(item => string.IsNullOrWhiteSpace(filter.Status) || item.Status.ToString() == filter.Status)
                .Select(item => new ReportRowDto
                {
                    Id = item.Id,
                    PrimaryText = "WhatsApp",
                    SecondaryText = item.Recipient,
                    TicketNumber = item.SampleTicket != null ? item.SampleTicket.TicketNumber : string.Empty,
                    PatientName = item.Patient != null ? item.Patient.FullName : string.Empty,
                    PatientMobile = item.Patient != null ? item.Patient.ContactNumber : string.Empty,
                    Status = item.Status.ToString(),
                    OccurredAt = item.SentAt ?? item.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return smsRows
                .Concat(whatsAppRows)
                .OrderByDescending(item => item.OccurredAt)
                .ToList();
        }

        private async Task<IReadOnlyList<ReportRowDto>> GetRiderPerformanceRowsAsync(
            ScopeResult scope,
            ReportFilterDto filter,
            CancellationToken cancellationToken)
        {
            var query = _context.BmuRiderAssignments
                .AsNoTracking()
                .Include(item => item.Rider)
                .Include(item => item.Bmu)
                .Include(item => item.Laboratory)
                .AsQueryable();

            query = ApplyScope(query, scope, item => item.BmuId, item => item.LaboratoryId, item => item.RiderId);
            if (filter.RiderId.HasValue) query = query.Where(item => item.RiderId == filter.RiderId.Value);

            return await query
                .OrderByDescending(item => item.AssignedAt)
                .Select(item => new ReportRowDto
                {
                    Id = item.Id,
                    PrimaryText = item.Rider.FullName,
                    SecondaryText = item.AssignmentNumber,
                    BmuName = item.Bmu.Name,
                    LaboratoryName = item.Laboratory.Name,
                    RiderName = item.Rider.FullName,
                    Status = item.TimingStatus.ToString(),
                    OccurredAt = item.LabConfirmedAt ?? item.ArrivedAtLabAt ?? item.AssignedAt
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<IReadOnlyList<ReportRowDto>> GetRegistrationRowsAsync(
            ScopeResult scope,
            ReportFilterDto filter,
            CancellationToken cancellationToken)
        {
            var query = _context.SampleBarcodes
                .AsNoTracking()
                .Include(item => item.Patient)
                .Include(item => item.SampleTicket)
                    .ThenInclude(ticket => ticket.Bmu)
                .Include(item => item.SampleTicket)
                    .ThenInclude(ticket => ticket.Laboratory)
                .Include(item => item.SampleTicket)
                    .ThenInclude(ticket => ticket.PatientTests)
                        .ThenInclude(patientTest => patientTest.MedicalTest)
                .AsQueryable();

            query = ApplyScope(query, scope, item => item.SampleTicket.BmuId, item => item.SampleTicket.LaboratoryId, null);
            query = ApplySampleFilters(query, filter);

            // Apply BRD §9.2 filters that target this report only.
            if (!string.IsNullOrWhiteSpace(filter.TestType))
            {
                var testCode = filter.TestType.Trim();
                query = query.Where(item => item.SampleTicket.PatientTests.Any(test => test.MedicalTest.Code == testCode));
            }
            if (!string.IsNullOrWhiteSpace(filter.SmsStatus))
            {
                var smsStatus = filter.SmsStatus.Trim();
                query = query.Where(item => _context.SmsNotificationLogs
                    .Where(log => log.SampleTicketId == item.SampleTicketId)
                    .OrderByDescending(log => log.CreatedAt)
                    .Select(log => log.Status.ToString())
                    .FirstOrDefault() == smsStatus);
            }
            if (!string.IsNullOrWhiteSpace(filter.DamageStatus))
            {
                var wantsDamage = filter.DamageStatus.Trim().Equals("Reported", StringComparison.OrdinalIgnoreCase);
                query = wantsDamage
                    ? query.Where(item => _context.SampleIssueFeedbacks.Any(feedback => feedback.SampleTicketId == item.SampleTicketId))
                    : query.Where(item => !_context.SampleIssueFeedbacks.Any(feedback => feedback.SampleTicketId == item.SampleTicketId));
            }
            if (!string.IsNullOrWhiteSpace(filter.GeofenceStatus))
            {
                var status = filter.GeofenceStatus.Trim();
                query = status switch
                {
                    "Inside" => query.Where(item => _context.BmuRiderAssignmentItems.Any(ai =>
                        ai.SampleBarcodeId == item.Id && ai.BmuRiderAssignment.IsPickupInsideGeofence == true)),
                    "Outside" => query.Where(item => _context.BmuRiderAssignmentItems.Any(ai =>
                        ai.SampleBarcodeId == item.Id && ai.BmuRiderAssignment.IsPickupInsideGeofence == false)),
                    "Override" => query.Where(item => _context.BmuRiderAssignmentItems.Any(ai =>
                        ai.SampleBarcodeId == item.Id && (ai.BmuRiderAssignment.PickupOverrideUsed || ai.BmuRiderAssignment.DeliveryOverrideUsed))),
                    "NotCaptured" => query.Where(item => !_context.BmuRiderAssignmentItems.Any(ai =>
                        ai.SampleBarcodeId == item.Id && ai.BmuRiderAssignment.IsPickupInsideGeofence != null)),
                    _ => query
                };
            }

            return await query
                .OrderByDescending(item => item.SampleTicket.RegistrationTime)
                .Select(item => new ReportRowDto
                {
                    Id = item.Id,
                    PrimaryText = item.SampleTicket.TicketNumber,
                    SecondaryText =
                        "Test: " + (item.SampleTicket.PatientTests.Select(test => test.MedicalTest.Code).FirstOrDefault() ?? "-") +
                        " | SMS: " + (_context.SmsNotificationLogs
                            .Where(log => log.SampleTicketId == item.SampleTicketId)
                            .OrderByDescending(log => log.CreatedAt)
                            .Select(log => log.Status.ToString())
                            .FirstOrDefault() ?? "Pending") +
                        " | WhatsApp: " + (_context.WhatsAppNotificationLogs
                            .Where(log => log.SampleTicketId == item.SampleTicketId)
                            .OrderByDescending(log => log.CreatedAt)
                            .Select(log => log.Status.ToString())
                            .FirstOrDefault() ?? "Pending"),
                    TicketNumber = item.SampleTicket.TicketNumber,
                    BarcodeValue = item.BarcodeValue,
                    CNNumber = item.CNNumber,
                    PatientName = item.Patient.FullName,
                    PatientMobile = item.Patient.ContactNumber,
                    BmuName = item.SampleTicket.Bmu.Name,
                    LaboratoryName = item.SampleTicket.Laboratory != null ? item.SampleTicket.Laboratory.Name : string.Empty,
                    RiderName = _context.BmuRiderAssignmentItems
                        .Where(assignmentItem => assignmentItem.SampleBarcodeId == item.Id)
                        .OrderByDescending(assignmentItem => assignmentItem.CreatedAt)
                        .Select(assignmentItem => assignmentItem.BmuRiderAssignment.Rider.FullName)
                        .FirstOrDefault() ?? string.Empty,
                    // BRD §5.6: Rider Code "if existing system supports". Schema has no dedicated code yet,
                    // so we surface the assignment number as a stable per-trip identifier (admins can correlate).
                    RiderCode = _context.BmuRiderAssignmentItems
                        .Where(assignmentItem => assignmentItem.SampleBarcodeId == item.Id)
                        .OrderByDescending(assignmentItem => assignmentItem.CreatedAt)
                        .Select(assignmentItem => assignmentItem.BmuRiderAssignment.AssignmentNumber)
                        .FirstOrDefault() ?? string.Empty,
                    Status = item.CurrentSampleStatus.ToString(),
                    OccurredAt = item.SampleTicket.RegistrationTime,
                    TestType = item.SampleTicket.PatientTests.Select(test => test.MedicalTest.Code).FirstOrDefault() ?? string.Empty,
                    Feedback = _context.SampleIssueFeedbacks
                        .Where(feedback => feedback.SampleTicketId == item.SampleTicketId)
                        .OrderByDescending(feedback => feedback.ReportedAt)
                        .Select(feedback => feedback.IssueType.ToString() + " - " + (feedback.Remarks ?? string.Empty))
                        .FirstOrDefault() ?? string.Empty,
                    SmsStatus = _context.SmsNotificationLogs
                        .Where(log => log.SampleTicketId == item.SampleTicketId)
                        .OrderByDescending(log => log.CreatedAt)
                        .Select(log => log.Status.ToString())
                        .FirstOrDefault() ?? "Pending",
                    PickupGeofenceStatus = _context.BmuRiderAssignmentItems
                        .Where(ai => ai.SampleBarcodeId == item.Id)
                        .OrderByDescending(ai => ai.CreatedAt)
                        .Select(ai => ai.BmuRiderAssignment.IsPickupInsideGeofence == true
                            ? "Inside"
                            : ai.BmuRiderAssignment.IsPickupInsideGeofence == false
                                ? (ai.BmuRiderAssignment.PickupOverrideUsed ? "Outside (Override)" : "Outside")
                                : "NotCaptured")
                        .FirstOrDefault() ?? "NotCaptured",
                    DeliveryGeofenceStatus = _context.BmuRiderAssignmentItems
                        .Where(ai => ai.SampleBarcodeId == item.Id)
                        .OrderByDescending(ai => ai.CreatedAt)
                        .Select(ai => ai.BmuRiderAssignment.IsDeliveryInsideGeofence == true
                            ? "Inside"
                            : ai.BmuRiderAssignment.IsDeliveryInsideGeofence == false
                                ? (ai.BmuRiderAssignment.DeliveryOverrideUsed ? "Outside (Override)" : "Outside")
                                : "NotCaptured")
                        .FirstOrDefault() ?? "NotCaptured",
                    PickupDistanceMeters = _context.BmuRiderAssignmentItems
                        .Where(ai => ai.SampleBarcodeId == item.Id)
                        .OrderByDescending(ai => ai.CreatedAt)
                        .Select(ai => ai.BmuRiderAssignment.PickupDistanceMeters)
                        .FirstOrDefault(),
                    DeliveryDistanceMeters = _context.BmuRiderAssignmentItems
                        .Where(ai => ai.SampleBarcodeId == item.Id)
                        .OrderByDescending(ai => ai.CreatedAt)
                        .Select(ai => ai.BmuRiderAssignment.DeliveryDistanceMeters)
                        .FirstOrDefault(),
                    RouteDistanceMeters = _context.BmuRiderAssignmentItems
                        .Where(ai => ai.SampleBarcodeId == item.Id)
                        .OrderByDescending(ai => ai.CreatedAt)
                        .Select(ai => ai.BmuRiderAssignment.RouteDistanceMeters)
                        .FirstOrDefault(),
                    Platform = _context.BmuRiderAssignmentItems
                        .Where(ai => ai.SampleBarcodeId == item.Id)
                        .OrderByDescending(ai => ai.CreatedAt)
                        .Select(ai => ai.BmuRiderAssignment.Platform.ToString())
                        .FirstOrDefault() ?? string.Empty
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<IReadOnlyList<ReportRowDto>> GetDamageRowsAsync(
            ScopeResult scope,
            ReportFilterDto filter,
            CancellationToken cancellationToken)
        {
            var query = _context.SampleIssueFeedbacks
                .AsNoTracking()
                .Include(item => item.SampleTicket)
                    .ThenInclude(ticket => ticket.Patient)
                .Include(item => item.SampleTicket)
                    .ThenInclude(ticket => ticket.Bmu)
                .Include(item => item.SampleTicket)
                    .ThenInclude(ticket => ticket.Laboratory)
                .Include(item => item.SampleBarcode)
                .AsQueryable();

            if (scope.UserType is not (UserType.Admin or UserType.ProjectManager))
            {
                if (scope.BmuId.HasValue) query = query.Where(item => item.SampleTicket.BmuId == scope.BmuId.Value);
                else if (scope.LaboratoryId.HasValue) query = query.Where(item => item.SampleTicket.LaboratoryId == scope.LaboratoryId.Value);
                else if (scope.RiderId.HasValue)
                {
                    query = query.Where(item => _context.BmuRiderAssignmentItems.Any(
                        assignmentItem => assignmentItem.SampleTicketId == item.SampleTicketId &&
                                          assignmentItem.BmuRiderAssignment.RiderId == scope.RiderId.Value));
                }
                else query = query.Where(_ => false);
            }

            if (filter.BmuId.HasValue) query = query.Where(item => item.SampleTicket.BmuId == filter.BmuId.Value);
            if (filter.LaboratoryId.HasValue) query = query.Where(item => item.SampleTicket.LaboratoryId == filter.LaboratoryId.Value);
            if (filter.DateFrom.HasValue) query = query.Where(item => item.ReportedAt >= filter.DateFrom.Value);
            if (filter.DateTo.HasValue) query = query.Where(item => item.ReportedAt <= filter.DateTo.Value);
            if (!string.IsNullOrWhiteSpace(filter.Status)) query = query.Where(item => item.IssueType.ToString() == filter.Status);
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();
                query = query.Where(item =>
                    item.SampleTicket.TicketNumber.Contains(search) ||
                    item.Remarks.Contains(search) ||
                    item.SampleTicket.Patient.FullName.Contains(search) ||
                    (item.SampleBarcode != null && (item.SampleBarcode.BarcodeValue.Contains(search) || item.SampleBarcode.CNNumber.Contains(search))));
            }

            return await query
                .OrderByDescending(item => item.ReportedAt)
                .Select(item => new ReportRowDto
                {
                    Id = item.Id,
                    PrimaryText = item.IssueType.ToString(),
                    SecondaryText = item.Remarks,
                    TicketNumber = item.SampleTicket.TicketNumber,
                    BarcodeValue = item.SampleBarcode != null ? item.SampleBarcode.BarcodeValue : string.Empty,
                    CNNumber = item.SampleBarcode != null ? item.SampleBarcode.CNNumber : string.Empty,
                    PatientName = item.SampleTicket.Patient.FullName,
                    PatientMobile = item.SampleTicket.Patient.ContactNumber,
                    BmuName = item.SampleTicket.Bmu.Name,
                    LaboratoryName = item.SampleTicket.Laboratory != null ? item.SampleTicket.Laboratory.Name : string.Empty,
                    RiderName = _context.BmuRiderAssignmentItems
                        .Where(assignmentItem => assignmentItem.SampleTicketId == item.SampleTicketId)
                        .OrderByDescending(assignmentItem => assignmentItem.CreatedAt)
                        .Select(assignmentItem => assignmentItem.BmuRiderAssignment.Rider.FullName)
                        .FirstOrDefault() ?? string.Empty,
                    Status = item.IsResolved ? "Resolved" : "Open",
                    OccurredAt = item.ReportedAt
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<IReadOnlyList<ReportRowDto>> GetGeofenceRowsAsync(
            ScopeResult scope,
            ReportFilterDto filter,
            CancellationToken cancellationToken)
        {
            var query = _context.TaskGeoFenceLogs
                .AsNoTracking()
                .Include(item => item.SampleTicket)
                    .ThenInclude(ticket => ticket!.Bmu)
                .Include(item => item.SampleTicket)
                    .ThenInclude(ticket => ticket!.Laboratory)
                .Include(item => item.BmuRiderAssignment)
                    .ThenInclude(assignment => assignment!.Rider)
                .Include(item => item.BmuRiderAssignment)
                    .ThenInclude(assignment => assignment!.Bmu)
                .Include(item => item.BmuRiderAssignment)
                    .ThenInclude(assignment => assignment!.Laboratory)
                .AsQueryable();

            if (scope.UserType is not (UserType.Admin or UserType.ProjectManager))
            {
                if (scope.BmuId.HasValue)
                {
                    query = query.Where(item =>
                        (item.SampleTicket != null && item.SampleTicket.BmuId == scope.BmuId.Value) ||
                        (item.BmuRiderAssignment != null && item.BmuRiderAssignment.BmuId == scope.BmuId.Value));
                }
                else if (scope.LaboratoryId.HasValue)
                {
                    query = query.Where(item =>
                        (item.SampleTicket != null && item.SampleTicket.LaboratoryId == scope.LaboratoryId.Value) ||
                        (item.BmuRiderAssignment != null && item.BmuRiderAssignment.LaboratoryId == scope.LaboratoryId.Value));
                }
                else if (scope.RiderId.HasValue)
                {
                    query = query.Where(item => item.RiderId == scope.RiderId.Value);
                }
                else query = query.Where(_ => false);
            }

            if (filter.BmuId.HasValue) query = query.Where(item => item.BmuRiderAssignment != null && item.BmuRiderAssignment.BmuId == filter.BmuId.Value);
            if (filter.LaboratoryId.HasValue) query = query.Where(item => item.BmuRiderAssignment != null && item.BmuRiderAssignment.LaboratoryId == filter.LaboratoryId.Value);
            if (filter.RiderId.HasValue) query = query.Where(item => item.RiderId == filter.RiderId.Value);
            if (filter.DateFrom.HasValue) query = query.Where(item => item.CapturedAt >= filter.DateFrom.Value);
            if (filter.DateTo.HasValue) query = query.Where(item => item.CapturedAt <= filter.DateTo.Value);
            if (!string.IsNullOrWhiteSpace(filter.Status)) query = query.Where(item => item.IsInsideGeofence.ToString() == filter.Status || item.EventType.ToString() == filter.Status);

            return await query
                .OrderByDescending(item => item.CapturedAt)
                .Select(item => new ReportRowDto
                {
                    Id = item.Id,
                    PrimaryText = item.EventType.ToString(),
                    SecondaryText = "Distance: " + (item.DistanceMeters.HasValue ? item.DistanceMeters.Value.ToString("N0") + "m" : "-") +
                                    " | Radius: " + (item.AllowedRadiusMeters.HasValue ? item.AllowedRadiusMeters.Value.ToString("N0") + "m" : "-") +
                                    " | " + (item.ValidationMessage ?? string.Empty),
                    TicketNumber = item.SampleTicket != null ? item.SampleTicket.TicketNumber : string.Empty,
                    BmuName = item.BmuRiderAssignment != null ? item.BmuRiderAssignment.Bmu.Name : (item.SampleTicket != null ? item.SampleTicket.Bmu.Name : string.Empty),
                    LaboratoryName = item.BmuRiderAssignment != null ? item.BmuRiderAssignment.Laboratory.Name : (item.SampleTicket != null && item.SampleTicket.Laboratory != null ? item.SampleTicket.Laboratory.Name : string.Empty),
                    RiderName = item.BmuRiderAssignment != null ? item.BmuRiderAssignment.Rider.FullName : string.Empty,
                    Status = item.IsInsideGeofence.HasValue ? (item.IsInsideGeofence.Value ? "Inside" : "Outside") : "NotValidated",
                    OccurredAt = item.CapturedAt
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<IReadOnlyList<DashboardStatusCountDto>> SampleStatusCountsAsync(
            Guid? bmuId,
            Guid? laboratoryId,
            Guid? riderId,
            CancellationToken cancellationToken)
        {
            return await _context.SampleTickets
                .AsNoTracking()
                .Where(item => !bmuId.HasValue || item.BmuId == bmuId.Value)
                .Where(item => !laboratoryId.HasValue || item.LaboratoryId == laboratoryId.Value)
                .GroupBy(item => item.Status)
                .Select(item => new DashboardStatusCountDto
                {
                    Status = item.Key.ToString(),
                    Count = item.Count()
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<IReadOnlyList<DashboardStatusCountDto>> AssignmentStatusCountsAsync(
            Guid? bmuId,
            Guid? laboratoryId,
            Guid? riderId,
            CancellationToken cancellationToken)
        {
            return await _context.BmuRiderAssignments
                .AsNoTracking()
                .Where(item => !bmuId.HasValue || item.BmuId == bmuId.Value)
                .Where(item => !laboratoryId.HasValue || item.LaboratoryId == laboratoryId.Value)
                .Where(item => !riderId.HasValue || item.RiderId == riderId.Value)
                .GroupBy(item => item.Status)
                .Select(item => new DashboardStatusCountDto
                {
                    Status = item.Key.ToString(),
                    Count = item.Count()
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<IReadOnlyList<DashboardStatusCountDto>> LabReportStatusCountsAsync(
            Guid? laboratoryId,
            CancellationToken cancellationToken)
        {
            return await _context.LabReports
                .AsNoTracking()
                .Where(item => !laboratoryId.HasValue || item.LaboratoryId == laboratoryId.Value)
                .GroupBy(item => item.Status)
                .Select(item => new DashboardStatusCountDto
                {
                    Status = item.Key.ToString(),
                    Count = item.Count()
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<IReadOnlyList<DashboardRecentItemDto>> RecentSampleItemsAsync(
            Guid? bmuId,
            Guid? laboratoryId,
            Guid? riderId,
            CancellationToken cancellationToken)
        {
            return await _context.SampleTickets
                .AsNoTracking()
                .Include(item => item.Patient)
                .Include(item => item.Bmu)
                .Where(item => !bmuId.HasValue || item.BmuId == bmuId.Value)
                .Where(item => !laboratoryId.HasValue || item.LaboratoryId == laboratoryId.Value)
                .OrderByDescending(item => item.RegistrationTime)
                .Take(8)
                .Select(item => new DashboardRecentItemDto
                {
                    Title = item.Patient.FullName,
                    Subtitle = item.TicketNumber + " · " + item.Bmu.Name,
                    Status = item.Status.ToString(),
                    OccurredAt = item.RegistrationTime
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<IReadOnlyList<DashboardRecentItemDto>> RecentAssignmentItemsAsync(
            Guid? bmuId,
            Guid? laboratoryId,
            Guid? riderId,
            CancellationToken cancellationToken)
        {
            return await _context.BmuRiderAssignments
                .AsNoTracking()
                .Include(item => item.Bmu)
                .Include(item => item.Laboratory)
                .Include(item => item.Rider)
                .Where(item => !bmuId.HasValue || item.BmuId == bmuId.Value)
                .Where(item => !laboratoryId.HasValue || item.LaboratoryId == laboratoryId.Value)
                .Where(item => !riderId.HasValue || item.RiderId == riderId.Value)
                .OrderByDescending(item => item.AssignedAt)
                .Take(8)
                .Select(item => new DashboardRecentItemDto
                {
                    Title = item.AssignmentNumber,
                    Subtitle = item.Rider.FullName + " · " + item.Bmu.Name + " → " + item.Laboratory.Name,
                    Status = item.Status.ToString(),
                    OccurredAt = item.AssignedAt,
                    Route = "/ProjectManager/Assignments/Details/" + item.Id
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<IReadOnlyList<DashboardRecentItemDto>> RecentLabReportItemsAsync(
            Guid? laboratoryId,
            CancellationToken cancellationToken)
        {
            return await _context.LabReports
                .AsNoTracking()
                .Include(item => item.Patient)
                .Include(item => item.SampleTicket)
                .Where(item => !laboratoryId.HasValue || item.LaboratoryId == laboratoryId.Value)
                .OrderByDescending(item => item.FinalizedAt ?? item.MarkedReadyAt ?? item.CreatedAt)
                .Take(8)
                .Select(item => new DashboardRecentItemDto
                {
                    Title = item.ReportNumber,
                    Subtitle = item.Patient.FullName + " · " + item.SampleTicket.TicketNumber,
                    Status = item.IsFinalized ? "Finalized" : item.Status.ToString(),
                    OccurredAt = item.FinalizedAt ?? item.MarkedReadyAt ?? item.CreatedAt,
                    Route = "/LabStaff/Reports/Details/" + item.Id
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<IReadOnlyList<TrackingTimelineItemDto>> AssignmentTimelineAsync(
            Guid sampleTicketId,
            Guid? sampleBarcodeId,
            CancellationToken cancellationToken)
        {
            var assignments = await _context.BmuRiderAssignmentItems
                .AsNoTracking()
                .Include(item => item.BmuRiderAssignment)
                    .ThenInclude(assignment => assignment.Rider)
                .Include(item => item.BmuRiderAssignment)
                    .ThenInclude(assignment => assignment.Bmu)
                .Include(item => item.BmuRiderAssignment)
                    .ThenInclude(assignment => assignment.Laboratory)
                .Where(item => item.SampleTicketId == sampleTicketId)
                .Where(item => !sampleBarcodeId.HasValue || item.SampleBarcodeId == sampleBarcodeId.Value)
                .ToListAsync(cancellationToken);

            var timeline = new List<TrackingTimelineItemDto>();
            foreach (var item in assignments)
            {
                var assignment = item.BmuRiderAssignment;
                timeline.Add(new TrackingTimelineItemDto
                {
                    Title = "Rider assigned",
                    Description = $"{assignment.Rider.FullName} assigned from {assignment.Bmu.Name} to {assignment.Laboratory.Name}.",
                    Status = assignment.Status.ToString(),
                    OccurredAt = assignment.AssignedAt,
                    IconCssClass = "fa-solid fa-route"
                });
                AddIfPresent(timeline, "Pickup started", "Rider started BMU pickup.", assignment.Status.ToString(), assignment.StartedAt, "fa-solid fa-person-walking");
                AddIfPresent(timeline, "Rider pickup scanned", "Barcode/CN scanned at BMU pickup.", item.Status.ToString(), item.PickupScannedAt, "fa-solid fa-barcode");
                AddIfPresent(timeline, "Pickup complete", "Rider completed pickup scanning.", assignment.Status.ToString(), assignment.PickupCompletedAt, "fa-solid fa-boxes-stacked");
                AddIfPresent(timeline, "Departed to lab", "Target-time countdown started.", assignment.TimingStatus.ToString(), assignment.DepartedToLabAt, "fa-solid fa-truck-fast");
                AddIfPresent(timeline, "Arrived at lab", "Rider arrived at assigned laboratory.", assignment.Status.ToString(), assignment.ArrivedAtLabAt, "fa-solid fa-location-dot");
                AddIfPresent(timeline, "Lab confirmed", "Lab confirmation closed the sample delivery flow.", assignment.TimingStatus.ToString(), assignment.LabConfirmedAt, "fa-solid fa-circle-check");
            }

            return timeline;
        }

        private async Task<IReadOnlyList<TrackingTimelineItemDto>> LabReceiptTimelineAsync(
            Guid sampleTicketId,
            Guid? sampleBarcodeId,
            CancellationToken cancellationToken)
        {
            return await _context.LaboratorySampleReceivingItems
                .AsNoTracking()
                .Where(item => item.SampleTicketId == sampleTicketId)
                .Where(item => !sampleBarcodeId.HasValue || item.SampleBarcodeId == sampleBarcodeId.Value)
                .OrderBy(item => item.ReceivedAt ?? item.CreatedAt)
                .Select(item => new TrackingTimelineItemDto
                {
                    Title = "Lab receipt",
                    Description = item.Condition == LabSampleCondition.Received
                        ? "Sample received by lab."
                        : "Sample marked " + item.Condition + ". " + (item.Remarks ?? string.Empty),
                    Status = item.Condition.ToString(),
                    OccurredAt = item.ReceivedAt,
                    IconCssClass = "fa-solid fa-vial-circle-check"
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<IReadOnlyList<TrackingTimelineItemDto>> LabReportTimelineAsync(
            Guid sampleTicketId,
            CancellationToken cancellationToken)
        {
            var report = await _context.LabReports
                .AsNoTracking()
                .Include(item => item.Uploads)
                .Include(item => item.StatusHistories)
                .FirstOrDefaultAsync(item => item.SampleTicketId == sampleTicketId, cancellationToken);

            if (report is null)
            {
                return Array.Empty<TrackingTimelineItemDto>();
            }

            var timeline = report.StatusHistories
                .Select(item => new TrackingTimelineItemDto
                {
                    Title = "Report " + item.NewStatus,
                    Description = item.Remarks ?? report.ReportNumber,
                    Status = item.NewStatus.ToString(),
                    OccurredAt = item.ChangedAt,
                    IconCssClass = "fa-solid fa-file-medical"
                })
                .ToList();

            timeline.AddRange(report.Uploads.Select(upload => new TrackingTimelineItemDto
            {
                Title = upload.IsFinal ? "Report finalized upload" : "Report uploaded",
                Description = upload.OriginalFileName,
                Status = upload.IsFinal ? "Final" : "Draft",
                OccurredAt = upload.UploadedAt,
                IconCssClass = "fa-solid fa-file-arrow-up"
            }));

            return timeline;
        }

        private async Task<IReadOnlyList<TrackingTimelineItemDto>> NotificationTimelineAsync(
            Guid sampleTicketId,
            CancellationToken cancellationToken)
        {
            var sms = await _context.SmsNotificationLogs
                .AsNoTracking()
                .Where(item => item.SampleTicketId == sampleTicketId)
                .Select(item => new TrackingTimelineItemDto
                {
                    Title = "SMS notification logged",
                    Description = item.Status.ToString(),
                    Status = item.Status.ToString(),
                    OccurredAt = item.SentAt ?? item.CreatedAt,
                    IconCssClass = "fa-solid fa-comment-sms"
                })
                .ToListAsync(cancellationToken);

            var whatsApp = await _context.WhatsAppNotificationLogs
                .AsNoTracking()
                .Where(item => item.SampleTicketId == sampleTicketId)
                .Select(item => new TrackingTimelineItemDto
                {
                    Title = "WhatsApp notification logged",
                    Description = item.Status.ToString(),
                    Status = item.Status.ToString(),
                    OccurredAt = item.SentAt ?? item.CreatedAt,
                    IconCssClass = "fa-brands fa-whatsapp"
                })
                .ToListAsync(cancellationToken);

            return sms.Concat(whatsApp).ToList();
        }

        private async Task<bool> CanAccessTicketAsync(
            ScopeResult scope,
            Guid sampleTicketId,
            CancellationToken cancellationToken)
        {
            if (scope.UserType is UserType.Admin or UserType.ProjectManager)
            {
                return true;
            }

            if (scope.BmuId.HasValue)
            {
                return await _context.SampleTickets.AnyAsync(
                    item => item.Id == sampleTicketId && item.BmuId == scope.BmuId.Value,
                    cancellationToken);
            }

            if (scope.LaboratoryId.HasValue)
            {
                return await _context.LaboratorySampleReceivingItems.AnyAsync(
                    item => item.SampleTicketId == sampleTicketId &&
                            item.LaboratorySampleReceiving.LaboratoryId == scope.LaboratoryId.Value,
                    cancellationToken);
            }

            if (scope.RiderId.HasValue)
            {
                return await _context.BmuRiderAssignmentItems.AnyAsync(
                    item => item.SampleTicketId == sampleTicketId &&
                            item.BmuRiderAssignment.RiderId == scope.RiderId.Value,
                    cancellationToken);
            }

            return false;
        }

        private async Task<ScopeResult> ResolveScopeAsync(
            Guid currentUserId,
            CancellationToken cancellationToken)
        {
            var profile = await _context.UserProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    item => item.UserId == currentUserId && item.IsActive && !item.IsDeleted,
                    cancellationToken);

            if (profile is null)
            {
                return ScopeResult.Fail("Active user profile was not found.", 403);
            }

            return ScopeResult.Ok(profile.UserType, profile.BmuId, profile.LaboratoryId, profile.RiderId);
        }

        private IQueryable<T> ApplyScope<T>(
            IQueryable<T> query,
            ScopeResult scope,
            System.Linq.Expressions.Expression<Func<T, Guid>> bmuId,
            System.Linq.Expressions.Expression<Func<T, Guid?>> laboratoryId,
            System.Linq.Expressions.Expression<Func<T, Guid>>? riderId)
        {
            if (scope.UserType is UserType.Admin or UserType.ProjectManager)
            {
                return query;
            }

            if (scope.BmuId.HasValue)
            {
                return query.Where(BuildEquals(bmuId, scope.BmuId.Value));
            }

            if (scope.LaboratoryId.HasValue)
            {
                return query.Where(BuildNullableEquals(laboratoryId, scope.LaboratoryId.Value));
            }

            if (scope.RiderId.HasValue && riderId is not null)
            {
                return query.Where(BuildEquals(riderId, scope.RiderId.Value));
            }

            return query.Where(_ => false);
        }

        private static System.Linq.Expressions.Expression<Func<T, bool>> BuildEquals<T>(
            System.Linq.Expressions.Expression<Func<T, Guid>> selector,
            Guid value)
        {
            var body = System.Linq.Expressions.Expression.Equal(
                selector.Body,
                System.Linq.Expressions.Expression.Constant(value));
            return System.Linq.Expressions.Expression.Lambda<Func<T, bool>>(body, selector.Parameters);
        }

        private static System.Linq.Expressions.Expression<Func<T, bool>> BuildNullableEquals<T>(
            System.Linq.Expressions.Expression<Func<T, Guid?>> selector,
            Guid value)
        {
            var body = System.Linq.Expressions.Expression.Equal(
                selector.Body,
                System.Linq.Expressions.Expression.Constant(value, typeof(Guid?)));
            return System.Linq.Expressions.Expression.Lambda<Func<T, bool>>(body, selector.Parameters);
        }

        private static IQueryable<SampleBarcode> ApplySampleFilters(
            IQueryable<SampleBarcode> query,
            ReportFilterDto filter)
        {
            if (filter.BmuId.HasValue) query = query.Where(item => item.SampleTicket.BmuId == filter.BmuId.Value);
            if (filter.LaboratoryId.HasValue) query = query.Where(item => item.SampleTicket.LaboratoryId == filter.LaboratoryId.Value);
            if (filter.DateFrom.HasValue) query = query.Where(item => (item.UsedAt ?? item.CreatedAt) >= filter.DateFrom.Value);
            if (filter.DateTo.HasValue) query = query.Where(item => (item.UsedAt ?? item.CreatedAt) <= filter.DateTo.Value);
            if (!string.IsNullOrWhiteSpace(filter.Status)) query = query.Where(item => item.CurrentSampleStatus.ToString() == filter.Status);
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();
                query = query.Where(item =>
                    item.BarcodeValue.Contains(search) ||
                    item.CNNumber.Contains(search) ||
                    item.SampleTicket.TicketNumber.Contains(search) ||
                    item.Patient.FullName.Contains(search) ||
                    item.Patient.ContactNumber.Contains(search));
            }

            return query;
        }

        private static IQueryable<LaboratorySampleReceivingItem> ApplyReceiptFilters(
            IQueryable<LaboratorySampleReceivingItem> query,
            ReportFilterDto filter)
        {
            if (filter.BmuId.HasValue) query = query.Where(item => item.SampleTicket.BmuId == filter.BmuId.Value);
            if (filter.LaboratoryId.HasValue) query = query.Where(item => item.LaboratorySampleReceiving.LaboratoryId == filter.LaboratoryId.Value);
            if (filter.DateFrom.HasValue) query = query.Where(item => (item.ReceivedAt ?? item.CreatedAt) >= filter.DateFrom.Value);
            if (filter.DateTo.HasValue) query = query.Where(item => (item.ReceivedAt ?? item.CreatedAt) <= filter.DateTo.Value);
            if (!string.IsNullOrWhiteSpace(filter.Status)) query = query.Where(item => item.Condition.ToString() == filter.Status);
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();
                query = query.Where(item =>
                    item.BarcodeValue.Contains(search) ||
                    item.CNNumber.Contains(search) ||
                    item.SampleTicket.TicketNumber.Contains(search) ||
                    item.SampleTicket.Patient.FullName.Contains(search) ||
                    item.SampleTicket.Patient.ContactNumber.Contains(search));
            }

            return query;
        }

        private static PagedResultDto<T> Page<T>(IReadOnlyList<T> rows, ReportFilterDto filter)
        {
            var page = filter.Page <= 0 ? 1 : filter.Page;
            var pageSize = filter.PageSize is <= 0 or > 100 ? 25 : filter.PageSize;

            return new PagedResultDto<T>
            {
                Items = rows.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
                Page = page,
                PageSize = pageSize,
                TotalCount = rows.Count
            };
        }

        private static bool CanViewSamples(ScopeResult scope) =>
            scope.UserType is UserType.Admin or UserType.ProjectManager or UserType.BmuAdmin or UserType.BmuStaff;

        private static bool CanViewAssignments(ScopeResult scope) =>
            scope.UserType is UserType.Admin or UserType.ProjectManager or UserType.Rider;

        private static bool CanViewLabReceipts(ScopeResult scope) =>
            scope.UserType is UserType.Admin or UserType.ProjectManager or UserType.LabStaff;

        private static bool CanViewLabReports(ScopeResult scope) =>
            scope.UserType is UserType.Admin or UserType.ProjectManager or UserType.LabStaff;

        private static DashboardMetricDto Metric(string label, int value, string icon, string tone) =>
            new() { Label = label, Value = value.ToString("N0"), IconCssClass = icon, Tone = tone };

        // BRD §9.1: Mileage Coverage Summary — total road distance covered by completed/delivered assignments.
        // Falls back to 0 km when Routes API is mocked/unavailable (RouteDistanceMeters stays null on every row).
        private static DashboardMetricDto MileageCoverageMetric(decimal totalMeters)
        {
            var km = totalMeters / 1000m;
            return new DashboardMetricDto
            {
                Label = "Mileage Coverage",
                Value = km.ToString("N1") + " km",
                IconCssClass = "fa-solid fa-route",
                Tone = "blue"
            };
        }

        private ReportFilterDto ApplyExportDefaults(ReportFilterDto filter)
        {
            if (filter.DateFrom.HasValue || _exportSettings.DefaultDateRangeDays <= 0)
            {
                return filter;
            }

            return new ReportFilterDto
            {
                DateFrom = DateTimeOffset.UtcNow.AddDays(-_exportSettings.DefaultDateRangeDays),
                DateTo = filter.DateTo,
                Status = filter.Status,
                BmuId = filter.BmuId,
                LaboratoryId = filter.LaboratoryId,
                RiderId = filter.RiderId,
                Search = filter.Search,
                Page = 1,
                PageSize = _exportSettings.MaxRows
            };
        }

        private static string BuildCsv(IReadOnlyList<ReportRowDto> rows)
        {
            var builder = new StringBuilder();
            builder.AppendLine("Record,Secondary,TicketNumber,BarcodeValue,CNNumber,PatientName,PatientMobile,BMU,Laboratory,Rider,Status,OccurredAt");

            foreach (var row in rows)
            {
                builder.AppendLine(string.Join(",", new[]
                {
                    Csv(row.PrimaryText),
                    Csv(row.SecondaryText),
                    Csv(row.TicketNumber),
                    Csv(row.BarcodeValue),
                    Csv(row.CNNumber),
                    Csv(row.PatientName),
                    Csv(row.PatientMobile),
                    Csv(row.BmuName),
                    Csv(row.LaboratoryName),
                    Csv(row.RiderName),
                    Csv(row.Status),
                    Csv(row.OccurredAt?.ToString("O") ?? string.Empty)
                }));
            }

            return builder.ToString();
        }

        private static string Csv(string value)
        {
            var escaped = value.Replace("\"", "\"\"");
            return escaped.Contains(',') || escaped.Contains('"') || escaped.Contains('\n') || escaped.Contains('\r')
                ? $"\"{escaped}\""
                : escaped;
        }

        private static string NormalizeReportType(string reportType) =>
            new(reportType.Select(ch => char.IsLetterOrDigit(ch) ? ch : '-').ToArray());

        private static void AddIfPresent(
            List<TrackingTimelineItemDto> timeline,
            string title,
            string description,
            string status,
            DateTimeOffset? occurredAt,
            string icon)
        {
            if (!occurredAt.HasValue)
            {
                return;
            }

            timeline.Add(new TrackingTimelineItemDto
            {
                Title = title,
                Description = description,
                Status = status,
                OccurredAt = occurredAt,
                IconCssClass = icon
            });
        }

        private static string? Normalize(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private sealed class ScopeResult : Result
        {
            public UserType UserType { get; init; }
            public Guid? BmuId { get; init; }
            public Guid? LaboratoryId { get; init; }
            public Guid? RiderId { get; init; }

            public static ScopeResult Ok(UserType userType, Guid? bmuId, Guid? laboratoryId, Guid? riderId)
            {
                return new ScopeResult
                {
                    Success = true,
                    StatusCode = 200,
                    UserType = userType,
                    BmuId = bmuId,
                    LaboratoryId = laboratoryId,
                    RiderId = riderId
                };
            }

            public static ScopeResult Fail(string message, int statusCode)
            {
                return new ScopeResult
                {
                    Success = false,
                    Message = message,
                    StatusCode = statusCode
                };
            }
        }
    }
}
