CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;

ALTER DATABASE CHARACTER SET utf8mb4;

CREATE TABLE `AuditLogs` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `EntityName` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `EntityId` char(36) COLLATE ascii_general_ci NULL,
    `ActionType` int NOT NULL,
    `UserId` char(36) COLLATE ascii_general_ci NULL,
    `OccurredAt` datetime(6) NOT NULL,
    `OldValues` longtext CHARACTER SET utf8mb4 NULL,
    `NewValues` longtext CHARACTER SET utf8mb4 NULL,
    `Remarks` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `IpAddress` varchar(64) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    CONSTRAINT `PK_AuditLogs` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `Cities` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `Name` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Code` varchar(64) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_Cities` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `MedicalTests` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `Code` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Description` varchar(500) CHARACTER SET utf8mb4 NULL,
    `DefaultBottleQuantity` int NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_MedicalTests` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `NotificationTemplates` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `Code` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Type` int NOT NULL,
    `Channel` int NOT NULL,
    `SubjectTemplate` varchar(255) CHARACTER SET utf8mb4 NULL,
    `BodyTemplate` varchar(4000) CHARACTER SET utf8mb4 NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_NotificationTemplates` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `Permissions` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `Code` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Description` varchar(500) CHARACTER SET utf8mb4 NULL,
    `Module` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `IsScreenPermission` tinyint(1) NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_Permissions` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `Roles` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `Description` varchar(500) CHARACTER SET utf8mb4 NULL,
    `IsSystemRole` tinyint(1) NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedBy` varchar(100) CHARACTER SET utf8mb4 NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedBy` varchar(100) CHARACTER SET utf8mb4 NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    `Name` varchar(256) CHARACTER SET utf8mb4 NULL,
    `NormalizedName` varchar(256) CHARACTER SET utf8mb4 NULL,
    `ConcurrencyStamp` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_Roles` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `Screens` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `Code` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Module` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `AreaName` varchar(150) CHARACTER SET utf8mb4 NULL,
    `ControllerName` varchar(150) CHARACTER SET utf8mb4 NULL,
    `ActionName` varchar(150) CHARACTER SET utf8mb4 NULL,
    `Route` varchar(300) CHARACTER SET utf8mb4 NULL,
    `IconCssClass` varchar(100) CHARACTER SET utf8mb4 NULL,
    `SortOrder` int NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_Screens` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `Users` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `FullName` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedBy` varchar(100) CHARACTER SET utf8mb4 NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedBy` varchar(100) CHARACTER SET utf8mb4 NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    `UserName` varchar(256) CHARACTER SET utf8mb4 NULL,
    `NormalizedUserName` varchar(256) CHARACTER SET utf8mb4 NULL,
    `Email` varchar(256) CHARACTER SET utf8mb4 NULL,
    `NormalizedEmail` varchar(256) CHARACTER SET utf8mb4 NULL,
    `EmailConfirmed` tinyint(1) NOT NULL,
    `PasswordHash` longtext CHARACTER SET utf8mb4 NULL,
    `SecurityStamp` longtext CHARACTER SET utf8mb4 NULL,
    `ConcurrencyStamp` longtext CHARACTER SET utf8mb4 NULL,
    `PhoneNumber` varchar(30) CHARACTER SET utf8mb4 NULL,
    `PhoneNumberConfirmed` tinyint(1) NOT NULL,
    `TwoFactorEnabled` tinyint(1) NOT NULL,
    `LockoutEnd` datetime(6) NULL,
    `LockoutEnabled` tinyint(1) NOT NULL,
    `AccessFailedCount` int NOT NULL,
    CONSTRAINT `PK_Users` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `Areas` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `Name` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Code` varchar(64) CHARACTER SET utf8mb4 NULL,
    `PostalCode` varchar(20) CHARACTER SET utf8mb4 NULL,
    `CityId` char(36) COLLATE ascii_general_ci NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_Areas` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Areas_Cities_CityId` FOREIGN KEY (`CityId`) REFERENCES `Cities` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `RoleClaims` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `RoleId` char(36) COLLATE ascii_general_ci NOT NULL,
    `ClaimType` longtext CHARACTER SET utf8mb4 NULL,
    `ClaimValue` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_RoleClaims` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_RoleClaims_Roles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `Roles` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `MenuItems` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `Code` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `Title` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `IconCssClass` varchar(100) CHARACTER SET utf8mb4 NULL,
    `Route` varchar(300) CHARACTER SET utf8mb4 NULL,
    `SortOrder` int NOT NULL,
    `IsVisible` tinyint(1) NOT NULL,
    `ScreenId` char(36) COLLATE ascii_general_ci NULL,
    `ParentMenuItemId` char(36) COLLATE ascii_general_ci NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_MenuItems` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_MenuItems_MenuItems_ParentMenuItemId` FOREIGN KEY (`ParentMenuItemId`) REFERENCES `MenuItems` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_MenuItems_Screens_ScreenId` FOREIGN KEY (`ScreenId`) REFERENCES `Screens` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `RolePermissions` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `RoleId` char(36) COLLATE ascii_general_ci NOT NULL,
    `PermissionId` char(36) COLLATE ascii_general_ci NOT NULL,
    `ScreenId` char(36) COLLATE ascii_general_ci NULL,
    `Effect` int NOT NULL,
    `GrantedAt` datetime(6) NOT NULL,
    `GrantedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_RolePermissions` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_RolePermissions_Permissions_PermissionId` FOREIGN KEY (`PermissionId`) REFERENCES `Permissions` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_RolePermissions_Screens_ScreenId` FOREIGN KEY (`ScreenId`) REFERENCES `Screens` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `UserPermissions` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `UserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `PermissionId` char(36) COLLATE ascii_general_ci NOT NULL,
    `ScreenId` char(36) COLLATE ascii_general_ci NULL,
    `Effect` int NOT NULL,
    `GrantedAt` datetime(6) NOT NULL,
    `GrantedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_UserPermissions` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_UserPermissions_Permissions_PermissionId` FOREIGN KEY (`PermissionId`) REFERENCES `Permissions` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_UserPermissions_Screens_ScreenId` FOREIGN KEY (`ScreenId`) REFERENCES `Screens` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `UserClaims` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `UserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `ClaimType` longtext CHARACTER SET utf8mb4 NULL,
    `ClaimValue` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_UserClaims` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_UserClaims_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `UserLogins` (
    `LoginProvider` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `ProviderKey` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `ProviderDisplayName` longtext CHARACTER SET utf8mb4 NULL,
    `UserId` char(36) COLLATE ascii_general_ci NOT NULL,
    CONSTRAINT `PK_UserLogins` PRIMARY KEY (`LoginProvider`, `ProviderKey`),
    CONSTRAINT `FK_UserLogins_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `UserRoles` (
    `UserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `RoleId` char(36) COLLATE ascii_general_ci NOT NULL,
    CONSTRAINT `PK_UserRoles` PRIMARY KEY (`UserId`, `RoleId`),
    CONSTRAINT `FK_UserRoles_Roles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `Roles` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_UserRoles_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `UserTokens` (
    `UserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `LoginProvider` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Value` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_UserTokens` PRIMARY KEY (`UserId`, `LoginProvider`, `Name`),
    CONSTRAINT `FK_UserTokens_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `Laboratories` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `Code` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Address` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
    `ContactPersonName` varchar(150) CHARACTER SET utf8mb4 NULL,
    `ContactNumber` varchar(32) CHARACTER SET utf8mb4 NULL,
    `CityId` char(36) COLLATE ascii_general_ci NOT NULL,
    `AreaId` char(36) COLLATE ascii_general_ci NULL,
    `Latitude` decimal(10,7) NULL,
    `Longitude` decimal(10,7) NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_Laboratories` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Laboratories_Areas_AreaId` FOREIGN KEY (`AreaId`) REFERENCES `Areas` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Laboratories_Cities_CityId` FOREIGN KEY (`CityId`) REFERENCES `Cities` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `Patients` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `FullName` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Cnic` varchar(20) CHARACTER SET utf8mb4 NULL,
    `ContactNumber` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    `WhatsAppNumber` varchar(32) CHARACTER SET utf8mb4 NULL,
    `Address` varchar(500) CHARACTER SET utf8mb4 NULL,
    `Age` int NULL,
    `Gender` int NOT NULL,
    `CityId` char(36) COLLATE ascii_general_ci NULL,
    `AreaId` char(36) COLLATE ascii_general_ci NULL,
    `ExternalReference` varchar(64) CHARACTER SET utf8mb4 NULL,
    `RegisteredAt` datetime(6) NOT NULL,
    `RegisteredByUserId` char(36) COLLATE ascii_general_ci NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_Patients` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Patients_Areas_AreaId` FOREIGN KEY (`AreaId`) REFERENCES `Areas` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Patients_Cities_CityId` FOREIGN KEY (`CityId`) REFERENCES `Cities` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `Riders` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `RiderUserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `RiderType` int NOT NULL,
    `FullName` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ContactNumber` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    `WhatsAppNumber` varchar(32) CHARACTER SET utf8mb4 NULL,
    `Address` varchar(500) CHARACTER SET utf8mb4 NULL,
    `CityId` char(36) COLLATE ascii_general_ci NULL,
    `AreaId` char(36) COLLATE ascii_general_ci NULL,
    `Latitude` decimal(10,7) NULL,
    `Longitude` decimal(10,7) NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_Riders` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Riders_Areas_AreaId` FOREIGN KEY (`AreaId`) REFERENCES `Areas` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Riders_Cities_CityId` FOREIGN KEY (`CityId`) REFERENCES `Cities` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `Bmus` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `Code` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Address` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
    `ContactPersonName` varchar(150) CHARACTER SET utf8mb4 NULL,
    `ContactNumber` varchar(32) CHARACTER SET utf8mb4 NULL,
    `CityId` char(36) COLLATE ascii_general_ci NOT NULL,
    `AreaId` char(36) COLLATE ascii_general_ci NULL,
    `Latitude` decimal(10,7) NULL,
    `Longitude` decimal(10,7) NULL,
    `ConnectedLaboratoryId` char(36) COLLATE ascii_general_ci NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_Bmus` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Bmus_Areas_AreaId` FOREIGN KEY (`AreaId`) REFERENCES `Areas` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Bmus_Cities_CityId` FOREIGN KEY (`CityId`) REFERENCES `Cities` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Bmus_Laboratories_ConnectedLaboratoryId` FOREIGN KEY (`ConnectedLaboratoryId`) REFERENCES `Laboratories` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `LocationRoutes` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `BmuId` char(36) COLLATE ascii_general_ci NOT NULL,
    `LaboratoryId` char(36) COLLATE ascii_general_ci NOT NULL,
    `FromAddress` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
    `ToAddress` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
    `DistanceInKilometers` decimal(8,2) NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_LocationRoutes` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_LocationRoutes_Bmus_BmuId` FOREIGN KEY (`BmuId`) REFERENCES `Bmus` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_LocationRoutes_Laboratories_LaboratoryId` FOREIGN KEY (`LaboratoryId`) REFERENCES `Laboratories` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `RiderBmuAutoAssignmentRules` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `RiderId` char(36) COLLATE ascii_general_ci NOT NULL,
    `RiderUserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `BmuId` char(36) COLLATE ascii_general_ci NOT NULL,
    `LaboratoryId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Priority` int NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_RiderBmuAutoAssignmentRules` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_RiderBmuAutoAssignmentRules_Bmus_BmuId` FOREIGN KEY (`BmuId`) REFERENCES `Bmus` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_RiderBmuAutoAssignmentRules_Laboratories_LaboratoryId` FOREIGN KEY (`LaboratoryId`) REFERENCES `Laboratories` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_RiderBmuAutoAssignmentRules_Riders_RiderId` FOREIGN KEY (`RiderId`) REFERENCES `Riders` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `SampleTickets` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `TicketNumber` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `PatientId` char(36) COLLATE ascii_general_ci NOT NULL,
    `BmuId` char(36) COLLATE ascii_general_ci NOT NULL,
    `LaboratoryId` char(36) COLLATE ascii_general_ci NULL,
    `BmuUserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `RegistrationTime` datetime(6) NOT NULL,
    `Status` int NOT NULL,
    `CollectionStatus` int NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_SampleTickets` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_SampleTickets_Bmus_BmuId` FOREIGN KEY (`BmuId`) REFERENCES `Bmus` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SampleTickets_Laboratories_LaboratoryId` FOREIGN KEY (`LaboratoryId`) REFERENCES `Laboratories` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SampleTickets_Patients_PatientId` FOREIGN KEY (`PatientId`) REFERENCES `Patients` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `TargetDeliveryTimes` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `BmuId` char(36) COLLATE ascii_general_ci NOT NULL,
    `LaboratoryId` char(36) COLLATE ascii_general_ci NOT NULL,
    `TargetMinutes` int NOT NULL,
    `EffectiveFrom` datetime(6) NOT NULL,
    `EffectiveTo` datetime(6) NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_TargetDeliveryTimes` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_TargetDeliveryTimes_Bmus_BmuId` FOREIGN KEY (`BmuId`) REFERENCES `Bmus` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_TargetDeliveryTimes_Laboratories_LaboratoryId` FOREIGN KEY (`LaboratoryId`) REFERENCES `Laboratories` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `UserProfiles` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `UserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `UserType` int NOT NULL,
    `FullName` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Email` varchar(256) CHARACTER SET utf8mb4 NOT NULL,
    `ContactNumber` varchar(32) CHARACTER SET utf8mb4 NULL,
    `WhatsAppNumber` varchar(32) CHARACTER SET utf8mb4 NULL,
    `Address` varchar(500) CHARACTER SET utf8mb4 NULL,
    `CityId` char(36) COLLATE ascii_general_ci NULL,
    `AreaId` char(36) COLLATE ascii_general_ci NULL,
    `BmuId` char(36) COLLATE ascii_general_ci NULL,
    `LaboratoryId` char(36) COLLATE ascii_general_ci NULL,
    `RiderId` char(36) COLLATE ascii_general_ci NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_UserProfiles` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_UserProfiles_Areas_AreaId` FOREIGN KEY (`AreaId`) REFERENCES `Areas` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_UserProfiles_Bmus_BmuId` FOREIGN KEY (`BmuId`) REFERENCES `Bmus` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_UserProfiles_Cities_CityId` FOREIGN KEY (`CityId`) REFERENCES `Cities` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_UserProfiles_Laboratories_LaboratoryId` FOREIGN KEY (`LaboratoryId`) REFERENCES `Laboratories` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_UserProfiles_Riders_RiderId` FOREIGN KEY (`RiderId`) REFERENCES `Riders` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `BmuRiderAssignments` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `AssignmentNumber` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `RiderId` char(36) COLLATE ascii_general_ci NOT NULL,
    `RiderUserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `BmuId` char(36) COLLATE ascii_general_ci NOT NULL,
    `LaboratoryId` char(36) COLLATE ascii_general_ci NOT NULL,
    `AssignedByProjectManagerUserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `AssignedAt` datetime(6) NOT NULL,
    `Status` int NOT NULL,
    `IsAutoAssigned` tinyint(1) NOT NULL,
    `AutoAssignmentRuleId` char(36) COLLATE ascii_general_ci NULL,
    `StartedAt` datetime(6) NULL,
    `PickupCompletedAt` datetime(6) NULL,
    `DepartedToLabAt` datetime(6) NULL,
    `ArrivedAtLabAt` datetime(6) NULL,
    `LabConfirmedAt` datetime(6) NULL,
    `TargetDeliveryMinutes` int NULL,
    `TargetDeliveryDeadline` datetime(6) NULL,
    `TimingStatus` int NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_BmuRiderAssignments` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_BmuRiderAssignments_Bmus_BmuId` FOREIGN KEY (`BmuId`) REFERENCES `Bmus` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_BmuRiderAssignments_Laboratories_LaboratoryId` FOREIGN KEY (`LaboratoryId`) REFERENCES `Laboratories` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_BmuRiderAssignments_RiderBmuAutoAssignmentRules_AutoAssignme~` FOREIGN KEY (`AutoAssignmentRuleId`) REFERENCES `RiderBmuAutoAssignmentRules` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_BmuRiderAssignments_Riders_RiderId` FOREIGN KEY (`RiderId`) REFERENCES `Riders` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `PatientTests` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `PatientId` char(36) COLLATE ascii_general_ci NOT NULL,
    `SampleTicketId` char(36) COLLATE ascii_general_ci NOT NULL,
    `MedicalTestId` char(36) COLLATE ascii_general_ci NOT NULL,
    `ReportStatus` int NOT NULL,
    `IsReportRequired` tinyint(1) NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_PatientTests` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_PatientTests_MedicalTests_MedicalTestId` FOREIGN KEY (`MedicalTestId`) REFERENCES `MedicalTests` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_PatientTests_Patients_PatientId` FOREIGN KEY (`PatientId`) REFERENCES `Patients` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_PatientTests_SampleTickets_SampleTicketId` FOREIGN KEY (`SampleTicketId`) REFERENCES `SampleTickets` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `SampleBottles` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `SampleTicketId` char(36) COLLATE ascii_general_ci NOT NULL,
    `MedicalTestId` char(36) COLLATE ascii_general_ci NULL,
    `BottleNumber` int NOT NULL,
    `CollectionStatus` int NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_SampleBottles` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_SampleBottles_MedicalTests_MedicalTestId` FOREIGN KEY (`MedicalTestId`) REFERENCES `MedicalTests` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SampleBottles_SampleTickets_SampleTicketId` FOREIGN KEY (`SampleTicketId`) REFERENCES `SampleTickets` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `SampleCollectionConfirmations` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `SampleTicketId` char(36) COLLATE ascii_general_ci NOT NULL,
    `ConfirmedByUserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `ConfirmedAt` datetime(6) NOT NULL,
    `Status` int NOT NULL,
    `Remarks` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_SampleCollectionConfirmations` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_SampleCollectionConfirmations_SampleTickets_SampleTicketId` FOREIGN KEY (`SampleTicketId`) REFERENCES `SampleTickets` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `SampleStatusHistories` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `SampleTicketId` char(36) COLLATE ascii_general_ci NOT NULL,
    `OldStatus` int NULL,
    `NewStatus` int NOT NULL,
    `ChangedByUserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `ChangedAt` datetime(6) NOT NULL,
    `Remarks` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    CONSTRAINT `PK_SampleStatusHistories` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_SampleStatusHistories_SampleTickets_SampleTicketId` FOREIGN KEY (`SampleTicketId`) REFERENCES `SampleTickets` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `LaboratorySampleReceivings` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `ReceivingNumber` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `LaboratoryId` char(36) COLLATE ascii_general_ci NOT NULL,
    `BmuRiderAssignmentId` char(36) COLLATE ascii_general_ci NULL,
    `RiderId` char(36) COLLATE ascii_general_ci NULL,
    `RiderUserId` char(36) COLLATE ascii_general_ci NULL,
    `ReceivedByUserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `ReceivedAt` datetime(6) NOT NULL,
    `Status` int NOT NULL,
    `Remarks` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_LaboratorySampleReceivings` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_LaboratorySampleReceivings_BmuRiderAssignments_BmuRiderAssig~` FOREIGN KEY (`BmuRiderAssignmentId`) REFERENCES `BmuRiderAssignments` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_LaboratorySampleReceivings_Laboratories_LaboratoryId` FOREIGN KEY (`LaboratoryId`) REFERENCES `Laboratories` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_LaboratorySampleReceivings_Riders_RiderId` FOREIGN KEY (`RiderId`) REFERENCES `Riders` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `RiderJourneys` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `BmuRiderAssignmentId` char(36) COLLATE ascii_general_ci NOT NULL,
    `RiderId` char(36) COLLATE ascii_general_ci NOT NULL,
    `RiderUserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Status` int NOT NULL,
    `StartedAt` datetime(6) NULL,
    `DeliveredByRiderAt` datetime(6) NULL,
    `LabConfirmedAt` datetime(6) NULL,
    `TargetMinutes` int NULL,
    `DurationMinutes` int NULL,
    `TimingStatus` int NOT NULL,
    `Remarks` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_RiderJourneys` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_RiderJourneys_BmuRiderAssignments_BmuRiderAssignmentId` FOREIGN KEY (`BmuRiderAssignmentId`) REFERENCES `BmuRiderAssignments` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_RiderJourneys_Riders_RiderId` FOREIGN KEY (`RiderId`) REFERENCES `Riders` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `SampleBarcodes` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `SampleTicketId` char(36) COLLATE ascii_general_ci NOT NULL,
    `PatientId` char(36) COLLATE ascii_general_ci NOT NULL,
    `SampleBottleId` char(36) COLLATE ascii_general_ci NULL,
    `BarcodeValue` varchar(128) CHARACTER SET utf8mb4 NOT NULL,
    `CNNumber` varchar(128) CHARACTER SET utf8mb4 NOT NULL,
    `BarcodeStatus` int NOT NULL,
    `CurrentSampleStatus` int NOT NULL,
    `IsUsed` tinyint(1) NOT NULL,
    `UsedByBmuUserId` char(36) COLLATE ascii_general_ci NULL,
    `UsedAt` datetime(6) NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_SampleBarcodes` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_SampleBarcodes_Patients_PatientId` FOREIGN KEY (`PatientId`) REFERENCES `Patients` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SampleBarcodes_SampleBottles_SampleBottleId` FOREIGN KEY (`SampleBottleId`) REFERENCES `SampleBottles` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SampleBarcodes_SampleTickets_SampleTicketId` FOREIGN KEY (`SampleTicketId`) REFERENCES `SampleTickets` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `RiderDeliveryConfirmations` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `BmuRiderAssignmentId` char(36) COLLATE ascii_general_ci NOT NULL,
    `RiderJourneyId` char(36) COLLATE ascii_general_ci NULL,
    `RiderId` char(36) COLLATE ascii_general_ci NOT NULL,
    `RiderUserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `DeliveredAt` datetime(6) NOT NULL,
    `LabRepresentativeName` varchar(150) CHARACTER SET utf8mb4 NULL,
    `Remarks` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_RiderDeliveryConfirmations` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_RiderDeliveryConfirmations_BmuRiderAssignments_BmuRiderAssig~` FOREIGN KEY (`BmuRiderAssignmentId`) REFERENCES `BmuRiderAssignments` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_RiderDeliveryConfirmations_RiderJourneys_RiderJourneyId` FOREIGN KEY (`RiderJourneyId`) REFERENCES `RiderJourneys` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_RiderDeliveryConfirmations_Riders_RiderId` FOREIGN KEY (`RiderId`) REFERENCES `Riders` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `RiderJourneyTrackings` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `RiderJourneyId` char(36) COLLATE ascii_general_ci NOT NULL,
    `TrackedAt` datetime(6) NOT NULL,
    `Latitude` decimal(10,7) NULL,
    `Longitude` decimal(10,7) NULL,
    `Remarks` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    CONSTRAINT `PK_RiderJourneyTrackings` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_RiderJourneyTrackings_RiderJourneys_RiderJourneyId` FOREIGN KEY (`RiderJourneyId`) REFERENCES `RiderJourneys` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `BmuRiderAssignmentItems` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `BmuRiderAssignmentId` char(36) COLLATE ascii_general_ci NOT NULL,
    `SampleTicketId` char(36) COLLATE ascii_general_ci NOT NULL,
    `SampleBarcodeId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Status` int NOT NULL,
    `PickupScannedAt` datetime(6) NULL,
    `LabReceivedAt` datetime(6) NULL,
    `Remarks` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_BmuRiderAssignmentItems` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_BmuRiderAssignmentItems_BmuRiderAssignments_BmuRiderAssignme~` FOREIGN KEY (`BmuRiderAssignmentId`) REFERENCES `BmuRiderAssignments` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_BmuRiderAssignmentItems_SampleBarcodes_SampleBarcodeId` FOREIGN KEY (`SampleBarcodeId`) REFERENCES `SampleBarcodes` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_BmuRiderAssignmentItems_SampleTickets_SampleTicketId` FOREIGN KEY (`SampleTicketId`) REFERENCES `SampleTickets` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `LaboratorySampleReceivingItems` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `LaboratorySampleReceivingId` char(36) COLLATE ascii_general_ci NOT NULL,
    `SampleTicketId` char(36) COLLATE ascii_general_ci NOT NULL,
    `SampleBarcodeId` char(36) COLLATE ascii_general_ci NOT NULL,
    `BarcodeValue` varchar(128) CHARACTER SET utf8mb4 NOT NULL,
    `CNNumber` varchar(128) CHARACTER SET utf8mb4 NOT NULL,
    `Condition` int NOT NULL,
    `ReceivedAt` datetime(6) NULL,
    `ReceivedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `Remarks` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_LaboratorySampleReceivingItems` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_LaboratorySampleReceivingItems_LaboratorySampleReceivings_La~` FOREIGN KEY (`LaboratorySampleReceivingId`) REFERENCES `LaboratorySampleReceivings` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_LaboratorySampleReceivingItems_SampleBarcodes_SampleBarcodeId` FOREIGN KEY (`SampleBarcodeId`) REFERENCES `SampleBarcodes` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_LaboratorySampleReceivingItems_SampleTickets_SampleTicketId` FOREIGN KEY (`SampleTicketId`) REFERENCES `SampleTickets` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `LabReports` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `ReportNumber` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `PatientId` char(36) COLLATE ascii_general_ci NOT NULL,
    `SampleTicketId` char(36) COLLATE ascii_general_ci NOT NULL,
    `SampleBarcodeId` char(36) COLLATE ascii_general_ci NULL,
    `LaboratoryId` char(36) COLLATE ascii_general_ci NOT NULL,
    `Status` int NOT NULL,
    `MarkedReadyByUserId` char(36) COLLATE ascii_general_ci NULL,
    `MarkedReadyAt` datetime(6) NULL,
    `IsFinalized` tinyint(1) NOT NULL,
    `FinalizedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `FinalizedAt` datetime(6) NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_LabReports` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_LabReports_Laboratories_LaboratoryId` FOREIGN KEY (`LaboratoryId`) REFERENCES `Laboratories` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_LabReports_Patients_PatientId` FOREIGN KEY (`PatientId`) REFERENCES `Patients` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_LabReports_SampleBarcodes_SampleBarcodeId` FOREIGN KEY (`SampleBarcodeId`) REFERENCES `SampleBarcodes` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_LabReports_SampleTickets_SampleTicketId` FOREIGN KEY (`SampleTicketId`) REFERENCES `SampleTickets` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `SampleBarcodeScanHistories` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `SampleBarcodeId` char(36) COLLATE ascii_general_ci NOT NULL,
    `SampleTicketId` char(36) COLLATE ascii_general_ci NOT NULL,
    `BarcodeValue` varchar(128) CHARACTER SET utf8mb4 NOT NULL,
    `CNNumber` varchar(128) CHARACTER SET utf8mb4 NOT NULL,
    `ScanStage` int NOT NULL,
    `ScanSource` int NOT NULL,
    `ScanResult` int NOT NULL,
    `ScannedByUserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `RiderId` char(36) COLLATE ascii_general_ci NULL,
    `BmuId` char(36) COLLATE ascii_general_ci NULL,
    `LaboratoryId` char(36) COLLATE ascii_general_ci NULL,
    `ScannedAt` datetime(6) NOT NULL,
    `DeviceIdentifier` varchar(150) CHARACTER SET utf8mb4 NULL,
    `Remarks` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    CONSTRAINT `PK_SampleBarcodeScanHistories` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_SampleBarcodeScanHistories_Bmus_BmuId` FOREIGN KEY (`BmuId`) REFERENCES `Bmus` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SampleBarcodeScanHistories_Laboratories_LaboratoryId` FOREIGN KEY (`LaboratoryId`) REFERENCES `Laboratories` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SampleBarcodeScanHistories_Riders_RiderId` FOREIGN KEY (`RiderId`) REFERENCES `Riders` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SampleBarcodeScanHistories_SampleBarcodes_SampleBarcodeId` FOREIGN KEY (`SampleBarcodeId`) REFERENCES `SampleBarcodes` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SampleBarcodeScanHistories_SampleTickets_SampleTicketId` FOREIGN KEY (`SampleTicketId`) REFERENCES `SampleTickets` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `LabReportStatusHistories` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `LabReportId` char(36) COLLATE ascii_general_ci NOT NULL,
    `OldStatus` int NULL,
    `NewStatus` int NOT NULL,
    `ChangedByUserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `ChangedAt` datetime(6) NOT NULL,
    `Remarks` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    CONSTRAINT `PK_LabReportStatusHistories` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_LabReportStatusHistories_LabReports_LabReportId` FOREIGN KEY (`LabReportId`) REFERENCES `LabReports` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `LabReportTests` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `LabReportId` char(36) COLLATE ascii_general_ci NOT NULL,
    `PatientTestId` char(36) COLLATE ascii_general_ci NOT NULL,
    `MedicalTestId` char(36) COLLATE ascii_general_ci NOT NULL,
    `IsReady` tinyint(1) NOT NULL,
    `ReadyAt` datetime(6) NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_LabReportTests` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_LabReportTests_LabReports_LabReportId` FOREIGN KEY (`LabReportId`) REFERENCES `LabReports` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_LabReportTests_MedicalTests_MedicalTestId` FOREIGN KEY (`MedicalTestId`) REFERENCES `MedicalTests` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_LabReportTests_PatientTests_PatientTestId` FOREIGN KEY (`PatientTestId`) REFERENCES `PatientTests` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `LabReportUploads` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `LabReportId` char(36) COLLATE ascii_general_ci NOT NULL,
    `FileStorageType` int NOT NULL,
    `UploadSource` int NOT NULL,
    `FileName` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `OriginalFileName` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `FilePath` varchar(700) CHARACTER SET utf8mb4 NOT NULL,
    `ContentType` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `FileSize` bigint NOT NULL,
    `UploadedByUserId` char(36) COLLATE ascii_general_ci NOT NULL,
    `UploadedAt` datetime(6) NOT NULL,
    `IsFinal` tinyint(1) NOT NULL,
    `ReplacedByLabReportUploadId` char(36) COLLATE ascii_general_ci NULL,
    `ReplacementReason` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `UpdatedAt` datetime(6) NULL,
    `UpdatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `DeletedAt` datetime(6) NULL,
    `DeletedByUserId` char(36) COLLATE ascii_general_ci NULL,
    `IsActive` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_LabReportUploads` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_LabReportUploads_LabReportUploads_ReplacedByLabReportUploadId` FOREIGN KEY (`ReplacedByLabReportUploadId`) REFERENCES `LabReportUploads` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_LabReportUploads_LabReports_LabReportId` FOREIGN KEY (`LabReportId`) REFERENCES `LabReports` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `SmsNotificationLogs` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `PatientId` char(36) COLLATE ascii_general_ci NULL,
    `SampleTicketId` char(36) COLLATE ascii_general_ci NULL,
    `LabReportId` char(36) COLLATE ascii_general_ci NULL,
    `Recipient` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    `Message` varchar(2000) CHARACTER SET utf8mb4 NOT NULL,
    `Type` int NOT NULL,
    `Channel` int NOT NULL,
    `Status` int NOT NULL,
    `ProviderResponse` varchar(2000) CHARACTER SET utf8mb4 NULL,
    `ErrorMessage` varchar(2000) CHARACTER SET utf8mb4 NULL,
    `RetryCount` int NOT NULL,
    `SentAt` datetime(6) NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    CONSTRAINT `PK_SmsNotificationLogs` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_SmsNotificationLogs_LabReports_LabReportId` FOREIGN KEY (`LabReportId`) REFERENCES `LabReports` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SmsNotificationLogs_Patients_PatientId` FOREIGN KEY (`PatientId`) REFERENCES `Patients` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SmsNotificationLogs_SampleTickets_SampleTicketId` FOREIGN KEY (`SampleTicketId`) REFERENCES `SampleTickets` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `WhatsAppNotificationLogs` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `PatientId` char(36) COLLATE ascii_general_ci NULL,
    `SampleTicketId` char(36) COLLATE ascii_general_ci NULL,
    `LabReportId` char(36) COLLATE ascii_general_ci NULL,
    `Recipient` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    `Message` varchar(2000) CHARACTER SET utf8mb4 NOT NULL,
    `AttachmentPath` varchar(700) CHARACTER SET utf8mb4 NULL,
    `Type` int NOT NULL,
    `Channel` int NOT NULL,
    `Status` int NOT NULL,
    `ProviderResponse` varchar(2000) CHARACTER SET utf8mb4 NULL,
    `ErrorMessage` varchar(2000) CHARACTER SET utf8mb4 NULL,
    `RetryCount` int NOT NULL,
    `SentAt` datetime(6) NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `CreatedByUserId` char(36) COLLATE ascii_general_ci NULL,
    CONSTRAINT `PK_WhatsAppNotificationLogs` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_WhatsAppNotificationLogs_LabReports_LabReportId` FOREIGN KEY (`LabReportId`) REFERENCES `LabReports` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_WhatsAppNotificationLogs_Patients_PatientId` FOREIGN KEY (`PatientId`) REFERENCES `Patients` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_WhatsAppNotificationLogs_SampleTickets_SampleTicketId` FOREIGN KEY (`SampleTicketId`) REFERENCES `SampleTickets` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE INDEX `IX_Areas_CityId` ON `Areas` (`CityId`);

CREATE INDEX `IX_Areas_CityId_Name` ON `Areas` (`CityId`, `Name`);

CREATE INDEX `IX_Areas_CreatedAt` ON `Areas` (`CreatedAt`);

CREATE INDEX `IX_Areas_IsActive` ON `Areas` (`IsActive`);

CREATE INDEX `IX_Areas_IsDeleted` ON `Areas` (`IsDeleted`);

CREATE INDEX `IX_AuditLogs_ActionType` ON `AuditLogs` (`ActionType`);

CREATE INDEX `IX_AuditLogs_CreatedAt` ON `AuditLogs` (`CreatedAt`);

CREATE INDEX `IX_AuditLogs_EntityId` ON `AuditLogs` (`EntityId`);

CREATE INDEX `IX_AuditLogs_EntityName` ON `AuditLogs` (`EntityName`);

CREATE INDEX `IX_AuditLogs_OccurredAt` ON `AuditLogs` (`OccurredAt`);

CREATE INDEX `IX_AuditLogs_UserId` ON `AuditLogs` (`UserId`);

CREATE INDEX `IX_BmuRiderAssignmentItems_BmuRiderAssignmentId` ON `BmuRiderAssignmentItems` (`BmuRiderAssignmentId`);

CREATE UNIQUE INDEX `IX_BmuRiderAssignmentItems_BmuRiderAssignmentId_SampleBarcodeId` ON `BmuRiderAssignmentItems` (`BmuRiderAssignmentId`, `SampleBarcodeId`);

CREATE INDEX `IX_BmuRiderAssignmentItems_CreatedAt` ON `BmuRiderAssignmentItems` (`CreatedAt`);

CREATE INDEX `IX_BmuRiderAssignmentItems_IsActive` ON `BmuRiderAssignmentItems` (`IsActive`);

CREATE INDEX `IX_BmuRiderAssignmentItems_IsDeleted` ON `BmuRiderAssignmentItems` (`IsDeleted`);

CREATE INDEX `IX_BmuRiderAssignmentItems_LabReceivedAt` ON `BmuRiderAssignmentItems` (`LabReceivedAt`);

CREATE INDEX `IX_BmuRiderAssignmentItems_PickupScannedAt` ON `BmuRiderAssignmentItems` (`PickupScannedAt`);

CREATE INDEX `IX_BmuRiderAssignmentItems_SampleBarcodeId` ON `BmuRiderAssignmentItems` (`SampleBarcodeId`);

CREATE INDEX `IX_BmuRiderAssignmentItems_SampleTicketId` ON `BmuRiderAssignmentItems` (`SampleTicketId`);

CREATE INDEX `IX_BmuRiderAssignmentItems_Status` ON `BmuRiderAssignmentItems` (`Status`);

CREATE INDEX `IX_BmuRiderAssignments_ArrivedAtLabAt` ON `BmuRiderAssignments` (`ArrivedAtLabAt`);

CREATE INDEX `IX_BmuRiderAssignments_AssignedAt` ON `BmuRiderAssignments` (`AssignedAt`);

CREATE INDEX `IX_BmuRiderAssignments_AssignedByProjectManagerUserId` ON `BmuRiderAssignments` (`AssignedByProjectManagerUserId`);

CREATE UNIQUE INDEX `IX_BmuRiderAssignments_AssignmentNumber` ON `BmuRiderAssignments` (`AssignmentNumber`);

CREATE INDEX `IX_BmuRiderAssignments_AutoAssignmentRuleId` ON `BmuRiderAssignments` (`AutoAssignmentRuleId`);

CREATE INDEX `IX_BmuRiderAssignments_BmuId` ON `BmuRiderAssignments` (`BmuId`);

CREATE INDEX `IX_BmuRiderAssignments_CreatedAt` ON `BmuRiderAssignments` (`CreatedAt`);

CREATE INDEX `IX_BmuRiderAssignments_DepartedToLabAt` ON `BmuRiderAssignments` (`DepartedToLabAt`);

CREATE INDEX `IX_BmuRiderAssignments_IsActive` ON `BmuRiderAssignments` (`IsActive`);

CREATE INDEX `IX_BmuRiderAssignments_IsAutoAssigned` ON `BmuRiderAssignments` (`IsAutoAssigned`);

CREATE INDEX `IX_BmuRiderAssignments_IsDeleted` ON `BmuRiderAssignments` (`IsDeleted`);

CREATE INDEX `IX_BmuRiderAssignments_LabConfirmedAt` ON `BmuRiderAssignments` (`LabConfirmedAt`);

CREATE INDEX `IX_BmuRiderAssignments_LaboratoryId` ON `BmuRiderAssignments` (`LaboratoryId`);

CREATE INDEX `IX_BmuRiderAssignments_RiderId` ON `BmuRiderAssignments` (`RiderId`);

CREATE INDEX `IX_BmuRiderAssignments_RiderUserId` ON `BmuRiderAssignments` (`RiderUserId`);

CREATE INDEX `IX_BmuRiderAssignments_Status` ON `BmuRiderAssignments` (`Status`);

CREATE INDEX `IX_BmuRiderAssignments_TargetDeliveryDeadline` ON `BmuRiderAssignments` (`TargetDeliveryDeadline`);

CREATE INDEX `IX_BmuRiderAssignments_TimingStatus` ON `BmuRiderAssignments` (`TimingStatus`);

CREATE INDEX `IX_Bmus_AreaId` ON `Bmus` (`AreaId`);

CREATE INDEX `IX_Bmus_CityId` ON `Bmus` (`CityId`);

CREATE UNIQUE INDEX `IX_Bmus_Code` ON `Bmus` (`Code`);

CREATE INDEX `IX_Bmus_ConnectedLaboratoryId` ON `Bmus` (`ConnectedLaboratoryId`);

CREATE INDEX `IX_Bmus_CreatedAt` ON `Bmus` (`CreatedAt`);

CREATE INDEX `IX_Bmus_IsActive` ON `Bmus` (`IsActive`);

CREATE INDEX `IX_Bmus_IsDeleted` ON `Bmus` (`IsDeleted`);

CREATE UNIQUE INDEX `IX_Cities_Code` ON `Cities` (`Code`);

CREATE INDEX `IX_Cities_CreatedAt` ON `Cities` (`CreatedAt`);

CREATE INDEX `IX_Cities_IsActive` ON `Cities` (`IsActive`);

CREATE INDEX `IX_Cities_IsDeleted` ON `Cities` (`IsDeleted`);

CREATE INDEX `IX_Cities_Name` ON `Cities` (`Name`);

CREATE INDEX `IX_Laboratories_AreaId` ON `Laboratories` (`AreaId`);

CREATE INDEX `IX_Laboratories_CityId` ON `Laboratories` (`CityId`);

CREATE UNIQUE INDEX `IX_Laboratories_Code` ON `Laboratories` (`Code`);

CREATE INDEX `IX_Laboratories_CreatedAt` ON `Laboratories` (`CreatedAt`);

CREATE INDEX `IX_Laboratories_IsActive` ON `Laboratories` (`IsActive`);

CREATE INDEX `IX_Laboratories_IsDeleted` ON `Laboratories` (`IsDeleted`);

CREATE INDEX `IX_LaboratorySampleReceivingItems_BarcodeValue` ON `LaboratorySampleReceivingItems` (`BarcodeValue`);

CREATE INDEX `IX_LaboratorySampleReceivingItems_CNNumber` ON `LaboratorySampleReceivingItems` (`CNNumber`);

CREATE INDEX `IX_LaboratorySampleReceivingItems_Condition` ON `LaboratorySampleReceivingItems` (`Condition`);

CREATE INDEX `IX_LaboratorySampleReceivingItems_CreatedAt` ON `LaboratorySampleReceivingItems` (`CreatedAt`);

CREATE INDEX `IX_LaboratorySampleReceivingItems_IsActive` ON `LaboratorySampleReceivingItems` (`IsActive`);

CREATE INDEX `IX_LaboratorySampleReceivingItems_IsDeleted` ON `LaboratorySampleReceivingItems` (`IsDeleted`);

CREATE INDEX `IX_LaboratorySampleReceivingItems_LaboratorySampleReceivingId` ON `LaboratorySampleReceivingItems` (`LaboratorySampleReceivingId`);

CREATE UNIQUE INDEX `IX_LaboratorySampleReceivingItems_LaboratorySampleReceivingId_S~` ON `LaboratorySampleReceivingItems` (`LaboratorySampleReceivingId`, `SampleBarcodeId`);

CREATE INDEX `IX_LaboratorySampleReceivingItems_ReceivedAt` ON `LaboratorySampleReceivingItems` (`ReceivedAt`);

CREATE INDEX `IX_LaboratorySampleReceivingItems_ReceivedByUserId` ON `LaboratorySampleReceivingItems` (`ReceivedByUserId`);

CREATE INDEX `IX_LaboratorySampleReceivingItems_SampleBarcodeId` ON `LaboratorySampleReceivingItems` (`SampleBarcodeId`);

CREATE INDEX `IX_LaboratorySampleReceivingItems_SampleTicketId` ON `LaboratorySampleReceivingItems` (`SampleTicketId`);

CREATE INDEX `IX_LaboratorySampleReceivings_BmuRiderAssignmentId` ON `LaboratorySampleReceivings` (`BmuRiderAssignmentId`);

CREATE INDEX `IX_LaboratorySampleReceivings_CreatedAt` ON `LaboratorySampleReceivings` (`CreatedAt`);

CREATE INDEX `IX_LaboratorySampleReceivings_IsActive` ON `LaboratorySampleReceivings` (`IsActive`);

CREATE INDEX `IX_LaboratorySampleReceivings_IsDeleted` ON `LaboratorySampleReceivings` (`IsDeleted`);

CREATE INDEX `IX_LaboratorySampleReceivings_LaboratoryId` ON `LaboratorySampleReceivings` (`LaboratoryId`);

CREATE INDEX `IX_LaboratorySampleReceivings_ReceivedAt` ON `LaboratorySampleReceivings` (`ReceivedAt`);

CREATE INDEX `IX_LaboratorySampleReceivings_ReceivedByUserId` ON `LaboratorySampleReceivings` (`ReceivedByUserId`);

CREATE UNIQUE INDEX `IX_LaboratorySampleReceivings_ReceivingNumber` ON `LaboratorySampleReceivings` (`ReceivingNumber`);

CREATE INDEX `IX_LaboratorySampleReceivings_RiderId` ON `LaboratorySampleReceivings` (`RiderId`);

CREATE INDEX `IX_LaboratorySampleReceivings_Status` ON `LaboratorySampleReceivings` (`Status`);

CREATE INDEX `IX_LabReports_CreatedAt` ON `LabReports` (`CreatedAt`);

CREATE INDEX `IX_LabReports_IsActive` ON `LabReports` (`IsActive`);

CREATE INDEX `IX_LabReports_IsDeleted` ON `LabReports` (`IsDeleted`);

CREATE INDEX `IX_LabReports_LaboratoryId` ON `LabReports` (`LaboratoryId`);

CREATE INDEX `IX_LabReports_MarkedReadyAt` ON `LabReports` (`MarkedReadyAt`);

CREATE INDEX `IX_LabReports_PatientId` ON `LabReports` (`PatientId`);

CREATE UNIQUE INDEX `IX_LabReports_ReportNumber` ON `LabReports` (`ReportNumber`);

CREATE INDEX `IX_LabReports_SampleBarcodeId` ON `LabReports` (`SampleBarcodeId`);

CREATE UNIQUE INDEX `IX_LabReports_SampleTicketId` ON `LabReports` (`SampleTicketId`);

CREATE INDEX `IX_LabReports_Status` ON `LabReports` (`Status`);

CREATE INDEX `IX_LabReportStatusHistories_ChangedAt` ON `LabReportStatusHistories` (`ChangedAt`);

CREATE INDEX `IX_LabReportStatusHistories_CreatedAt` ON `LabReportStatusHistories` (`CreatedAt`);

CREATE INDEX `IX_LabReportStatusHistories_LabReportId` ON `LabReportStatusHistories` (`LabReportId`);

CREATE INDEX `IX_LabReportStatusHistories_NewStatus` ON `LabReportStatusHistories` (`NewStatus`);

CREATE INDEX `IX_LabReportTests_CreatedAt` ON `LabReportTests` (`CreatedAt`);

CREATE INDEX `IX_LabReportTests_IsActive` ON `LabReportTests` (`IsActive`);

CREATE INDEX `IX_LabReportTests_IsDeleted` ON `LabReportTests` (`IsDeleted`);

CREATE INDEX `IX_LabReportTests_LabReportId` ON `LabReportTests` (`LabReportId`);

CREATE UNIQUE INDEX `IX_LabReportTests_LabReportId_MedicalTestId` ON `LabReportTests` (`LabReportId`, `MedicalTestId`);

CREATE INDEX `IX_LabReportTests_MedicalTestId` ON `LabReportTests` (`MedicalTestId`);

CREATE INDEX `IX_LabReportTests_PatientTestId` ON `LabReportTests` (`PatientTestId`);

CREATE INDEX `IX_LabReportUploads_CreatedAt` ON `LabReportUploads` (`CreatedAt`);

CREATE INDEX `IX_LabReportUploads_IsActive` ON `LabReportUploads` (`IsActive`);

CREATE INDEX `IX_LabReportUploads_IsDeleted` ON `LabReportUploads` (`IsDeleted`);

CREATE INDEX `IX_LabReportUploads_IsFinal` ON `LabReportUploads` (`IsFinal`);

CREATE INDEX `IX_LabReportUploads_LabReportId` ON `LabReportUploads` (`LabReportId`);

CREATE INDEX `IX_LabReportUploads_ReplacedByLabReportUploadId` ON `LabReportUploads` (`ReplacedByLabReportUploadId`);

CREATE INDEX `IX_LabReportUploads_UploadedAt` ON `LabReportUploads` (`UploadedAt`);

CREATE INDEX `IX_LabReportUploads_UploadedByUserId` ON `LabReportUploads` (`UploadedByUserId`);

CREATE INDEX `IX_LocationRoutes_BmuId` ON `LocationRoutes` (`BmuId`);

CREATE INDEX `IX_LocationRoutes_CreatedAt` ON `LocationRoutes` (`CreatedAt`);

CREATE INDEX `IX_LocationRoutes_IsActive` ON `LocationRoutes` (`IsActive`);

CREATE INDEX `IX_LocationRoutes_IsDeleted` ON `LocationRoutes` (`IsDeleted`);

CREATE INDEX `IX_LocationRoutes_LaboratoryId` ON `LocationRoutes` (`LaboratoryId`);

CREATE UNIQUE INDEX `IX_MedicalTests_Code` ON `MedicalTests` (`Code`);

CREATE INDEX `IX_MedicalTests_CreatedAt` ON `MedicalTests` (`CreatedAt`);

CREATE INDEX `IX_MedicalTests_IsActive` ON `MedicalTests` (`IsActive`);

CREATE INDEX `IX_MedicalTests_IsDeleted` ON `MedicalTests` (`IsDeleted`);

CREATE INDEX `IX_MedicalTests_Name` ON `MedicalTests` (`Name`);

CREATE UNIQUE INDEX `IX_MenuItems_Code` ON `MenuItems` (`Code`);

CREATE INDEX `IX_MenuItems_CreatedAt` ON `MenuItems` (`CreatedAt`);

CREATE INDEX `IX_MenuItems_IsActive` ON `MenuItems` (`IsActive`);

CREATE INDEX `IX_MenuItems_IsDeleted` ON `MenuItems` (`IsDeleted`);

CREATE INDEX `IX_MenuItems_ParentMenuItemId` ON `MenuItems` (`ParentMenuItemId`);

CREATE INDEX `IX_MenuItems_ScreenId` ON `MenuItems` (`ScreenId`);

CREATE UNIQUE INDEX `IX_NotificationTemplates_Code` ON `NotificationTemplates` (`Code`);

CREATE INDEX `IX_NotificationTemplates_CreatedAt` ON `NotificationTemplates` (`CreatedAt`);

CREATE INDEX `IX_NotificationTemplates_IsActive` ON `NotificationTemplates` (`IsActive`);

CREATE INDEX `IX_NotificationTemplates_IsDeleted` ON `NotificationTemplates` (`IsDeleted`);

CREATE INDEX `IX_NotificationTemplates_Type_Channel` ON `NotificationTemplates` (`Type`, `Channel`);

CREATE INDEX `IX_Patients_AreaId` ON `Patients` (`AreaId`);

CREATE INDEX `IX_Patients_CityId` ON `Patients` (`CityId`);

CREATE INDEX `IX_Patients_Cnic` ON `Patients` (`Cnic`);

CREATE INDEX `IX_Patients_ContactNumber` ON `Patients` (`ContactNumber`);

CREATE INDEX `IX_Patients_CreatedAt` ON `Patients` (`CreatedAt`);

CREATE UNIQUE INDEX `IX_Patients_ExternalReference` ON `Patients` (`ExternalReference`);

CREATE INDEX `IX_Patients_IsActive` ON `Patients` (`IsActive`);

CREATE INDEX `IX_Patients_IsDeleted` ON `Patients` (`IsDeleted`);

CREATE INDEX `IX_Patients_RegisteredAt` ON `Patients` (`RegisteredAt`);

CREATE INDEX `IX_Patients_RegisteredByUserId` ON `Patients` (`RegisteredByUserId`);

CREATE INDEX `IX_PatientTests_CreatedAt` ON `PatientTests` (`CreatedAt`);

CREATE INDEX `IX_PatientTests_IsActive` ON `PatientTests` (`IsActive`);

CREATE INDEX `IX_PatientTests_IsDeleted` ON `PatientTests` (`IsDeleted`);

CREATE INDEX `IX_PatientTests_MedicalTestId` ON `PatientTests` (`MedicalTestId`);

CREATE INDEX `IX_PatientTests_PatientId` ON `PatientTests` (`PatientId`);

CREATE INDEX `IX_PatientTests_SampleTicketId` ON `PatientTests` (`SampleTicketId`);

CREATE UNIQUE INDEX `IX_PatientTests_SampleTicketId_MedicalTestId` ON `PatientTests` (`SampleTicketId`, `MedicalTestId`);

CREATE UNIQUE INDEX `IX_Permissions_Code` ON `Permissions` (`Code`);

CREATE INDEX `IX_Permissions_CreatedAt` ON `Permissions` (`CreatedAt`);

CREATE INDEX `IX_Permissions_IsActive` ON `Permissions` (`IsActive`);

CREATE INDEX `IX_Permissions_IsDeleted` ON `Permissions` (`IsDeleted`);

CREATE INDEX `IX_Permissions_Module` ON `Permissions` (`Module`);

CREATE INDEX `IX_RiderBmuAutoAssignmentRules_BmuId` ON `RiderBmuAutoAssignmentRules` (`BmuId`);

CREATE INDEX `IX_RiderBmuAutoAssignmentRules_CreatedAt` ON `RiderBmuAutoAssignmentRules` (`CreatedAt`);

CREATE INDEX `IX_RiderBmuAutoAssignmentRules_IsActive` ON `RiderBmuAutoAssignmentRules` (`IsActive`);

CREATE INDEX `IX_RiderBmuAutoAssignmentRules_IsDeleted` ON `RiderBmuAutoAssignmentRules` (`IsDeleted`);

CREATE INDEX `IX_RiderBmuAutoAssignmentRules_LaboratoryId` ON `RiderBmuAutoAssignmentRules` (`LaboratoryId`);

CREATE INDEX `IX_RiderBmuAutoAssignmentRules_Priority` ON `RiderBmuAutoAssignmentRules` (`Priority`);

CREATE INDEX `IX_RiderBmuAutoAssignmentRules_RiderId` ON `RiderBmuAutoAssignmentRules` (`RiderId`);

CREATE UNIQUE INDEX `IX_RiderBmuAutoAssignmentRules_RiderId_BmuId` ON `RiderBmuAutoAssignmentRules` (`RiderId`, `BmuId`);

CREATE INDEX `IX_RiderBmuAutoAssignmentRules_RiderUserId` ON `RiderBmuAutoAssignmentRules` (`RiderUserId`);

CREATE UNIQUE INDEX `IX_RiderDeliveryConfirmations_BmuRiderAssignmentId` ON `RiderDeliveryConfirmations` (`BmuRiderAssignmentId`);

CREATE INDEX `IX_RiderDeliveryConfirmations_CreatedAt` ON `RiderDeliveryConfirmations` (`CreatedAt`);

CREATE INDEX `IX_RiderDeliveryConfirmations_DeliveredAt` ON `RiderDeliveryConfirmations` (`DeliveredAt`);

CREATE INDEX `IX_RiderDeliveryConfirmations_IsActive` ON `RiderDeliveryConfirmations` (`IsActive`);

CREATE INDEX `IX_RiderDeliveryConfirmations_IsDeleted` ON `RiderDeliveryConfirmations` (`IsDeleted`);

CREATE INDEX `IX_RiderDeliveryConfirmations_RiderId` ON `RiderDeliveryConfirmations` (`RiderId`);

CREATE INDEX `IX_RiderDeliveryConfirmations_RiderJourneyId` ON `RiderDeliveryConfirmations` (`RiderJourneyId`);

CREATE UNIQUE INDEX `IX_RiderJourneys_BmuRiderAssignmentId` ON `RiderJourneys` (`BmuRiderAssignmentId`);

CREATE INDEX `IX_RiderJourneys_CreatedAt` ON `RiderJourneys` (`CreatedAt`);

CREATE INDEX `IX_RiderJourneys_IsActive` ON `RiderJourneys` (`IsActive`);

CREATE INDEX `IX_RiderJourneys_IsDeleted` ON `RiderJourneys` (`IsDeleted`);

CREATE INDEX `IX_RiderJourneys_RiderId` ON `RiderJourneys` (`RiderId`);

CREATE INDEX `IX_RiderJourneys_RiderUserId` ON `RiderJourneys` (`RiderUserId`);

CREATE INDEX `IX_RiderJourneys_StartedAt` ON `RiderJourneys` (`StartedAt`);

CREATE INDEX `IX_RiderJourneys_Status` ON `RiderJourneys` (`Status`);

CREATE INDEX `IX_RiderJourneys_TimingStatus` ON `RiderJourneys` (`TimingStatus`);

CREATE INDEX `IX_RiderJourneyTrackings_CreatedAt` ON `RiderJourneyTrackings` (`CreatedAt`);

CREATE INDEX `IX_RiderJourneyTrackings_RiderJourneyId` ON `RiderJourneyTrackings` (`RiderJourneyId`);

CREATE INDEX `IX_RiderJourneyTrackings_TrackedAt` ON `RiderJourneyTrackings` (`TrackedAt`);

CREATE INDEX `IX_Riders_AreaId` ON `Riders` (`AreaId`);

CREATE INDEX `IX_Riders_CityId` ON `Riders` (`CityId`);

CREATE INDEX `IX_Riders_CreatedAt` ON `Riders` (`CreatedAt`);

CREATE INDEX `IX_Riders_IsActive` ON `Riders` (`IsActive`);

CREATE INDEX `IX_Riders_IsDeleted` ON `Riders` (`IsDeleted`);

CREATE INDEX `IX_Riders_RiderType` ON `Riders` (`RiderType`);

CREATE UNIQUE INDEX `IX_Riders_RiderUserId` ON `Riders` (`RiderUserId`);

CREATE INDEX `IX_RoleClaims_RoleId` ON `RoleClaims` (`RoleId`);

CREATE INDEX `IX_RolePermissions_CreatedAt` ON `RolePermissions` (`CreatedAt`);

CREATE INDEX `IX_RolePermissions_IsActive` ON `RolePermissions` (`IsActive`);

CREATE INDEX `IX_RolePermissions_IsDeleted` ON `RolePermissions` (`IsDeleted`);

CREATE INDEX `IX_RolePermissions_PermissionId` ON `RolePermissions` (`PermissionId`);

CREATE INDEX `IX_RolePermissions_RoleId` ON `RolePermissions` (`RoleId`);

CREATE UNIQUE INDEX `IX_RolePermissions_RoleId_PermissionId` ON `RolePermissions` (`RoleId`, `PermissionId`);

CREATE INDEX `IX_RolePermissions_RoleId_ScreenId` ON `RolePermissions` (`RoleId`, `ScreenId`);

CREATE INDEX `IX_RolePermissions_ScreenId` ON `RolePermissions` (`ScreenId`);

CREATE INDEX `IX_Roles_CreatedAt` ON `Roles` (`CreatedAt`);

CREATE INDEX `IX_Roles_IsActive` ON `Roles` (`IsActive`);

CREATE INDEX `IX_Roles_IsDeleted` ON `Roles` (`IsDeleted`);

CREATE UNIQUE INDEX `RoleNameIndex` ON `Roles` (`NormalizedName`);

CREATE INDEX `IX_SampleBarcodes_BarcodeStatus` ON `SampleBarcodes` (`BarcodeStatus`);

CREATE UNIQUE INDEX `IX_SampleBarcodes_BarcodeValue` ON `SampleBarcodes` (`BarcodeValue`);

CREATE UNIQUE INDEX `IX_SampleBarcodes_CNNumber` ON `SampleBarcodes` (`CNNumber`);

CREATE INDEX `IX_SampleBarcodes_CreatedAt` ON `SampleBarcodes` (`CreatedAt`);

CREATE INDEX `IX_SampleBarcodes_CurrentSampleStatus` ON `SampleBarcodes` (`CurrentSampleStatus`);

CREATE INDEX `IX_SampleBarcodes_IsActive` ON `SampleBarcodes` (`IsActive`);

CREATE INDEX `IX_SampleBarcodes_IsDeleted` ON `SampleBarcodes` (`IsDeleted`);

CREATE INDEX `IX_SampleBarcodes_PatientId` ON `SampleBarcodes` (`PatientId`);

CREATE INDEX `IX_SampleBarcodes_SampleBottleId` ON `SampleBarcodes` (`SampleBottleId`);

CREATE INDEX `IX_SampleBarcodes_SampleTicketId` ON `SampleBarcodes` (`SampleTicketId`);

CREATE INDEX `IX_SampleBarcodes_UsedAt` ON `SampleBarcodes` (`UsedAt`);

CREATE INDEX `IX_SampleBarcodes_UsedByBmuUserId` ON `SampleBarcodes` (`UsedByBmuUserId`);

CREATE INDEX `IX_SampleBarcodeScanHistories_BarcodeValue` ON `SampleBarcodeScanHistories` (`BarcodeValue`);

CREATE INDEX `IX_SampleBarcodeScanHistories_BmuId` ON `SampleBarcodeScanHistories` (`BmuId`);

CREATE INDEX `IX_SampleBarcodeScanHistories_CNNumber` ON `SampleBarcodeScanHistories` (`CNNumber`);

CREATE INDEX `IX_SampleBarcodeScanHistories_CreatedAt` ON `SampleBarcodeScanHistories` (`CreatedAt`);

CREATE INDEX `IX_SampleBarcodeScanHistories_LaboratoryId` ON `SampleBarcodeScanHistories` (`LaboratoryId`);

CREATE INDEX `IX_SampleBarcodeScanHistories_RiderId` ON `SampleBarcodeScanHistories` (`RiderId`);

CREATE UNIQUE INDEX `IX_SampleBarcodeScanHistories_SampleBarcodeId_ScanStage` ON `SampleBarcodeScanHistories` (`SampleBarcodeId`, `ScanStage`);

CREATE INDEX `IX_SampleBarcodeScanHistories_SampleTicketId` ON `SampleBarcodeScanHistories` (`SampleTicketId`);

CREATE INDEX `IX_SampleBarcodeScanHistories_ScannedAt` ON `SampleBarcodeScanHistories` (`ScannedAt`);

CREATE INDEX `IX_SampleBarcodeScanHistories_ScannedByUserId` ON `SampleBarcodeScanHistories` (`ScannedByUserId`);

CREATE INDEX `IX_SampleBarcodeScanHistories_ScanResult` ON `SampleBarcodeScanHistories` (`ScanResult`);

CREATE INDEX `IX_SampleBarcodeScanHistories_ScanStage` ON `SampleBarcodeScanHistories` (`ScanStage`);

CREATE INDEX `IX_SampleBottles_BottleNumber` ON `SampleBottles` (`BottleNumber`);

CREATE INDEX `IX_SampleBottles_CreatedAt` ON `SampleBottles` (`CreatedAt`);

CREATE INDEX `IX_SampleBottles_IsActive` ON `SampleBottles` (`IsActive`);

CREATE INDEX `IX_SampleBottles_IsDeleted` ON `SampleBottles` (`IsDeleted`);

CREATE INDEX `IX_SampleBottles_MedicalTestId` ON `SampleBottles` (`MedicalTestId`);

CREATE INDEX `IX_SampleBottles_SampleTicketId` ON `SampleBottles` (`SampleTicketId`);

CREATE INDEX `IX_SampleCollectionConfirmations_ConfirmedAt` ON `SampleCollectionConfirmations` (`ConfirmedAt`);

CREATE INDEX `IX_SampleCollectionConfirmations_ConfirmedByUserId` ON `SampleCollectionConfirmations` (`ConfirmedByUserId`);

CREATE INDEX `IX_SampleCollectionConfirmations_CreatedAt` ON `SampleCollectionConfirmations` (`CreatedAt`);

CREATE INDEX `IX_SampleCollectionConfirmations_IsActive` ON `SampleCollectionConfirmations` (`IsActive`);

CREATE INDEX `IX_SampleCollectionConfirmations_IsDeleted` ON `SampleCollectionConfirmations` (`IsDeleted`);

CREATE UNIQUE INDEX `IX_SampleCollectionConfirmations_SampleTicketId` ON `SampleCollectionConfirmations` (`SampleTicketId`);

CREATE INDEX `IX_SampleStatusHistories_ChangedAt` ON `SampleStatusHistories` (`ChangedAt`);

CREATE INDEX `IX_SampleStatusHistories_CreatedAt` ON `SampleStatusHistories` (`CreatedAt`);

CREATE INDEX `IX_SampleStatusHistories_NewStatus` ON `SampleStatusHistories` (`NewStatus`);

CREATE INDEX `IX_SampleStatusHistories_SampleTicketId` ON `SampleStatusHistories` (`SampleTicketId`);

CREATE INDEX `IX_SampleTickets_BmuId` ON `SampleTickets` (`BmuId`);

CREATE INDEX `IX_SampleTickets_BmuUserId` ON `SampleTickets` (`BmuUserId`);

CREATE INDEX `IX_SampleTickets_CreatedAt` ON `SampleTickets` (`CreatedAt`);

CREATE INDEX `IX_SampleTickets_IsActive` ON `SampleTickets` (`IsActive`);

CREATE INDEX `IX_SampleTickets_IsDeleted` ON `SampleTickets` (`IsDeleted`);

CREATE INDEX `IX_SampleTickets_LaboratoryId` ON `SampleTickets` (`LaboratoryId`);

CREATE INDEX `IX_SampleTickets_PatientId` ON `SampleTickets` (`PatientId`);

CREATE INDEX `IX_SampleTickets_RegistrationTime` ON `SampleTickets` (`RegistrationTime`);

CREATE INDEX `IX_SampleTickets_Status` ON `SampleTickets` (`Status`);

CREATE UNIQUE INDEX `IX_SampleTickets_TicketNumber` ON `SampleTickets` (`TicketNumber`);

CREATE UNIQUE INDEX `IX_Screens_Code` ON `Screens` (`Code`);

CREATE INDEX `IX_Screens_CreatedAt` ON `Screens` (`CreatedAt`);

CREATE INDEX `IX_Screens_IsActive` ON `Screens` (`IsActive`);

CREATE INDEX `IX_Screens_IsDeleted` ON `Screens` (`IsDeleted`);

CREATE INDEX `IX_Screens_Module` ON `Screens` (`Module`);

CREATE INDEX `IX_SmsNotificationLogs_CreatedAt` ON `SmsNotificationLogs` (`CreatedAt`);

CREATE INDEX `IX_SmsNotificationLogs_LabReportId` ON `SmsNotificationLogs` (`LabReportId`);

CREATE INDEX `IX_SmsNotificationLogs_PatientId` ON `SmsNotificationLogs` (`PatientId`);

CREATE INDEX `IX_SmsNotificationLogs_SampleTicketId` ON `SmsNotificationLogs` (`SampleTicketId`);

CREATE INDEX `IX_SmsNotificationLogs_SentAt` ON `SmsNotificationLogs` (`SentAt`);

CREATE INDEX `IX_SmsNotificationLogs_Status` ON `SmsNotificationLogs` (`Status`);

CREATE INDEX `IX_TargetDeliveryTimes_BmuId` ON `TargetDeliveryTimes` (`BmuId`);

CREATE INDEX `IX_TargetDeliveryTimes_CreatedAt` ON `TargetDeliveryTimes` (`CreatedAt`);

CREATE INDEX `IX_TargetDeliveryTimes_EffectiveFrom` ON `TargetDeliveryTimes` (`EffectiveFrom`);

CREATE INDEX `IX_TargetDeliveryTimes_IsActive` ON `TargetDeliveryTimes` (`IsActive`);

CREATE INDEX `IX_TargetDeliveryTimes_IsDeleted` ON `TargetDeliveryTimes` (`IsDeleted`);

CREATE INDEX `IX_TargetDeliveryTimes_LaboratoryId` ON `TargetDeliveryTimes` (`LaboratoryId`);

CREATE INDEX `IX_UserClaims_UserId` ON `UserClaims` (`UserId`);

CREATE INDEX `IX_UserLogins_UserId` ON `UserLogins` (`UserId`);

CREATE INDEX `IX_UserPermissions_CreatedAt` ON `UserPermissions` (`CreatedAt`);

CREATE INDEX `IX_UserPermissions_IsActive` ON `UserPermissions` (`IsActive`);

CREATE INDEX `IX_UserPermissions_IsDeleted` ON `UserPermissions` (`IsDeleted`);

CREATE INDEX `IX_UserPermissions_PermissionId` ON `UserPermissions` (`PermissionId`);

CREATE INDEX `IX_UserPermissions_ScreenId` ON `UserPermissions` (`ScreenId`);

CREATE INDEX `IX_UserPermissions_UserId` ON `UserPermissions` (`UserId`);

CREATE UNIQUE INDEX `IX_UserPermissions_UserId_PermissionId` ON `UserPermissions` (`UserId`, `PermissionId`);

CREATE INDEX `IX_UserPermissions_UserId_ScreenId` ON `UserPermissions` (`UserId`, `ScreenId`);

CREATE INDEX `IX_UserProfiles_AreaId` ON `UserProfiles` (`AreaId`);

CREATE INDEX `IX_UserProfiles_BmuId` ON `UserProfiles` (`BmuId`);

CREATE INDEX `IX_UserProfiles_CityId` ON `UserProfiles` (`CityId`);

CREATE INDEX `IX_UserProfiles_CreatedAt` ON `UserProfiles` (`CreatedAt`);

CREATE INDEX `IX_UserProfiles_IsActive` ON `UserProfiles` (`IsActive`);

CREATE INDEX `IX_UserProfiles_IsDeleted` ON `UserProfiles` (`IsDeleted`);

CREATE INDEX `IX_UserProfiles_LaboratoryId` ON `UserProfiles` (`LaboratoryId`);

CREATE INDEX `IX_UserProfiles_RiderId` ON `UserProfiles` (`RiderId`);

CREATE UNIQUE INDEX `IX_UserProfiles_UserId` ON `UserProfiles` (`UserId`);

CREATE INDEX `IX_UserProfiles_UserType` ON `UserProfiles` (`UserType`);

CREATE INDEX `IX_UserRoles_RoleId` ON `UserRoles` (`RoleId`);

CREATE INDEX `EmailIndex` ON `Users` (`NormalizedEmail`);

CREATE INDEX `IX_Users_CreatedAt` ON `Users` (`CreatedAt`);

CREATE INDEX `IX_Users_IsActive` ON `Users` (`IsActive`);

CREATE INDEX `IX_Users_IsDeleted` ON `Users` (`IsDeleted`);

CREATE UNIQUE INDEX `UserNameIndex` ON `Users` (`NormalizedUserName`);

CREATE INDEX `IX_WhatsAppNotificationLogs_CreatedAt` ON `WhatsAppNotificationLogs` (`CreatedAt`);

CREATE INDEX `IX_WhatsAppNotificationLogs_LabReportId` ON `WhatsAppNotificationLogs` (`LabReportId`);

CREATE INDEX `IX_WhatsAppNotificationLogs_PatientId` ON `WhatsAppNotificationLogs` (`PatientId`);

CREATE INDEX `IX_WhatsAppNotificationLogs_SampleTicketId` ON `WhatsAppNotificationLogs` (`SampleTicketId`);

CREATE INDEX `IX_WhatsAppNotificationLogs_SentAt` ON `WhatsAppNotificationLogs` (`SentAt`);

CREATE INDEX `IX_WhatsAppNotificationLogs_Status` ON `WhatsAppNotificationLogs` (`Status`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260501120504_InitialCreate', '8.0.26');

COMMIT;

