using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using SSC.Application.Features.Bmu.PickupRequests.DTOs;
using SSC.Application.Features.Bmu.SampleRegistration.DTOs;
using SSC.Application.Features.Laboratory.Receipt.DTOs;
using SSC.Application.Features.Laboratory.Reports.DTOs;
using SSC.Application.Features.Offline.DTOs;
using SSC.Application.Features.Rider.Pickup.DTOs;
using SSC.Application.Interfaces.Bmu;
using SSC.Application.Interfaces.Laboratory;
using SSC.Application.Interfaces.Offline;
using SSC.Application.Interfaces.Rider;
using SSC.Application.ResultPattern;
using SSC.Domain.Entities;
using SSC.Domain.Enums;
using SSC.Persistence.Context;

namespace SSC.Persistence.Services.Offline
{
    public sealed class OfflineSyncService : IOfflineSyncService
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };

        private readonly ApplicationDbContext _context;
        private readonly IBmuSampleRegistrationService _sampleRegistrationService;
        private readonly IPickupRequestService _pickupRequestService;
        private readonly IRiderPickupService _riderPickupService;
        private readonly ILaboratoryReceiptService _laboratoryReceiptService;
        private readonly ILabReportService _labReportService;

        public OfflineSyncService(
            ApplicationDbContext context,
            IBmuSampleRegistrationService sampleRegistrationService,
            IPickupRequestService pickupRequestService,
            IRiderPickupService riderPickupService,
            ILaboratoryReceiptService laboratoryReceiptService,
            ILabReportService labReportService)
        {
            _context = context;
            _sampleRegistrationService = sampleRegistrationService;
            _pickupRequestService = pickupRequestService;
            _riderPickupService = riderPickupService;
            _laboratoryReceiptService = laboratoryReceiptService;
            _labReportService = labReportService;
        }

        public async Task<Result<OfflineSyncResponseDto>> SyncAsync(
            Guid currentUserId,
            OfflineSyncRequestDto request,
            CancellationToken cancellationToken = default)
        {
            if (request.Actions.Count == 0)
            {
                return Result<OfflineSyncResponseDto>.Fail("At least one offline action is required.", statusCode: 400);
            }

            var profile = await _context.UserProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.UserId == currentUserId && item.IsActive && !item.IsDeleted, cancellationToken);
            if (profile is null)
            {
                return Result<OfflineSyncResponseDto>.Fail("Active user profile was not found.", statusCode: 403);
            }

            var orderedActions = request.Actions
                .OrderBy(item => item.SequenceNumber ?? int.MaxValue)
                .ThenBy(item => item.CapturedAt)
                .ToList();
            var results = new List<OfflineActionResultDto>();
            var resultMap = new Dictionary<string, OfflineActionResultDto>(StringComparer.OrdinalIgnoreCase);

            foreach (var action in orderedActions)
            {
                var dependencyConflict = ResolveDependency(action, resultMap);
                if (dependencyConflict is not null)
                {
                    results.Add(dependencyConflict);
                    resultMap[action.ClientActionId] = dependencyConflict;
                    continue;
                }

                var actionResult = await ProcessQueueActionAsync(
                    currentUserId,
                    profile.UserType.ToString(),
                    request,
                    action,
                    cancellationToken);
                results.Add(actionResult);
                if (!string.IsNullOrWhiteSpace(action.ClientActionId))
                {
                    resultMap[action.ClientActionId] = actionResult;
                }
            }

            var response = new OfflineSyncResponseDto
            {
                Success = results.All(item => item.Status is OfflineActionStatus.Processed or OfflineActionStatus.Duplicate),
                TotalReceived = results.Count,
                ProcessedCount = results.Count(item => item.Status == OfflineActionStatus.Processed),
                FailedCount = results.Count(item => item.Status == OfflineActionStatus.Failed || item.Status == OfflineActionStatus.Rejected),
                ConflictCount = results.Count(item => item.Status == OfflineActionStatus.Conflict),
                DuplicateCount = results.Count(item => item.Status == OfflineActionStatus.Duplicate),
                Results = results
            };

            return Result<OfflineSyncResponseDto>.Ok(response);
        }

        public async Task<Result<IReadOnlyList<OfflineActionMonitorDto>>> GetActionsAsync(
            Guid currentUserId,
            OfflineActionMonitorFilterDto filter,
            CancellationToken cancellationToken = default)
        {
            var profile = await _context.UserProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.UserId == currentUserId && item.IsActive && !item.IsDeleted, cancellationToken);
            if (profile is null || profile.UserType is not (UserType.Admin or UserType.ProjectManager))
            {
                return Result<IReadOnlyList<OfflineActionMonitorDto>>.Fail("You are not allowed to view offline sync actions.", statusCode: 403);
            }

            var query = _context.OfflineActionQueues.AsNoTracking();
            if (filter.Status.HasValue) query = query.Where(item => item.Status == filter.Status.Value);
            if (filter.UserId.HasValue) query = query.Where(item => item.UserId == filter.UserId.Value);
            if (!string.IsNullOrWhiteSpace(filter.Role)) query = query.Where(item => item.Role == filter.Role.Trim());
            if (filter.Platform.HasValue) query = query.Where(item => item.Platform == filter.Platform.Value);
            if (filter.ActionType.HasValue) query = query.Where(item => item.ActionType == filter.ActionType.Value);
            if (filter.DateFrom.HasValue) query = query.Where(item => item.CapturedAt >= filter.DateFrom.Value);
            if (filter.DateTo.HasValue) query = query.Where(item => item.CapturedAt <= filter.DateTo.Value);

            var page = Math.Max(filter.Page, 1);
            var pageSize = Math.Clamp(filter.PageSize, 1, 100);
            var actions = await query
                .OrderByDescending(item => item.ServerReceivedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(item => new OfflineActionMonitorDto
                {
                    Id = item.Id,
                    ClientActionId = item.ClientActionId,
                    IdempotencyKey = item.IdempotencyKey,
                    UserId = item.UserId,
                    Role = item.Role,
                    Platform = item.Platform,
                    DeviceId = item.DeviceId,
                    ActionType = item.ActionType,
                    EntityType = item.EntityType,
                    EntityId = item.EntityId,
                    CapturedAt = item.CapturedAt,
                    ServerReceivedAt = item.ServerReceivedAt,
                    ProcessedAt = item.ProcessedAt,
                    Status = item.Status,
                    LastError = item.LastError,
                    ConflictReason = item.ConflictReason
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<OfflineActionMonitorDto>>.Ok(actions);
        }

        private async Task<OfflineActionResultDto> ProcessQueueActionAsync(
            Guid currentUserId,
            string role,
            OfflineSyncRequestDto syncRequest,
            OfflineActionRequestDto action,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(action.ClientActionId))
            {
                return BuildResult(action, OfflineActionStatus.Rejected, "ClientActionId is required.", errorCode: "CLIENT_ACTION_ID_REQUIRED");
            }

            var payloadJson = GetPayloadJson(action);
            var existing = await _context.OfflineActionQueues
                .FirstOrDefaultAsync(item => item.ClientActionId == action.ClientActionId, cancellationToken);
            if (existing is not null)
            {
                if (existing.UserId != currentUserId || !string.Equals(existing.PayloadJson, payloadJson, StringComparison.Ordinal))
                {
                    return BuildResult(action, OfflineActionStatus.Conflict, "ClientActionId already exists with a different user or payload.", conflictReason: "Idempotency conflict.");
                }

                return BuildResult(
                    action,
                    OfflineActionStatus.Duplicate,
                    existing.Status == OfflineActionStatus.Processed ? "Offline action was already processed." : "Offline action already exists.",
                    existing.EntityType,
                    existing.EntityId,
                    conflictReason: existing.ConflictReason);
            }

            var queue = new OfflineActionQueue
            {
                ClientActionId = action.ClientActionId.Trim(),
                IdempotencyKey = action.IdempotencyKey,
                UserId = currentUserId,
                Role = role,
                Platform = syncRequest.Platform,
                DeviceId = syncRequest.DeviceId,
                ActionType = action.ActionType,
                EntityType = string.IsNullOrWhiteSpace(action.EntityType) ? action.ActionType.ToString() : action.EntityType.Trim(),
                EntityId = action.EntityId,
                PayloadJson = payloadJson,
                CapturedAt = action.CapturedAt,
                ServerReceivedAt = DateTimeOffset.UtcNow,
                Status = OfflineActionStatus.Processing
            };

            _context.OfflineActionQueues.Add(queue);
            await _context.SaveChangesAsync(cancellationToken);

            var result = await ProcessActionAsync(currentUserId, syncRequest, action, cancellationToken);
            queue.Status = result.Status;
            queue.EntityType = result.ServerEntityType ?? queue.EntityType;
            queue.EntityId = result.ServerEntityId ?? queue.EntityId;
            queue.ProcessedAt = DateTimeOffset.UtcNow;
            queue.LastError = result.Status is OfflineActionStatus.Failed or OfflineActionStatus.Rejected
                ? result.Message
                : null;
            queue.ConflictReason = result.ConflictReason;
            await _context.SaveChangesAsync(cancellationToken);

            return result;
        }

        private async Task<OfflineActionResultDto> ProcessActionAsync(
            Guid currentUserId,
            OfflineSyncRequestDto syncRequest,
            OfflineActionRequestDto action,
            CancellationToken cancellationToken)
        {
            try
            {
                return action.ActionType switch
                {
                    OfflineActionType.RegistrationCreated => await ProcessRegistrationAsync(currentUserId, syncRequest, action, cancellationToken),
                    OfflineActionType.PickupRequested => await ProcessPickupRequestAsync(currentUserId, syncRequest, action, cancellationToken),
                    OfflineActionType.PickupScanned => await ProcessPickupScanAsync(currentUserId, syncRequest, action, cancellationToken),
                    OfflineActionType.PickupCompleted => await ProcessPickupCompleteAsync(currentUserId, action, cancellationToken),
                    OfflineActionType.DeliveryMarked => await ProcessDeliveryAsync(currentUserId, syncRequest, action, cancellationToken),
                    OfflineActionType.LabReceiptScanned => await ProcessLabScanAsync(currentUserId, syncRequest, action, cancellationToken),
                    OfflineActionType.LabFeedbackSubmitted => await ProcessLabFeedbackAsync(currentUserId, action, cancellationToken),
                    OfflineActionType.LabReceiptCompleted => await ProcessLabCompleteAsync(currentUserId, syncRequest, action, cancellationToken),
                    OfflineActionType.ResultNotificationRequested => await ProcessResultNotificationAsync(currentUserId, action, cancellationToken),
                    _ => BuildResult(action, OfflineActionStatus.Rejected, "Offline action type is not supported in this release.", errorCode: "UNSUPPORTED_ACTION")
                };
            }
            catch (JsonException)
            {
                return BuildResult(action, OfflineActionStatus.Rejected, "Offline action payload is invalid JSON.", errorCode: "INVALID_PAYLOAD");
            }
        }

        private async Task<OfflineActionResultDto> ProcessRegistrationAsync(
            Guid userId,
            OfflineSyncRequestDto syncRequest,
            OfflineActionRequestDto action,
            CancellationToken cancellationToken)
        {
            var payload = Deserialize<CreateSampleRegistrationRequest>(action);
            if (payload is null) return BuildResult(action, OfflineActionStatus.Rejected, "Registration payload is required.");

            payload = payload.WithOffline(action, syncRequest);
            var result = await _sampleRegistrationService.CreateRegistrationAsync(userId, payload, cancellationToken);
            return FromResult(action, result, "SampleTicket", result.Data?.SampleTicketId);
        }

        private async Task<OfflineActionResultDto> ProcessPickupRequestAsync(
            Guid userId,
            OfflineSyncRequestDto syncRequest,
            OfflineActionRequestDto action,
            CancellationToken cancellationToken)
        {
            var payload = Deserialize<CreatePickupRequestDto>(action);
            if (payload is null) return BuildResult(action, OfflineActionStatus.Rejected, "Pickup request payload is required.");
            payload = new CreatePickupRequestDto
            {
                BmuId = payload.BmuId,
                LabId = payload.LabId,
                RequestedAt = payload.RequestedAt,
                IsUrgent = payload.IsUrgent,
                Remarks = payload.Remarks,
                Platform = syncRequest.Platform,
                DeviceId = syncRequest.DeviceId,
                ClientActionId = action.ClientActionId,
                IdempotencyKey = action.IdempotencyKey,
                CapturedAt = action.CapturedAt
            };

            var result = await _pickupRequestService.CreateAsync(userId, payload, cancellationToken);
            return FromResult(action, result, "PickupRequest", result.Data?.Id);
        }

        private async Task<OfflineActionResultDto> ProcessPickupScanAsync(
            Guid userId,
            OfflineSyncRequestDto syncRequest,
            OfflineActionRequestDto action,
            CancellationToken cancellationToken)
        {
            var payload = Deserialize<OfflineRiderScanPayload>(action);
            if (payload is null || payload.AssignmentId == Guid.Empty) return BuildResult(action, OfflineActionStatus.Rejected, "Pickup scan payload requires AssignmentId.");

            var request = new RiderBarcodeScanRequest
            {
                BarcodeValue = payload.BarcodeValue ?? string.Empty,
                CNNumber = payload.CNNumber ?? string.Empty,
                ScanSource = payload.ScanSource,
                DeviceIdentifier = payload.DeviceIdentifier ?? syncRequest.DeviceId,
                Platform = syncRequest.Platform.ToString(),
                CapturedAt = action.CapturedAt,
                ClientActionId = action.ClientActionId,
                IdempotencyKey = action.IdempotencyKey,
                Latitude = action.Latitude ?? payload.Latitude,
                Longitude = action.Longitude ?? payload.Longitude,
                AccuracyMeters = action.AccuracyMeters ?? payload.AccuracyMeters
            };

            var result = await _riderPickupService.ScanPickupBarcodeAsync(userId, payload.AssignmentId, request, cancellationToken);
            return FromResult(action, result, "BmuRiderAssignment", result.Data?.Id);
        }

        private async Task<OfflineActionResultDto> ProcessPickupCompleteAsync(
            Guid userId,
            OfflineActionRequestDto action,
            CancellationToken cancellationToken)
        {
            var payload = Deserialize<OfflineAssignmentActionPayload>(action);
            if (payload is null || payload.AssignmentId == Guid.Empty) return BuildResult(action, OfflineActionStatus.Rejected, "Pickup completion payload requires AssignmentId.");
            var result = await _riderPickupService.CompletePickupAsync(userId, payload.AssignmentId, cancellationToken);
            return FromResult(action, result, "BmuRiderAssignment", result.Data?.Id);
        }

        private async Task<OfflineActionResultDto> ProcessDeliveryAsync(
            Guid userId,
            OfflineSyncRequestDto syncRequest,
            OfflineActionRequestDto action,
            CancellationToken cancellationToken)
        {
            var payload = Deserialize<OfflineAssignmentActionPayload>(action);
            if (payload is null || payload.AssignmentId == Guid.Empty) return BuildResult(action, OfflineActionStatus.Rejected, "Delivery payload requires AssignmentId.");
            var request = new RiderWorkflowActionRequest
            {
                Platform = syncRequest.Platform.ToString(),
                CapturedAt = action.CapturedAt,
                ClientActionId = action.ClientActionId,
                IdempotencyKey = action.IdempotencyKey,
                Latitude = action.Latitude ?? payload.Latitude,
                Longitude = action.Longitude ?? payload.Longitude,
                AccuracyMeters = action.AccuracyMeters ?? payload.AccuracyMeters,
                Remarks = payload.Remarks
            };
            var result = await _riderPickupService.MarkDeliveredAsync(userId, payload.AssignmentId, request, cancellationToken);
            return FromResult(action, result, "BmuRiderAssignment", result.Data?.Id);
        }

        private async Task<OfflineActionResultDto> ProcessLabScanAsync(
            Guid userId,
            OfflineSyncRequestDto syncRequest,
            OfflineActionRequestDto action,
            CancellationToken cancellationToken)
        {
            var payload = Deserialize<OfflineLabScanPayload>(action);
            if (payload is null || payload.AssignmentId == Guid.Empty) return BuildResult(action, OfflineActionStatus.Rejected, "Lab receipt scan payload requires AssignmentId.");
            var request = new ScanLabSampleReceiptRequest
            {
                BarcodeValue = payload.BarcodeValue ?? string.Empty,
                CNNumber = payload.CNNumber ?? string.Empty,
                ScanSource = payload.ScanSource,
                DeviceIdentifier = payload.DeviceIdentifier ?? syncRequest.DeviceId,
                Remarks = payload.Remarks,
                Platform = syncRequest.Platform.ToString(),
                CapturedAt = action.CapturedAt,
                ClientActionId = action.ClientActionId,
                IdempotencyKey = action.IdempotencyKey,
                Latitude = action.Latitude ?? payload.Latitude,
                Longitude = action.Longitude ?? payload.Longitude,
                AccuracyMeters = action.AccuracyMeters ?? payload.AccuracyMeters
            };
            var result = await _laboratoryReceiptService.ScanReceiptAsync(userId, payload.AssignmentId, request, cancellationToken);
            return FromResult(action, result, "BmuRiderAssignment", result.Data?.Summary.AssignmentId);
        }

        private async Task<OfflineActionResultDto> ProcessLabFeedbackAsync(
            Guid userId,
            OfflineActionRequestDto action,
            CancellationToken cancellationToken)
        {
            var payload = Deserialize<OfflineLabFeedbackPayload>(action);
            if (payload is null || payload.AssignmentId == Guid.Empty || payload.SampleBarcodeId == Guid.Empty)
            {
                return BuildResult(action, OfflineActionStatus.Rejected, "Lab feedback payload requires AssignmentId and SampleBarcodeId.");
            }

            var request = new MarkLabReceiptItemConditionRequest
            {
                SampleBarcodeId = payload.SampleBarcodeId,
                Condition = payload.Condition,
                Remarks = payload.Remarks,
                Platform = payload.Platform ?? "Web",
                CapturedAt = action.CapturedAt,
                ClientActionId = action.ClientActionId,
                DeviceId = payload.DeviceId
            };
            var result = await _laboratoryReceiptService.MarkItemConditionAsync(userId, payload.AssignmentId, request, cancellationToken);
            return FromResult(action, result, "BmuRiderAssignment", result.Data?.Summary.AssignmentId);
        }

        private async Task<OfflineActionResultDto> ProcessLabCompleteAsync(
            Guid userId,
            OfflineSyncRequestDto syncRequest,
            OfflineActionRequestDto action,
            CancellationToken cancellationToken)
        {
            var payload = Deserialize<OfflineAssignmentActionPayload>(action);
            if (payload is null || payload.AssignmentId == Guid.Empty) return BuildResult(action, OfflineActionStatus.Rejected, "Lab receipt completion payload requires AssignmentId.");
            var request = new CompleteLabReceiptRequest
            {
                Platform = syncRequest.Platform.ToString(),
                CapturedAt = action.CapturedAt,
                ClientActionId = action.ClientActionId,
                Remarks = payload.Remarks,
                Latitude = action.Latitude ?? payload.Latitude,
                Longitude = action.Longitude ?? payload.Longitude,
                AccuracyMeters = action.AccuracyMeters ?? payload.AccuracyMeters
            };
            var result = await _laboratoryReceiptService.CompleteReceiptAsync(userId, payload.AssignmentId, request, cancellationToken);
            return FromResult(action, result, "BmuRiderAssignment", result.Data?.Summary.AssignmentId);
        }

        private async Task<OfflineActionResultDto> ProcessResultNotificationAsync(
            Guid userId,
            OfflineActionRequestDto action,
            CancellationToken cancellationToken)
        {
            var payload = Deserialize<NotifyLabReportResultRequest>(action);
            if (payload is null || payload.LabReportId == Guid.Empty) return BuildResult(action, OfflineActionStatus.Rejected, "Result notification payload requires LabReportId.");
            payload = new NotifyLabReportResultRequest
            {
                LabReportId = payload.LabReportId,
                SendSms = payload.SendSms,
                SendWhatsApp = payload.SendWhatsApp,
                Platform = payload.Platform,
                CapturedAt = action.CapturedAt,
                ClientActionId = action.ClientActionId,
                Remarks = payload.Remarks
            };
            var result = await _labReportService.NotifyResultAsync(userId, payload, cancellationToken);
            return FromResult(action, result, "LabReport", payload.LabReportId);
        }

        private static OfflineActionResultDto? ResolveDependency(
            OfflineActionRequestDto action,
            Dictionary<string, OfflineActionResultDto> resultMap)
        {
            if (string.IsNullOrWhiteSpace(action.DependsOnClientActionId))
            {
                return null;
            }

            if (!resultMap.TryGetValue(action.DependsOnClientActionId, out var dependency) ||
                dependency.Status is not (OfflineActionStatus.Processed or OfflineActionStatus.Duplicate))
            {
                return BuildResult(action, OfflineActionStatus.Conflict, "Dependent offline action did not complete.", conflictReason: "Refresh and retry after resolving dependency.");
            }

            return null;
        }

        private static T? Deserialize<T>(OfflineActionRequestDto action)
        {
            var json = GetPayloadJson(action);
            return string.IsNullOrWhiteSpace(json) || json == "{}"
                ? default
                : JsonSerializer.Deserialize<T>(json, JsonOptions);
        }

        private static string GetPayloadJson(OfflineActionRequestDto action) =>
            action.Payload.ValueKind is JsonValueKind.Undefined
                ? "{}"
                : action.Payload.GetRawText();

        private static OfflineActionResultDto FromResult<T>(
            OfflineActionRequestDto action,
            Result<T> result,
            string entityType,
            Guid? entityId)
        {
            var status = result.Success
                ? OfflineActionStatus.Processed
                : result.StatusCode switch
                {
                    403 => OfflineActionStatus.Rejected,
                    404 or 409 => OfflineActionStatus.Conflict,
                    _ => OfflineActionStatus.Failed
                };

            return BuildResult(
                action,
                status,
                result.Message,
                entityType,
                entityId,
                errorCode: result.Success ? null : $"HTTP_{result.StatusCode}",
                conflictReason: status == OfflineActionStatus.Conflict ? result.Message : null);
        }

        private static OfflineActionResultDto BuildResult(
            OfflineActionRequestDto action,
            OfflineActionStatus status,
            string message,
            string? serverEntityType = null,
            Guid? serverEntityId = null,
            string? errorCode = null,
            string? conflictReason = null) =>
            new()
            {
                ClientActionId = action.ClientActionId,
                ActionType = action.ActionType,
                Status = status,
                ServerEntityType = serverEntityType,
                ServerEntityId = serverEntityId,
                Message = message,
                ErrorCode = errorCode,
                ConflictReason = conflictReason,
                ServerTimestamp = DateTimeOffset.UtcNow
            };

        private sealed class OfflineRiderScanPayload
        {
            public Guid AssignmentId { get; init; }
            public string? BarcodeValue { get; init; }
            public string? CNNumber { get; init; }
            public ScanSource ScanSource { get; init; } = ScanSource.MobileAppCamera;
            public string? DeviceIdentifier { get; init; }
            public decimal? Latitude { get; init; }
            public decimal? Longitude { get; init; }
            public decimal? AccuracyMeters { get; init; }
        }

        private class OfflineAssignmentActionPayload
        {
            public Guid AssignmentId { get; init; }
            public string? Remarks { get; init; }
            public decimal? Latitude { get; init; }
            public decimal? Longitude { get; init; }
            public decimal? AccuracyMeters { get; init; }
        }

        private sealed class OfflineLabScanPayload : OfflineAssignmentActionPayload
        {
            public string? BarcodeValue { get; init; }
            public string? CNNumber { get; init; }
            public ScanSource ScanSource { get; init; } = ScanSource.MobileAppCamera;
            public string? DeviceIdentifier { get; init; }
        }

        private sealed class OfflineLabFeedbackPayload
        {
            public Guid AssignmentId { get; init; }
            public Guid SampleBarcodeId { get; init; }
            public LabSampleCondition Condition { get; init; }
            public string? Remarks { get; init; }
            public string? Platform { get; init; }
            public string? DeviceId { get; init; }
        }
    }

    internal static class OfflineSampleRegistrationExtensions
    {
        public static CreateSampleRegistrationRequest WithOffline(
            this CreateSampleRegistrationRequest request,
            OfflineActionRequestDto action,
            OfflineSyncRequestDto syncRequest) =>
            new()
            {
                PatientName = request.PatientName,
                PatientMobileNumber = request.PatientMobileNumber,
                TestTypeCode = request.TestTypeCode,
                Platform = syncRequest.Platform.ToString(),
                ClientActionId = action.ClientActionId,
                IdempotencyKey = action.IdempotencyKey,
                CapturedAt = action.CapturedAt,
                Barcodes = request.Barcodes
            };
    }
}
