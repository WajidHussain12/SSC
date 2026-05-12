using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SSC.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBmuRiderAssignmentGeofenceSnapshotAndMileage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DeliveryAccuracyMeters",
                table: "BmuRiderAssignments",
                type: "decimal(12,2)",
                precision: 12,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DeliveryAllowedRadiusMeters",
                table: "BmuRiderAssignments",
                type: "decimal(12,2)",
                precision: 12,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DeliveryDistanceMeters",
                table: "BmuRiderAssignments",
                type: "decimal(12,2)",
                precision: 12,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "DeliveryGeoValidatedAt",
                table: "BmuRiderAssignments",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DeliveryLatitude",
                table: "BmuRiderAssignments",
                type: "decimal(10,7)",
                precision: 10,
                scale: 7,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DeliveryLongitude",
                table: "BmuRiderAssignments",
                type: "decimal(10,7)",
                precision: 10,
                scale: 7,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DeliveryOverrideUsed",
                table: "BmuRiderAssignments",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeliveryInsideGeofence",
                table: "BmuRiderAssignments",
                type: "tinyint(1)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPickupInsideGeofence",
                table: "BmuRiderAssignments",
                type: "tinyint(1)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PickupAccuracyMeters",
                table: "BmuRiderAssignments",
                type: "decimal(12,2)",
                precision: 12,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PickupAllowedRadiusMeters",
                table: "BmuRiderAssignments",
                type: "decimal(12,2)",
                precision: 12,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PickupDistanceMeters",
                table: "BmuRiderAssignments",
                type: "decimal(12,2)",
                precision: 12,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PickupGeoValidatedAt",
                table: "BmuRiderAssignments",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PickupLatitude",
                table: "BmuRiderAssignments",
                type: "decimal(10,7)",
                precision: 10,
                scale: 7,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PickupLongitude",
                table: "BmuRiderAssignments",
                type: "decimal(10,7)",
                precision: 10,
                scale: 7,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PickupOverrideUsed",
                table: "BmuRiderAssignments",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Platform",
                table: "BmuRiderAssignments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "RouteDistanceMeters",
                table: "BmuRiderAssignments",
                type: "decimal(12,2)",
                precision: 12,
                scale: 2,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_IsDeliveryInsideGeofence",
                table: "BmuRiderAssignments",
                column: "IsDeliveryInsideGeofence");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_IsPickupInsideGeofence",
                table: "BmuRiderAssignments",
                column: "IsPickupInsideGeofence");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BmuRiderAssignments_IsDeliveryInsideGeofence",
                table: "BmuRiderAssignments");

            migrationBuilder.DropIndex(
                name: "IX_BmuRiderAssignments_IsPickupInsideGeofence",
                table: "BmuRiderAssignments");

            migrationBuilder.DropColumn(
                name: "DeliveryAccuracyMeters",
                table: "BmuRiderAssignments");

            migrationBuilder.DropColumn(
                name: "DeliveryAllowedRadiusMeters",
                table: "BmuRiderAssignments");

            migrationBuilder.DropColumn(
                name: "DeliveryDistanceMeters",
                table: "BmuRiderAssignments");

            migrationBuilder.DropColumn(
                name: "DeliveryGeoValidatedAt",
                table: "BmuRiderAssignments");

            migrationBuilder.DropColumn(
                name: "DeliveryLatitude",
                table: "BmuRiderAssignments");

            migrationBuilder.DropColumn(
                name: "DeliveryLongitude",
                table: "BmuRiderAssignments");

            migrationBuilder.DropColumn(
                name: "DeliveryOverrideUsed",
                table: "BmuRiderAssignments");

            migrationBuilder.DropColumn(
                name: "IsDeliveryInsideGeofence",
                table: "BmuRiderAssignments");

            migrationBuilder.DropColumn(
                name: "IsPickupInsideGeofence",
                table: "BmuRiderAssignments");

            migrationBuilder.DropColumn(
                name: "PickupAccuracyMeters",
                table: "BmuRiderAssignments");

            migrationBuilder.DropColumn(
                name: "PickupAllowedRadiusMeters",
                table: "BmuRiderAssignments");

            migrationBuilder.DropColumn(
                name: "PickupDistanceMeters",
                table: "BmuRiderAssignments");

            migrationBuilder.DropColumn(
                name: "PickupGeoValidatedAt",
                table: "BmuRiderAssignments");

            migrationBuilder.DropColumn(
                name: "PickupLatitude",
                table: "BmuRiderAssignments");

            migrationBuilder.DropColumn(
                name: "PickupLongitude",
                table: "BmuRiderAssignments");

            migrationBuilder.DropColumn(
                name: "PickupOverrideUsed",
                table: "BmuRiderAssignments");

            migrationBuilder.DropColumn(
                name: "Platform",
                table: "BmuRiderAssignments");

            migrationBuilder.DropColumn(
                name: "RouteDistanceMeters",
                table: "BmuRiderAssignments");
        }
    }
}
