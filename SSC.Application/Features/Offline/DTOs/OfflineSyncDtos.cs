using System.Text.Json;
using SSC.Domain.Enums;

namespace SSC.Application.Features.Offline.DTOs
{
    public sealed class OfflineSyncRequestDto
    {
        public string? DeviceId { get; init; }
        public WorkflowPlatform Platform { get; init; } = WorkflowPlatform.Web;
        public string? AppVersion { get; init; }
        public Guid? UserId { get; init; }
        public IReadOnlyList<OfflineActionRequestDto> Actions { get; init; } = Array.Empty<OfflineActionRequestDto>();
    }

    public sealed class OfflineActionRequestDto
    {
        public string ClientActionId { get; init; } = string.Empty;
        public string? IdempotencyKey { get; init; }
        public OfflineActionType ActionType { get; init; }
        public string EntityType { get; init; } = string.Empty;
        public Guid? EntityId { get; init; }
        public JsonElement Payload { get; init; }
        public DateTimeOffset CapturedAt { get; init; } = DateTimeOffset.UtcNow;
        public decimal? Latitude { get; init; }
        public decimal? Longitude { get; init; }
        public decimal? AccuracyMeters { get; init; }
        public int? SequenceNumber { get; init; }
        public string? DependsOnClientActionId { get; init; }
        public Dictionary<string, string>? Metadata { get; init; }
    }

    public sealed class OfflineSyncResponseDto
    {
        public bool Success { get; init; }
        public int TotalReceived { get; init; }
        public int ProcessedCount { get; init; }
        public int FailedCount { get; init; }
        public int ConflictCount { get; init; }
        public int DuplicateCount { get; init; }
        public IReadOnlyList<OfflineActionResultDto> Results { get; init; } = Array.Empty<OfflineActionResultDto>();
    }

    public sealed class OfflineActionResultDto
    {
        public string ClientActionId { get; init; } = string.Empty;
        public OfflineActionType ActionType { get; init; }
        public OfflineActionStatus Status { get; init; }
        public string? ServerEntityType { get; init; }
        public Guid? ServerEntityId { get; init; }
        public string Message { get; init; } = string.Empty;
        public string? ErrorCode { get; init; }
        public string? ConflictReason { get; init; }
        public DateTimeOffset ServerTimestamp { get; init; } = DateTimeOffset.UtcNow;
    }

    public sealed class OfflineActionMonitorFilterDto
    {
        public OfflineActionStatus? Status { get; init; }
        public Guid? UserId { get; init; }
        public string? Role { get; init; }
        public WorkflowPlatform? Platform { get; init; }
        public OfflineActionType? ActionType { get; init; }
        public DateTimeOffset? DateFrom { get; init; }
        public DateTimeOffset? DateTo { get; init; }
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = 25;
    }

    public sealed class OfflineActionMonitorDto
    {
        public Guid Id { get; init; }
        public string ClientActionId { get; init; } = string.Empty;
        public string? IdempotencyKey { get; init; }
        public Guid UserId { get; init; }
        public string Role { get; init; } = string.Empty;
        public WorkflowPlatform Platform { get; init; }
        public string? DeviceId { get; init; }
        public OfflineActionType ActionType { get; init; }
        public string EntityType { get; init; } = string.Empty;
        public Guid? EntityId { get; init; }
        public DateTimeOffset CapturedAt { get; init; }
        public DateTimeOffset ServerReceivedAt { get; init; }
        public DateTimeOffset? ProcessedAt { get; init; }
        public OfflineActionStatus Status { get; init; }
        public string? LastError { get; init; }
        public string? ConflictReason { get; init; }
    }
}
