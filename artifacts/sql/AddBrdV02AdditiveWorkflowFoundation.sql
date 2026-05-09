START TRANSACTION;

CREATE TABLE `GeoFenceLocations` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `EntityType` int NOT NULL,
    `EntityId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Name` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Latitude` decimal(10,7) NOT NULL,
    `Longitude` decimal(10,7) NOT NULL,
    `RadiusMeters` decimal(12,2) NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_GeoFenceLocations` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `OfflineActionQueue` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `ClientActionId` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `IdempotencyKey` varchar(64) CHARACTER SET utf8mb4 NULL,
    `UserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Role` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Platform` int NOT NULL,
    `DeviceId` varchar(150) CHARACTER SET utf8mb4 NULL,
    `ActionType` int NOT NULL,
    `EntityType` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `EntityId` char(36) COLLATE ascii_general_ci NULL,
    `PayloadJson` longtext CHARACTER SET utf8mb4 NOT NULL,
    `CapturedAt` datetime(6) NOT NULL,
    `ServerReceivedAt` datetime(6) NOT NULL,
    `ProcessedAt` datetime(6) NULL,
    `Status` int NOT NULL,
    `RetryCount` int NOT NULL,
    `LastError` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `ConflictReason` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_OfflineActionQueue` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `PickupRequests` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `RequestNumber` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `BmuId` char(36) COLLATE ascii_general_ci NOT NULL,
    `LaboratoryId` char(36) COLLATE ascii_general_ci NULL,
    `RequestedByUserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `RequestedAt` datetime(6) NOT NULL,
    `Status` int NOT NULL,
    `BmuRiderAssignmentId` char(36) COLLATE ascii_general_ci NULL,
    `AssignedAt` datetime(6) NULL,
    `PickedUpAt` datetime(6) NULL,
    `InTransitAt` datetime(6) NULL,
    `DeliveredAt` datetime(6) NULL,
    `LabConfirmedAt` datetime(6) NULL,
    `ResultNotifiedAt` datetime(6) NULL,
    `CompletedAt` datetime(6) NULL,
    `CancelledAt` datetime(6) NULL,
    `CancelledByUserId` char(36) COLLATE ascii_general_ci NULL,
    `CancellationRole` varchar(150) CHARACTER SET utf8mb4 NULL,
    `CancellationReason` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `IsCancelled` tinyint(1) NOT NULL,
    `IsUrgent` tinyint(1) NOT NULL,
    `Remarks` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `Platform` int NOT NULL,
    `ClientActionId` varchar(64) CHARACTER SET utf8mb4 NULL,
    `IdempotencyKey` varchar(64) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_PickupRequests` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_PickupRequests_BmuRiderAssignments_BmuRiderAssignmentId` FOREIGN KEY (`BmuRiderAssignmentId`) REFERENCES `BmuRiderAssignments` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_PickupRequests_Bmus_BmuId` FOREIGN KEY (`BmuId`) REFERENCES `Bmus` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_PickupRequests_Laboratories_LaboratoryId` FOREIGN KEY (`LaboratoryId`) REFERENCES `Laboratories` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `SampleIssueFeedbacks` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `SampleTicketId` char(36) COLLATE ascii_general_ci NOT NULL,
    `SampleBarcodeId` char(36) COLLATE ascii_general_ci NULL,
    `LaboratorySampleReceivingItemId` char(36) COLLATE ascii_general_ci NULL,
    `IssueType` int NOT NULL,
    `Remarks` varchar(1000) CHARACTER SET utf8mb4 NOT NULL,
    `ReportedByUserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `ReportedAt` datetime(6) NOT NULL,
    `IsResolved` tinyint(1) NOT NULL,
    `ResolutionRemarks` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_SampleIssueFeedbacks` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_SampleIssueFeedbacks_LaboratorySampleReceivingItems_Laborato~` FOREIGN KEY (`LaboratorySampleReceivingItemId`) REFERENCES `LaboratorySampleReceivingItems` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SampleIssueFeedbacks_SampleBarcodes_SampleBarcodeId` FOREIGN KEY (`SampleBarcodeId`) REFERENCES `SampleBarcodes` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SampleIssueFeedbacks_SampleTickets_SampleTicketId` FOREIGN KEY (`SampleTicketId`) REFERENCES `SampleTickets` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `BmuRiderAssignmentHistories` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `BmuRiderAssignmentId` char(36) COLLATE ascii_general_ci NOT NULL,
    `PickupRequestId` char(36) COLLATE ascii_general_ci NULL,
    `RiderId` char(36) COLLATE ascii_general_ci NULL,
    `BmuId` char(36) COLLATE ascii_general_ci NULL,
    `LaboratoryId` char(36) COLLATE ascii_general_ci NULL,
    `OldRiderId` char(36) COLLATE ascii_general_ci NULL,
    `NewRiderId` char(36) COLLATE ascii_general_ci NULL,
    `OldStatus` varchar(64) CHARACTER SET utf8mb4 NULL,
    `NewStatus` varchar(64) CHARACTER SET utf8mb4 NULL,
    `ActionType` int NOT NULL,
    `Reason` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `PerformedByUserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `PerformedByRole` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Platform` int NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    CONSTRAINT `PK_BmuRiderAssignmentHistories` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_BmuRiderAssignmentHistories_BmuRiderAssignments_BmuRiderAssi~` FOREIGN KEY (`BmuRiderAssignmentId`) REFERENCES `BmuRiderAssignments` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_BmuRiderAssignmentHistories_PickupRequests_PickupRequestId` FOREIGN KEY (`PickupRequestId`) REFERENCES `PickupRequests` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `TaskGeoFenceLogs` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `PickupRequestId` char(36) COLLATE ascii_general_ci NULL,
    `BmuRiderAssignmentId` char(36) COLLATE ascii_general_ci NULL,
    `SampleTicketId` char(36) COLLATE ascii_general_ci NULL,
    `RiderId` char(36) COLLATE ascii_general_ci NULL,
    `EventType` int NOT NULL,
    `TargetEntityType` int NOT NULL,
    `TargetEntityId` char(36) COLLATE ascii_general_ci NOT NULL,
    `RiderLatitude` decimal(10,7) NULL,
    `RiderLongitude` decimal(10,7) NULL,
    `TargetLatitude` decimal(10,7) NULL,
    `TargetLongitude` decimal(10,7) NULL,
    `DistanceMeters` decimal(12,2) NULL,
    `AllowedRadiusMeters` decimal(12,2) NULL,
    `IsInsideGeofence` tinyint(1) NULL,
    `AccuracyMeters` decimal(12,2) NULL,
    `Platform` int NOT NULL,
    `CapturedAt` datetime(6) NOT NULL,
    `ServerReceivedAt` datetime(6) NOT NULL,
    `ValidationMessage` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    CONSTRAINT `PK_TaskGeoFenceLogs` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_TaskGeoFenceLogs_BmuRiderAssignments_BmuRiderAssignmentId` FOREIGN KEY (`BmuRiderAssignmentId`) REFERENCES `BmuRiderAssignments` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_TaskGeoFenceLogs_PickupRequests_PickupRequestId` FOREIGN KEY (`PickupRequestId`) REFERENCES `PickupRequests` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_TaskGeoFenceLogs_SampleTickets_SampleTicketId` FOREIGN KEY (`SampleTicketId`) REFERENCES `SampleTickets` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE INDEX `IX_BmuRiderAssignmentHistories_ActionType` ON `BmuRiderAssignmentHistories` (`ActionType`);

CREATE INDEX `IX_BmuRiderAssignmentHistories_BmuId` ON `BmuRiderAssignmentHistories` (`BmuId`);

CREATE INDEX `IX_BmuRiderAssignmentHistories_BmuRiderAssignmentId` ON `BmuRiderAssignmentHistories` (`BmuRiderAssignmentId`);

CREATE INDEX `IX_BmuRiderAssignmentHistories_CreatedAt` ON `BmuRiderAssignmentHistories` (`CreatedAt`);

CREATE INDEX `IX_BmuRiderAssignmentHistories_LaboratoryId` ON `BmuRiderAssignmentHistories` (`LaboratoryId`);

CREATE INDEX `IX_BmuRiderAssignmentHistories_NewRiderId` ON `BmuRiderAssignmentHistories` (`NewRiderId`);

CREATE INDEX `IX_BmuRiderAssignmentHistories_OldRiderId` ON `BmuRiderAssignmentHistories` (`OldRiderId`);

CREATE INDEX `IX_BmuRiderAssignmentHistories_PerformedByUserId` ON `BmuRiderAssignmentHistories` (`PerformedByUserId`);

CREATE INDEX `IX_BmuRiderAssignmentHistories_PickupRequestId` ON `BmuRiderAssignmentHistories` (`PickupRequestId`);

CREATE INDEX `IX_BmuRiderAssignmentHistories_RiderId` ON `BmuRiderAssignmentHistories` (`RiderId`);

CREATE INDEX `IX_GeoFenceLocations_CreatedAt` ON `GeoFenceLocations` (`CreatedAt`);

CREATE INDEX `IX_GeoFenceLocations_EntityType_EntityId_IsActive` ON `GeoFenceLocations` (`EntityType`, `EntityId`, `IsActive`);

CREATE INDEX `IX_GeoFenceLocations_IsActive` ON `GeoFenceLocations` (`IsActive`);

CREATE INDEX `IX_GeoFenceLocations_IsDeleted` ON `GeoFenceLocations` (`IsDeleted`);

CREATE INDEX `IX_OfflineActionQueue_ActionType` ON `OfflineActionQueue` (`ActionType`);

CREATE UNIQUE INDEX `IX_OfflineActionQueue_ClientActionId` ON `OfflineActionQueue` (`ClientActionId`);

CREATE INDEX `IX_OfflineActionQueue_CreatedAt` ON `OfflineActionQueue` (`CreatedAt`);

CREATE INDEX `IX_OfflineActionQueue_EntityId` ON `OfflineActionQueue` (`EntityId`);

CREATE INDEX `IX_OfflineActionQueue_EntityType` ON `OfflineActionQueue` (`EntityType`);

CREATE INDEX `IX_OfflineActionQueue_IdempotencyKey` ON `OfflineActionQueue` (`IdempotencyKey`);

CREATE INDEX `IX_OfflineActionQueue_IsActive` ON `OfflineActionQueue` (`IsActive`);

CREATE INDEX `IX_OfflineActionQueue_IsDeleted` ON `OfflineActionQueue` (`IsDeleted`);

CREATE INDEX `IX_OfflineActionQueue_Platform` ON `OfflineActionQueue` (`Platform`);

CREATE INDEX `IX_OfflineActionQueue_ServerReceivedAt` ON `OfflineActionQueue` (`ServerReceivedAt`);

CREATE INDEX `IX_OfflineActionQueue_Status_CreatedAt` ON `OfflineActionQueue` (`Status`, `CreatedAt`);

CREATE INDEX `IX_OfflineActionQueue_UserId` ON `OfflineActionQueue` (`UserId`);

CREATE INDEX `IX_PickupRequests_AssignedAt` ON `PickupRequests` (`AssignedAt`);

CREATE INDEX `IX_PickupRequests_BmuId` ON `PickupRequests` (`BmuId`);

CREATE INDEX `IX_PickupRequests_BmuRiderAssignmentId` ON `PickupRequests` (`BmuRiderAssignmentId`);

CREATE INDEX `IX_PickupRequests_CancelledAt` ON `PickupRequests` (`CancelledAt`);

CREATE INDEX `IX_PickupRequests_ClientActionId` ON `PickupRequests` (`ClientActionId`);

CREATE INDEX `IX_PickupRequests_CreatedAt` ON `PickupRequests` (`CreatedAt`);

CREATE INDEX `IX_PickupRequests_DeliveredAt` ON `PickupRequests` (`DeliveredAt`);

CREATE INDEX `IX_PickupRequests_IdempotencyKey` ON `PickupRequests` (`IdempotencyKey`);

CREATE INDEX `IX_PickupRequests_InTransitAt` ON `PickupRequests` (`InTransitAt`);

CREATE INDEX `IX_PickupRequests_IsActive` ON `PickupRequests` (`IsActive`);

CREATE INDEX `IX_PickupRequests_IsCancelled` ON `PickupRequests` (`IsCancelled`);

CREATE INDEX `IX_PickupRequests_IsDeleted` ON `PickupRequests` (`IsDeleted`);

CREATE INDEX `IX_PickupRequests_IsUrgent` ON `PickupRequests` (`IsUrgent`);

CREATE INDEX `IX_PickupRequests_LabConfirmedAt` ON `PickupRequests` (`LabConfirmedAt`);

CREATE INDEX `IX_PickupRequests_LaboratoryId` ON `PickupRequests` (`LaboratoryId`);

CREATE INDEX `IX_PickupRequests_PickedUpAt` ON `PickupRequests` (`PickedUpAt`);

CREATE INDEX `IX_PickupRequests_RequestedAt` ON `PickupRequests` (`RequestedAt`);

CREATE INDEX `IX_PickupRequests_RequestedByUserId` ON `PickupRequests` (`RequestedByUserId`);

CREATE UNIQUE INDEX `IX_PickupRequests_RequestNumber` ON `PickupRequests` (`RequestNumber`);

CREATE INDEX `IX_PickupRequests_Status` ON `PickupRequests` (`Status`);

CREATE INDEX `IX_SampleIssueFeedbacks_CreatedAt` ON `SampleIssueFeedbacks` (`CreatedAt`);

CREATE INDEX `IX_SampleIssueFeedbacks_IsActive` ON `SampleIssueFeedbacks` (`IsActive`);

CREATE INDEX `IX_SampleIssueFeedbacks_IsDeleted` ON `SampleIssueFeedbacks` (`IsDeleted`);

CREATE INDEX `IX_SampleIssueFeedbacks_IsResolved` ON `SampleIssueFeedbacks` (`IsResolved`);

CREATE INDEX `IX_SampleIssueFeedbacks_IssueType` ON `SampleIssueFeedbacks` (`IssueType`);

CREATE INDEX `IX_SampleIssueFeedbacks_LaboratorySampleReceivingItemId` ON `SampleIssueFeedbacks` (`LaboratorySampleReceivingItemId`);

CREATE INDEX `IX_SampleIssueFeedbacks_ReportedAt` ON `SampleIssueFeedbacks` (`ReportedAt`);

CREATE INDEX `IX_SampleIssueFeedbacks_ReportedByUserId` ON `SampleIssueFeedbacks` (`ReportedByUserId`);

CREATE INDEX `IX_SampleIssueFeedbacks_SampleBarcodeId` ON `SampleIssueFeedbacks` (`SampleBarcodeId`);

CREATE INDEX `IX_SampleIssueFeedbacks_SampleTicketId` ON `SampleIssueFeedbacks` (`SampleTicketId`);

CREATE INDEX `IX_TaskGeoFenceLogs_BmuRiderAssignmentId` ON `TaskGeoFenceLogs` (`BmuRiderAssignmentId`);

CREATE INDEX `IX_TaskGeoFenceLogs_CapturedAt` ON `TaskGeoFenceLogs` (`CapturedAt`);

CREATE INDEX `IX_TaskGeoFenceLogs_CreatedAt` ON `TaskGeoFenceLogs` (`CreatedAt`);

CREATE INDEX `IX_TaskGeoFenceLogs_EventType` ON `TaskGeoFenceLogs` (`EventType`);

CREATE INDEX `IX_TaskGeoFenceLogs_IsInsideGeofence` ON `TaskGeoFenceLogs` (`IsInsideGeofence`);

CREATE INDEX `IX_TaskGeoFenceLogs_PickupRequestId` ON `TaskGeoFenceLogs` (`PickupRequestId`);

CREATE INDEX `IX_TaskGeoFenceLogs_RiderId` ON `TaskGeoFenceLogs` (`RiderId`);

CREATE INDEX `IX_TaskGeoFenceLogs_SampleTicketId` ON `TaskGeoFenceLogs` (`SampleTicketId`);

CREATE INDEX `IX_TaskGeoFenceLogs_ServerReceivedAt` ON `TaskGeoFenceLogs` (`ServerReceivedAt`);

CREATE INDEX `IX_TaskGeoFenceLogs_TargetEntityId` ON `TaskGeoFenceLogs` (`TargetEntityId`);

CREATE INDEX `IX_TaskGeoFenceLogs_TargetEntityType` ON `TaskGeoFenceLogs` (`TargetEntityType`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260508212558_AddBrdV02AdditiveWorkflowFoundation', '8.0.26');

COMMIT;

