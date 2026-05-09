using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SSC.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBrdV02AdditiveWorkflowFoundation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GeoFenceLocations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    EntityType = table.Column<int>(type: "int", nullable: false),
                    EntityId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Latitude = table.Column<decimal>(type: "decimal(10,7)", precision: 10, scale: 7, nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(10,7)", precision: 10, scale: 7, nullable: false),
                    RadiusMeters = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    DeletedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeoFenceLocations", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "OfflineActionQueue",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ClientActionId = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IdempotencyKey = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Role = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Platform = table.Column<int>(type: "int", nullable: false),
                    DeviceId = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ActionType = table.Column<int>(type: "int", nullable: false),
                    EntityType = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EntityId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    PayloadJson = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CapturedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    ServerReceivedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    ProcessedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RetryCount = table.Column<int>(type: "int", nullable: false),
                    LastError = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ConflictReason = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    DeletedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfflineActionQueue", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PickupRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RequestNumber = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    BmuId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    LaboratoryId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    RequestedByUserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RequestedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    BmuRiderAssignmentId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    AssignedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    PickedUpAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    InTransitAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    DeliveredAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    LabConfirmedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    ResultNotifiedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    CompletedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    CancelledAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    CancelledByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    CancellationRole = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CancellationReason = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsCancelled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsUrgent = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Remarks = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Platform = table.Column<int>(type: "int", nullable: false),
                    ClientActionId = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IdempotencyKey = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    DeletedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PickupRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PickupRequests_BmuRiderAssignments_BmuRiderAssignmentId",
                        column: x => x.BmuRiderAssignmentId,
                        principalTable: "BmuRiderAssignments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PickupRequests_Bmus_BmuId",
                        column: x => x.BmuId,
                        principalTable: "Bmus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PickupRequests_Laboratories_LaboratoryId",
                        column: x => x.LaboratoryId,
                        principalTable: "Laboratories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SampleIssueFeedbacks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SampleTicketId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SampleBarcodeId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    LaboratorySampleReceivingItemId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    IssueType = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ReportedByUserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ReportedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    IsResolved = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ResolutionRemarks = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    DeletedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SampleIssueFeedbacks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SampleIssueFeedbacks_LaboratorySampleReceivingItems_Laborato~",
                        column: x => x.LaboratorySampleReceivingItemId,
                        principalTable: "LaboratorySampleReceivingItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleIssueFeedbacks_SampleBarcodes_SampleBarcodeId",
                        column: x => x.SampleBarcodeId,
                        principalTable: "SampleBarcodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleIssueFeedbacks_SampleTickets_SampleTicketId",
                        column: x => x.SampleTicketId,
                        principalTable: "SampleTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "BmuRiderAssignmentHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    BmuRiderAssignmentId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    PickupRequestId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    RiderId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    BmuId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    LaboratoryId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    OldRiderId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    NewRiderId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    OldStatus = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NewStatus = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ActionType = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PerformedByUserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    PerformedByRole = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Platform = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BmuRiderAssignmentHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BmuRiderAssignmentHistories_BmuRiderAssignments_BmuRiderAssi~",
                        column: x => x.BmuRiderAssignmentId,
                        principalTable: "BmuRiderAssignments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BmuRiderAssignmentHistories_PickupRequests_PickupRequestId",
                        column: x => x.PickupRequestId,
                        principalTable: "PickupRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TaskGeoFenceLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    PickupRequestId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    BmuRiderAssignmentId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    SampleTicketId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    RiderId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    EventType = table.Column<int>(type: "int", nullable: false),
                    TargetEntityType = table.Column<int>(type: "int", nullable: false),
                    TargetEntityId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RiderLatitude = table.Column<decimal>(type: "decimal(10,7)", precision: 10, scale: 7, nullable: true),
                    RiderLongitude = table.Column<decimal>(type: "decimal(10,7)", precision: 10, scale: 7, nullable: true),
                    TargetLatitude = table.Column<decimal>(type: "decimal(10,7)", precision: 10, scale: 7, nullable: true),
                    TargetLongitude = table.Column<decimal>(type: "decimal(10,7)", precision: 10, scale: 7, nullable: true),
                    DistanceMeters = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: true),
                    AllowedRadiusMeters = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: true),
                    IsInsideGeofence = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    AccuracyMeters = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: true),
                    Platform = table.Column<int>(type: "int", nullable: false),
                    CapturedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    ServerReceivedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    ValidationMessage = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskGeoFenceLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskGeoFenceLogs_BmuRiderAssignments_BmuRiderAssignmentId",
                        column: x => x.BmuRiderAssignmentId,
                        principalTable: "BmuRiderAssignments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TaskGeoFenceLogs_PickupRequests_PickupRequestId",
                        column: x => x.PickupRequestId,
                        principalTable: "PickupRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TaskGeoFenceLogs_SampleTickets_SampleTicketId",
                        column: x => x.SampleTicketId,
                        principalTable: "SampleTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentHistories_ActionType",
                table: "BmuRiderAssignmentHistories",
                column: "ActionType");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentHistories_BmuId",
                table: "BmuRiderAssignmentHistories",
                column: "BmuId");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentHistories_BmuRiderAssignmentId",
                table: "BmuRiderAssignmentHistories",
                column: "BmuRiderAssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentHistories_CreatedAt",
                table: "BmuRiderAssignmentHistories",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentHistories_LaboratoryId",
                table: "BmuRiderAssignmentHistories",
                column: "LaboratoryId");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentHistories_NewRiderId",
                table: "BmuRiderAssignmentHistories",
                column: "NewRiderId");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentHistories_OldRiderId",
                table: "BmuRiderAssignmentHistories",
                column: "OldRiderId");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentHistories_PerformedByUserId",
                table: "BmuRiderAssignmentHistories",
                column: "PerformedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentHistories_PickupRequestId",
                table: "BmuRiderAssignmentHistories",
                column: "PickupRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentHistories_RiderId",
                table: "BmuRiderAssignmentHistories",
                column: "RiderId");

            migrationBuilder.CreateIndex(
                name: "IX_GeoFenceLocations_CreatedAt",
                table: "GeoFenceLocations",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_GeoFenceLocations_EntityType_EntityId_IsActive",
                table: "GeoFenceLocations",
                columns: new[] { "EntityType", "EntityId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_GeoFenceLocations_IsActive",
                table: "GeoFenceLocations",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_GeoFenceLocations_IsDeleted",
                table: "GeoFenceLocations",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OfflineActionQueue_ActionType",
                table: "OfflineActionQueue",
                column: "ActionType");

            migrationBuilder.CreateIndex(
                name: "IX_OfflineActionQueue_ClientActionId",
                table: "OfflineActionQueue",
                column: "ClientActionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OfflineActionQueue_CreatedAt",
                table: "OfflineActionQueue",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_OfflineActionQueue_EntityId",
                table: "OfflineActionQueue",
                column: "EntityId");

            migrationBuilder.CreateIndex(
                name: "IX_OfflineActionQueue_EntityType",
                table: "OfflineActionQueue",
                column: "EntityType");

            migrationBuilder.CreateIndex(
                name: "IX_OfflineActionQueue_IdempotencyKey",
                table: "OfflineActionQueue",
                column: "IdempotencyKey");

            migrationBuilder.CreateIndex(
                name: "IX_OfflineActionQueue_IsActive",
                table: "OfflineActionQueue",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_OfflineActionQueue_IsDeleted",
                table: "OfflineActionQueue",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OfflineActionQueue_Platform",
                table: "OfflineActionQueue",
                column: "Platform");

            migrationBuilder.CreateIndex(
                name: "IX_OfflineActionQueue_ServerReceivedAt",
                table: "OfflineActionQueue",
                column: "ServerReceivedAt");

            migrationBuilder.CreateIndex(
                name: "IX_OfflineActionQueue_Status_CreatedAt",
                table: "OfflineActionQueue",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_OfflineActionQueue_UserId",
                table: "OfflineActionQueue",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_AssignedAt",
                table: "PickupRequests",
                column: "AssignedAt");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_BmuId",
                table: "PickupRequests",
                column: "BmuId");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_BmuRiderAssignmentId",
                table: "PickupRequests",
                column: "BmuRiderAssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_CancelledAt",
                table: "PickupRequests",
                column: "CancelledAt");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_ClientActionId",
                table: "PickupRequests",
                column: "ClientActionId");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_CreatedAt",
                table: "PickupRequests",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_DeliveredAt",
                table: "PickupRequests",
                column: "DeliveredAt");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_IdempotencyKey",
                table: "PickupRequests",
                column: "IdempotencyKey");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_InTransitAt",
                table: "PickupRequests",
                column: "InTransitAt");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_IsActive",
                table: "PickupRequests",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_IsCancelled",
                table: "PickupRequests",
                column: "IsCancelled");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_IsDeleted",
                table: "PickupRequests",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_IsUrgent",
                table: "PickupRequests",
                column: "IsUrgent");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_LabConfirmedAt",
                table: "PickupRequests",
                column: "LabConfirmedAt");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_LaboratoryId",
                table: "PickupRequests",
                column: "LaboratoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_PickedUpAt",
                table: "PickupRequests",
                column: "PickedUpAt");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_RequestedAt",
                table: "PickupRequests",
                column: "RequestedAt");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_RequestedByUserId",
                table: "PickupRequests",
                column: "RequestedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_RequestNumber",
                table: "PickupRequests",
                column: "RequestNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PickupRequests_Status",
                table: "PickupRequests",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_SampleIssueFeedbacks_CreatedAt",
                table: "SampleIssueFeedbacks",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SampleIssueFeedbacks_IsActive",
                table: "SampleIssueFeedbacks",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_SampleIssueFeedbacks_IsDeleted",
                table: "SampleIssueFeedbacks",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_SampleIssueFeedbacks_IsResolved",
                table: "SampleIssueFeedbacks",
                column: "IsResolved");

            migrationBuilder.CreateIndex(
                name: "IX_SampleIssueFeedbacks_IssueType",
                table: "SampleIssueFeedbacks",
                column: "IssueType");

            migrationBuilder.CreateIndex(
                name: "IX_SampleIssueFeedbacks_LaboratorySampleReceivingItemId",
                table: "SampleIssueFeedbacks",
                column: "LaboratorySampleReceivingItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleIssueFeedbacks_ReportedAt",
                table: "SampleIssueFeedbacks",
                column: "ReportedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SampleIssueFeedbacks_ReportedByUserId",
                table: "SampleIssueFeedbacks",
                column: "ReportedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleIssueFeedbacks_SampleBarcodeId",
                table: "SampleIssueFeedbacks",
                column: "SampleBarcodeId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleIssueFeedbacks_SampleTicketId",
                table: "SampleIssueFeedbacks",
                column: "SampleTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskGeoFenceLogs_BmuRiderAssignmentId",
                table: "TaskGeoFenceLogs",
                column: "BmuRiderAssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskGeoFenceLogs_CapturedAt",
                table: "TaskGeoFenceLogs",
                column: "CapturedAt");

            migrationBuilder.CreateIndex(
                name: "IX_TaskGeoFenceLogs_CreatedAt",
                table: "TaskGeoFenceLogs",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_TaskGeoFenceLogs_EventType",
                table: "TaskGeoFenceLogs",
                column: "EventType");

            migrationBuilder.CreateIndex(
                name: "IX_TaskGeoFenceLogs_IsInsideGeofence",
                table: "TaskGeoFenceLogs",
                column: "IsInsideGeofence");

            migrationBuilder.CreateIndex(
                name: "IX_TaskGeoFenceLogs_PickupRequestId",
                table: "TaskGeoFenceLogs",
                column: "PickupRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskGeoFenceLogs_RiderId",
                table: "TaskGeoFenceLogs",
                column: "RiderId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskGeoFenceLogs_SampleTicketId",
                table: "TaskGeoFenceLogs",
                column: "SampleTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskGeoFenceLogs_ServerReceivedAt",
                table: "TaskGeoFenceLogs",
                column: "ServerReceivedAt");

            migrationBuilder.CreateIndex(
                name: "IX_TaskGeoFenceLogs_TargetEntityId",
                table: "TaskGeoFenceLogs",
                column: "TargetEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskGeoFenceLogs_TargetEntityType",
                table: "TaskGeoFenceLogs",
                column: "TargetEntityType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BmuRiderAssignmentHistories");

            migrationBuilder.DropTable(
                name: "GeoFenceLocations");

            migrationBuilder.DropTable(
                name: "OfflineActionQueue");

            migrationBuilder.DropTable(
                name: "SampleIssueFeedbacks");

            migrationBuilder.DropTable(
                name: "TaskGeoFenceLogs");

            migrationBuilder.DropTable(
                name: "PickupRequests");
        }
    }
}
