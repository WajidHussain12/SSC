using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SSC.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    EntityName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EntityId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    ActionType = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    OccurredAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    OldValues = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NewValues = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Remarks = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IpAddress = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true)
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
                    table.PrimaryKey("PK_Cities", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MedicalTests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DefaultBottleQuantity = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_MedicalTests", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "NotificationTemplates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Channel = table.Column<int>(type: "int", nullable: false),
                    SubjectTemplate = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    BodyTemplate = table.Column<string>(type: "varchar(4000)", maxLength: 4000, nullable: false)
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
                    table.PrimaryKey("PK_NotificationTemplates", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Module = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsScreenPermission = table.Column<bool>(type: "tinyint(1)", nullable: false),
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
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Description = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsSystemRole = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    CreatedBy = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    Name = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NormalizedName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ConcurrencyStamp = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Screens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Module = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AreaName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ControllerName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ActionName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Route = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IconCssClass = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_Screens", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    FullName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    CreatedBy = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    UserName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NormalizedUserName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NormalizedEmail = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EmailConfirmed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    PasswordHash = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SecurityStamp = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ConcurrencyStamp = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumber = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumberConfirmed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Areas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PostalCode = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CityId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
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
                    table.PrimaryKey("PK_Areas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Areas_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "RoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RoleId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ClaimType = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimValue = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleClaims_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MenuItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Code = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Title = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IconCssClass = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Route = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsVisible = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ScreenId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    ParentMenuItemId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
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
                    table.PrimaryKey("PK_MenuItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MenuItems_MenuItems_ParentMenuItemId",
                        column: x => x.ParentMenuItemId,
                        principalTable: "MenuItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MenuItems_Screens_ScreenId",
                        column: x => x.ScreenId,
                        principalTable: "Screens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RoleId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    PermissionId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ScreenId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    Effect = table.Column<int>(type: "int", nullable: false),
                    GrantedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    GrantedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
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
                    table.PrimaryKey("PK_RolePermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Screens_ScreenId",
                        column: x => x.ScreenId,
                        principalTable: "Screens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "UserPermissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    UserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    PermissionId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ScreenId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    Effect = table.Column<int>(type: "int", nullable: false),
                    GrantedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    GrantedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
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
                    table.PrimaryKey("PK_UserPermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserPermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserPermissions_Screens_ScreenId",
                        column: x => x.ScreenId,
                        principalTable: "Screens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "UserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ClaimType = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimValue = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserClaims_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "UserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProviderKey = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProviderDisplayName = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_UserLogins_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RoleId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "UserTokens",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    LoginProvider = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Value = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_UserTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Laboratories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ContactPersonName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ContactNumber = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CityId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    AreaId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    Latitude = table.Column<decimal>(type: "decimal(10,7)", precision: 10, scale: 7, nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(10,7)", precision: 10, scale: 7, nullable: true),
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
                    table.PrimaryKey("PK_Laboratories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Laboratories_Areas_AreaId",
                        column: x => x.AreaId,
                        principalTable: "Areas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Laboratories_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    FullName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Cnic = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ContactNumber = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    WhatsAppNumber = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Age = table.Column<int>(type: "int", nullable: true),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    CityId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    AreaId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    ExternalReference = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RegisteredAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    RegisteredByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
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
                    table.PrimaryKey("PK_Patients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Patients_Areas_AreaId",
                        column: x => x.AreaId,
                        principalTable: "Areas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Patients_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Riders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RiderUserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RiderType = table.Column<int>(type: "int", nullable: false),
                    FullName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ContactNumber = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    WhatsAppNumber = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CityId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    AreaId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    Latitude = table.Column<decimal>(type: "decimal(10,7)", precision: 10, scale: 7, nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(10,7)", precision: 10, scale: 7, nullable: true),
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
                    table.PrimaryKey("PK_Riders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Riders_Areas_AreaId",
                        column: x => x.AreaId,
                        principalTable: "Areas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Riders_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Bmus",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ContactPersonName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ContactNumber = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CityId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    AreaId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    Latitude = table.Column<decimal>(type: "decimal(10,7)", precision: 10, scale: 7, nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(10,7)", precision: 10, scale: 7, nullable: true),
                    ConnectedLaboratoryId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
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
                    table.PrimaryKey("PK_Bmus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bmus_Areas_AreaId",
                        column: x => x.AreaId,
                        principalTable: "Areas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bmus_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bmus_Laboratories_ConnectedLaboratoryId",
                        column: x => x.ConnectedLaboratoryId,
                        principalTable: "Laboratories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LocationRoutes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    BmuId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    LaboratoryId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    FromAddress = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ToAddress = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DistanceInKilometers = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: true),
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
                    table.PrimaryKey("PK_LocationRoutes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocationRoutes_Bmus_BmuId",
                        column: x => x.BmuId,
                        principalTable: "Bmus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LocationRoutes_Laboratories_LaboratoryId",
                        column: x => x.LaboratoryId,
                        principalTable: "Laboratories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "RiderBmuAutoAssignmentRules",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RiderId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RiderUserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    BmuId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    LaboratoryId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Priority = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_RiderBmuAutoAssignmentRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RiderBmuAutoAssignmentRules_Bmus_BmuId",
                        column: x => x.BmuId,
                        principalTable: "Bmus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiderBmuAutoAssignmentRules_Laboratories_LaboratoryId",
                        column: x => x.LaboratoryId,
                        principalTable: "Laboratories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiderBmuAutoAssignmentRules_Riders_RiderId",
                        column: x => x.RiderId,
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SampleTickets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    TicketNumber = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PatientId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    BmuId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    LaboratoryId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    BmuUserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RegistrationTime = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CollectionStatus = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_SampleTickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SampleTickets_Bmus_BmuId",
                        column: x => x.BmuId,
                        principalTable: "Bmus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleTickets_Laboratories_LaboratoryId",
                        column: x => x.LaboratoryId,
                        principalTable: "Laboratories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleTickets_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TargetDeliveryTimes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    BmuId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    LaboratoryId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    TargetMinutes = table.Column<int>(type: "int", nullable: false),
                    EffectiveFrom = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    EffectiveTo = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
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
                    table.PrimaryKey("PK_TargetDeliveryTimes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TargetDeliveryTimes_Bmus_BmuId",
                        column: x => x.BmuId,
                        principalTable: "Bmus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TargetDeliveryTimes_Laboratories_LaboratoryId",
                        column: x => x.LaboratoryId,
                        principalTable: "Laboratories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "UserProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    UserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    UserType = table.Column<int>(type: "int", nullable: false),
                    FullName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ContactNumber = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    WhatsAppNumber = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CityId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    AreaId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    BmuId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    LaboratoryId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    RiderId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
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
                    table.PrimaryKey("PK_UserProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserProfiles_Areas_AreaId",
                        column: x => x.AreaId,
                        principalTable: "Areas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserProfiles_Bmus_BmuId",
                        column: x => x.BmuId,
                        principalTable: "Bmus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserProfiles_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserProfiles_Laboratories_LaboratoryId",
                        column: x => x.LaboratoryId,
                        principalTable: "Laboratories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserProfiles_Riders_RiderId",
                        column: x => x.RiderId,
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "BmuRiderAssignments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    AssignmentNumber = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RiderId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RiderUserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    BmuId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    LaboratoryId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    AssignedByProjectManagerUserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    AssignedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsAutoAssigned = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    AutoAssignmentRuleId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    StartedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    PickupCompletedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    DepartedToLabAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    ArrivedAtLabAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    LabConfirmedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    TargetDeliveryMinutes = table.Column<int>(type: "int", nullable: true),
                    TargetDeliveryDeadline = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    TimingStatus = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_BmuRiderAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BmuRiderAssignments_Bmus_BmuId",
                        column: x => x.BmuId,
                        principalTable: "Bmus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BmuRiderAssignments_Laboratories_LaboratoryId",
                        column: x => x.LaboratoryId,
                        principalTable: "Laboratories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BmuRiderAssignments_RiderBmuAutoAssignmentRules_AutoAssignme~",
                        column: x => x.AutoAssignmentRuleId,
                        principalTable: "RiderBmuAutoAssignmentRules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BmuRiderAssignments_Riders_RiderId",
                        column: x => x.RiderId,
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PatientTests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    PatientId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SampleTicketId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    MedicalTestId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ReportStatus = table.Column<int>(type: "int", nullable: false),
                    IsReportRequired = table.Column<bool>(type: "tinyint(1)", nullable: false),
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
                    table.PrimaryKey("PK_PatientTests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientTests_MedicalTests_MedicalTestId",
                        column: x => x.MedicalTestId,
                        principalTable: "MedicalTests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientTests_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientTests_SampleTickets_SampleTicketId",
                        column: x => x.SampleTicketId,
                        principalTable: "SampleTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SampleBottles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SampleTicketId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    MedicalTestId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    BottleNumber = table.Column<int>(type: "int", nullable: false),
                    CollectionStatus = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_SampleBottles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SampleBottles_MedicalTests_MedicalTestId",
                        column: x => x.MedicalTestId,
                        principalTable: "MedicalTests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleBottles_SampleTickets_SampleTicketId",
                        column: x => x.SampleTicketId,
                        principalTable: "SampleTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SampleCollectionConfirmations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SampleTicketId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ConfirmedByUserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ConfirmedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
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
                    table.PrimaryKey("PK_SampleCollectionConfirmations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SampleCollectionConfirmations_SampleTickets_SampleTicketId",
                        column: x => x.SampleTicketId,
                        principalTable: "SampleTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SampleStatusHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SampleTicketId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    OldStatus = table.Column<int>(type: "int", nullable: true),
                    NewStatus = table.Column<int>(type: "int", nullable: false),
                    ChangedByUserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ChangedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    Remarks = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SampleStatusHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SampleStatusHistories_SampleTickets_SampleTicketId",
                        column: x => x.SampleTicketId,
                        principalTable: "SampleTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LaboratorySampleReceivings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ReceivingNumber = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LaboratoryId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    BmuRiderAssignmentId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    RiderId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    RiderUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    ReceivedByUserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ReceivedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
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
                    table.PrimaryKey("PK_LaboratorySampleReceivings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LaboratorySampleReceivings_BmuRiderAssignments_BmuRiderAssig~",
                        column: x => x.BmuRiderAssignmentId,
                        principalTable: "BmuRiderAssignments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LaboratorySampleReceivings_Laboratories_LaboratoryId",
                        column: x => x.LaboratoryId,
                        principalTable: "Laboratories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LaboratorySampleReceivings_Riders_RiderId",
                        column: x => x.RiderId,
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "RiderJourneys",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    BmuRiderAssignmentId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RiderId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RiderUserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Status = table.Column<int>(type: "int", nullable: false),
                    StartedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    DeliveredByRiderAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    LabConfirmedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    TargetMinutes = table.Column<int>(type: "int", nullable: true),
                    DurationMinutes = table.Column<int>(type: "int", nullable: true),
                    TimingStatus = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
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
                    table.PrimaryKey("PK_RiderJourneys", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RiderJourneys_BmuRiderAssignments_BmuRiderAssignmentId",
                        column: x => x.BmuRiderAssignmentId,
                        principalTable: "BmuRiderAssignments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiderJourneys_Riders_RiderId",
                        column: x => x.RiderId,
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SampleBarcodes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SampleTicketId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    PatientId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SampleBottleId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    BarcodeValue = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CNNumber = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    BarcodeStatus = table.Column<int>(type: "int", nullable: false),
                    CurrentSampleStatus = table.Column<int>(type: "int", nullable: false),
                    IsUsed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    UsedByBmuUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    UsedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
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
                    table.PrimaryKey("PK_SampleBarcodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SampleBarcodes_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleBarcodes_SampleBottles_SampleBottleId",
                        column: x => x.SampleBottleId,
                        principalTable: "SampleBottles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleBarcodes_SampleTickets_SampleTicketId",
                        column: x => x.SampleTicketId,
                        principalTable: "SampleTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "RiderDeliveryConfirmations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    BmuRiderAssignmentId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RiderJourneyId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    RiderId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RiderUserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    DeliveredAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    LabRepresentativeName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Remarks = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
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
                    table.PrimaryKey("PK_RiderDeliveryConfirmations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RiderDeliveryConfirmations_BmuRiderAssignments_BmuRiderAssig~",
                        column: x => x.BmuRiderAssignmentId,
                        principalTable: "BmuRiderAssignments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiderDeliveryConfirmations_RiderJourneys_RiderJourneyId",
                        column: x => x.RiderJourneyId,
                        principalTable: "RiderJourneys",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiderDeliveryConfirmations_Riders_RiderId",
                        column: x => x.RiderId,
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "RiderJourneyTrackings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RiderJourneyId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    TrackedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    Latitude = table.Column<decimal>(type: "decimal(10,7)", precision: 10, scale: 7, nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(10,7)", precision: 10, scale: 7, nullable: true),
                    Remarks = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiderJourneyTrackings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RiderJourneyTrackings_RiderJourneys_RiderJourneyId",
                        column: x => x.RiderJourneyId,
                        principalTable: "RiderJourneys",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "BmuRiderAssignmentItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    BmuRiderAssignmentId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SampleTicketId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SampleBarcodeId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PickupScannedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    LabReceivedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    Remarks = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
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
                    table.PrimaryKey("PK_BmuRiderAssignmentItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BmuRiderAssignmentItems_BmuRiderAssignments_BmuRiderAssignme~",
                        column: x => x.BmuRiderAssignmentId,
                        principalTable: "BmuRiderAssignments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BmuRiderAssignmentItems_SampleBarcodes_SampleBarcodeId",
                        column: x => x.SampleBarcodeId,
                        principalTable: "SampleBarcodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BmuRiderAssignmentItems_SampleTickets_SampleTicketId",
                        column: x => x.SampleTicketId,
                        principalTable: "SampleTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LaboratorySampleReceivingItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    LaboratorySampleReceivingId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SampleTicketId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SampleBarcodeId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    BarcodeValue = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CNNumber = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Condition = table.Column<int>(type: "int", nullable: false),
                    ReceivedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    ReceivedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    Remarks = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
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
                    table.PrimaryKey("PK_LaboratorySampleReceivingItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LaboratorySampleReceivingItems_LaboratorySampleReceivings_La~",
                        column: x => x.LaboratorySampleReceivingId,
                        principalTable: "LaboratorySampleReceivings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LaboratorySampleReceivingItems_SampleBarcodes_SampleBarcodeId",
                        column: x => x.SampleBarcodeId,
                        principalTable: "SampleBarcodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LaboratorySampleReceivingItems_SampleTickets_SampleTicketId",
                        column: x => x.SampleTicketId,
                        principalTable: "SampleTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LabReports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ReportNumber = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PatientId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SampleTicketId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SampleBarcodeId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    LaboratoryId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Status = table.Column<int>(type: "int", nullable: false),
                    MarkedReadyByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    MarkedReadyAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    IsFinalized = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    FinalizedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    FinalizedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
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
                    table.PrimaryKey("PK_LabReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabReports_Laboratories_LaboratoryId",
                        column: x => x.LaboratoryId,
                        principalTable: "Laboratories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabReports_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabReports_SampleBarcodes_SampleBarcodeId",
                        column: x => x.SampleBarcodeId,
                        principalTable: "SampleBarcodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabReports_SampleTickets_SampleTicketId",
                        column: x => x.SampleTicketId,
                        principalTable: "SampleTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SampleBarcodeScanHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SampleBarcodeId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SampleTicketId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    BarcodeValue = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CNNumber = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ScanStage = table.Column<int>(type: "int", nullable: false),
                    ScanSource = table.Column<int>(type: "int", nullable: false),
                    ScanResult = table.Column<int>(type: "int", nullable: false),
                    ScannedByUserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RiderId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    BmuId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    LaboratoryId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    ScannedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    DeviceIdentifier = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Remarks = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SampleBarcodeScanHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SampleBarcodeScanHistories_Bmus_BmuId",
                        column: x => x.BmuId,
                        principalTable: "Bmus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleBarcodeScanHistories_Laboratories_LaboratoryId",
                        column: x => x.LaboratoryId,
                        principalTable: "Laboratories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleBarcodeScanHistories_Riders_RiderId",
                        column: x => x.RiderId,
                        principalTable: "Riders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleBarcodeScanHistories_SampleBarcodes_SampleBarcodeId",
                        column: x => x.SampleBarcodeId,
                        principalTable: "SampleBarcodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleBarcodeScanHistories_SampleTickets_SampleTicketId",
                        column: x => x.SampleTicketId,
                        principalTable: "SampleTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LabReportStatusHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    LabReportId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    OldStatus = table.Column<int>(type: "int", nullable: true),
                    NewStatus = table.Column<int>(type: "int", nullable: false),
                    ChangedByUserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ChangedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    Remarks = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabReportStatusHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabReportStatusHistories_LabReports_LabReportId",
                        column: x => x.LabReportId,
                        principalTable: "LabReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LabReportTests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    LabReportId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    PatientTestId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    MedicalTestId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    IsReady = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ReadyAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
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
                    table.PrimaryKey("PK_LabReportTests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabReportTests_LabReports_LabReportId",
                        column: x => x.LabReportId,
                        principalTable: "LabReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabReportTests_MedicalTests_MedicalTestId",
                        column: x => x.MedicalTestId,
                        principalTable: "MedicalTests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabReportTests_PatientTests_PatientTestId",
                        column: x => x.PatientTestId,
                        principalTable: "PatientTests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LabReportUploads",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    LabReportId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    FileStorageType = table.Column<int>(type: "int", nullable: false),
                    UploadSource = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    OriginalFileName = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FilePath = table.Column<string>(type: "varchar(700)", maxLength: 700, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ContentType = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    UploadedByUserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    UploadedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    IsFinal = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ReplacedByLabReportUploadId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    ReplacementReason = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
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
                    table.PrimaryKey("PK_LabReportUploads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabReportUploads_LabReportUploads_ReplacedByLabReportUploadId",
                        column: x => x.ReplacedByLabReportUploadId,
                        principalTable: "LabReportUploads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabReportUploads_LabReports_LabReportId",
                        column: x => x.LabReportId,
                        principalTable: "LabReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SmsNotificationLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    PatientId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    SampleTicketId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    LabReportId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    Recipient = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Message = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Channel = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ProviderResponse = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ErrorMessage = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RetryCount = table.Column<int>(type: "int", nullable: false),
                    SentAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SmsNotificationLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SmsNotificationLogs_LabReports_LabReportId",
                        column: x => x.LabReportId,
                        principalTable: "LabReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SmsNotificationLogs_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SmsNotificationLogs_SampleTickets_SampleTicketId",
                        column: x => x.SampleTicketId,
                        principalTable: "SampleTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "WhatsAppNotificationLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    PatientId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    SampleTicketId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    LabReportId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    Recipient = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Message = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AttachmentPath = table.Column<string>(type: "varchar(700)", maxLength: 700, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Channel = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ProviderResponse = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ErrorMessage = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RetryCount = table.Column<int>(type: "int", nullable: false),
                    SentAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WhatsAppNotificationLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WhatsAppNotificationLogs_LabReports_LabReportId",
                        column: x => x.LabReportId,
                        principalTable: "LabReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WhatsAppNotificationLogs_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WhatsAppNotificationLogs_SampleTickets_SampleTicketId",
                        column: x => x.SampleTicketId,
                        principalTable: "SampleTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Areas_CityId",
                table: "Areas",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Areas_CityId_Name",
                table: "Areas",
                columns: new[] { "CityId", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_Areas_CreatedAt",
                table: "Areas",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Areas_IsActive",
                table: "Areas",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Areas_IsDeleted",
                table: "Areas",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_ActionType",
                table: "AuditLogs",
                column: "ActionType");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_CreatedAt",
                table: "AuditLogs",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_EntityId",
                table: "AuditLogs",
                column: "EntityId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_EntityName",
                table: "AuditLogs",
                column: "EntityName");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_OccurredAt",
                table: "AuditLogs",
                column: "OccurredAt");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId",
                table: "AuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentItems_BmuRiderAssignmentId",
                table: "BmuRiderAssignmentItems",
                column: "BmuRiderAssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentItems_BmuRiderAssignmentId_SampleBarcodeId",
                table: "BmuRiderAssignmentItems",
                columns: new[] { "BmuRiderAssignmentId", "SampleBarcodeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentItems_CreatedAt",
                table: "BmuRiderAssignmentItems",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentItems_IsActive",
                table: "BmuRiderAssignmentItems",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentItems_IsDeleted",
                table: "BmuRiderAssignmentItems",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentItems_LabReceivedAt",
                table: "BmuRiderAssignmentItems",
                column: "LabReceivedAt");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentItems_PickupScannedAt",
                table: "BmuRiderAssignmentItems",
                column: "PickupScannedAt");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentItems_SampleBarcodeId",
                table: "BmuRiderAssignmentItems",
                column: "SampleBarcodeId");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentItems_SampleTicketId",
                table: "BmuRiderAssignmentItems",
                column: "SampleTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignmentItems_Status",
                table: "BmuRiderAssignmentItems",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_ArrivedAtLabAt",
                table: "BmuRiderAssignments",
                column: "ArrivedAtLabAt");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_AssignedAt",
                table: "BmuRiderAssignments",
                column: "AssignedAt");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_AssignedByProjectManagerUserId",
                table: "BmuRiderAssignments",
                column: "AssignedByProjectManagerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_AssignmentNumber",
                table: "BmuRiderAssignments",
                column: "AssignmentNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_AutoAssignmentRuleId",
                table: "BmuRiderAssignments",
                column: "AutoAssignmentRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_BmuId",
                table: "BmuRiderAssignments",
                column: "BmuId");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_CreatedAt",
                table: "BmuRiderAssignments",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_DepartedToLabAt",
                table: "BmuRiderAssignments",
                column: "DepartedToLabAt");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_IsActive",
                table: "BmuRiderAssignments",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_IsAutoAssigned",
                table: "BmuRiderAssignments",
                column: "IsAutoAssigned");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_IsDeleted",
                table: "BmuRiderAssignments",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_LabConfirmedAt",
                table: "BmuRiderAssignments",
                column: "LabConfirmedAt");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_LaboratoryId",
                table: "BmuRiderAssignments",
                column: "LaboratoryId");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_RiderId",
                table: "BmuRiderAssignments",
                column: "RiderId");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_RiderUserId",
                table: "BmuRiderAssignments",
                column: "RiderUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_Status",
                table: "BmuRiderAssignments",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_TargetDeliveryDeadline",
                table: "BmuRiderAssignments",
                column: "TargetDeliveryDeadline");

            migrationBuilder.CreateIndex(
                name: "IX_BmuRiderAssignments_TimingStatus",
                table: "BmuRiderAssignments",
                column: "TimingStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Bmus_AreaId",
                table: "Bmus",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_Bmus_CityId",
                table: "Bmus",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Bmus_Code",
                table: "Bmus",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bmus_ConnectedLaboratoryId",
                table: "Bmus",
                column: "ConnectedLaboratoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Bmus_CreatedAt",
                table: "Bmus",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Bmus_IsActive",
                table: "Bmus",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Bmus_IsDeleted",
                table: "Bmus",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_Code",
                table: "Cities",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cities_CreatedAt",
                table: "Cities",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_IsActive",
                table: "Cities",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_IsDeleted",
                table: "Cities",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_Name",
                table: "Cities",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Laboratories_AreaId",
                table: "Laboratories",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_Laboratories_CityId",
                table: "Laboratories",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Laboratories_Code",
                table: "Laboratories",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Laboratories_CreatedAt",
                table: "Laboratories",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Laboratories_IsActive",
                table: "Laboratories",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Laboratories_IsDeleted",
                table: "Laboratories",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivingItems_BarcodeValue",
                table: "LaboratorySampleReceivingItems",
                column: "BarcodeValue");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivingItems_CNNumber",
                table: "LaboratorySampleReceivingItems",
                column: "CNNumber");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivingItems_Condition",
                table: "LaboratorySampleReceivingItems",
                column: "Condition");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivingItems_CreatedAt",
                table: "LaboratorySampleReceivingItems",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivingItems_IsActive",
                table: "LaboratorySampleReceivingItems",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivingItems_IsDeleted",
                table: "LaboratorySampleReceivingItems",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivingItems_LaboratorySampleReceivingId",
                table: "LaboratorySampleReceivingItems",
                column: "LaboratorySampleReceivingId");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivingItems_LaboratorySampleReceivingId_S~",
                table: "LaboratorySampleReceivingItems",
                columns: new[] { "LaboratorySampleReceivingId", "SampleBarcodeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivingItems_ReceivedAt",
                table: "LaboratorySampleReceivingItems",
                column: "ReceivedAt");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivingItems_ReceivedByUserId",
                table: "LaboratorySampleReceivingItems",
                column: "ReceivedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivingItems_SampleBarcodeId",
                table: "LaboratorySampleReceivingItems",
                column: "SampleBarcodeId");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivingItems_SampleTicketId",
                table: "LaboratorySampleReceivingItems",
                column: "SampleTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivings_BmuRiderAssignmentId",
                table: "LaboratorySampleReceivings",
                column: "BmuRiderAssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivings_CreatedAt",
                table: "LaboratorySampleReceivings",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivings_IsActive",
                table: "LaboratorySampleReceivings",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivings_IsDeleted",
                table: "LaboratorySampleReceivings",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivings_LaboratoryId",
                table: "LaboratorySampleReceivings",
                column: "LaboratoryId");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivings_ReceivedAt",
                table: "LaboratorySampleReceivings",
                column: "ReceivedAt");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivings_ReceivedByUserId",
                table: "LaboratorySampleReceivings",
                column: "ReceivedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivings_ReceivingNumber",
                table: "LaboratorySampleReceivings",
                column: "ReceivingNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivings_RiderId",
                table: "LaboratorySampleReceivings",
                column: "RiderId");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratorySampleReceivings_Status",
                table: "LaboratorySampleReceivings",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_LabReports_CreatedAt",
                table: "LabReports",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_LabReports_IsActive",
                table: "LabReports",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_LabReports_IsDeleted",
                table: "LabReports",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_LabReports_LaboratoryId",
                table: "LabReports",
                column: "LaboratoryId");

            migrationBuilder.CreateIndex(
                name: "IX_LabReports_MarkedReadyAt",
                table: "LabReports",
                column: "MarkedReadyAt");

            migrationBuilder.CreateIndex(
                name: "IX_LabReports_PatientId",
                table: "LabReports",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_LabReports_ReportNumber",
                table: "LabReports",
                column: "ReportNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabReports_SampleBarcodeId",
                table: "LabReports",
                column: "SampleBarcodeId");

            migrationBuilder.CreateIndex(
                name: "IX_LabReports_SampleTicketId",
                table: "LabReports",
                column: "SampleTicketId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabReports_Status",
                table: "LabReports",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_LabReportStatusHistories_ChangedAt",
                table: "LabReportStatusHistories",
                column: "ChangedAt");

            migrationBuilder.CreateIndex(
                name: "IX_LabReportStatusHistories_CreatedAt",
                table: "LabReportStatusHistories",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_LabReportStatusHistories_LabReportId",
                table: "LabReportStatusHistories",
                column: "LabReportId");

            migrationBuilder.CreateIndex(
                name: "IX_LabReportStatusHistories_NewStatus",
                table: "LabReportStatusHistories",
                column: "NewStatus");

            migrationBuilder.CreateIndex(
                name: "IX_LabReportTests_CreatedAt",
                table: "LabReportTests",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_LabReportTests_IsActive",
                table: "LabReportTests",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_LabReportTests_IsDeleted",
                table: "LabReportTests",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_LabReportTests_LabReportId",
                table: "LabReportTests",
                column: "LabReportId");

            migrationBuilder.CreateIndex(
                name: "IX_LabReportTests_LabReportId_MedicalTestId",
                table: "LabReportTests",
                columns: new[] { "LabReportId", "MedicalTestId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabReportTests_MedicalTestId",
                table: "LabReportTests",
                column: "MedicalTestId");

            migrationBuilder.CreateIndex(
                name: "IX_LabReportTests_PatientTestId",
                table: "LabReportTests",
                column: "PatientTestId");

            migrationBuilder.CreateIndex(
                name: "IX_LabReportUploads_CreatedAt",
                table: "LabReportUploads",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_LabReportUploads_IsActive",
                table: "LabReportUploads",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_LabReportUploads_IsDeleted",
                table: "LabReportUploads",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_LabReportUploads_IsFinal",
                table: "LabReportUploads",
                column: "IsFinal");

            migrationBuilder.CreateIndex(
                name: "IX_LabReportUploads_LabReportId",
                table: "LabReportUploads",
                column: "LabReportId");

            migrationBuilder.CreateIndex(
                name: "IX_LabReportUploads_ReplacedByLabReportUploadId",
                table: "LabReportUploads",
                column: "ReplacedByLabReportUploadId");

            migrationBuilder.CreateIndex(
                name: "IX_LabReportUploads_UploadedAt",
                table: "LabReportUploads",
                column: "UploadedAt");

            migrationBuilder.CreateIndex(
                name: "IX_LabReportUploads_UploadedByUserId",
                table: "LabReportUploads",
                column: "UploadedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationRoutes_BmuId",
                table: "LocationRoutes",
                column: "BmuId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationRoutes_CreatedAt",
                table: "LocationRoutes",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_LocationRoutes_IsActive",
                table: "LocationRoutes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_LocationRoutes_IsDeleted",
                table: "LocationRoutes",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_LocationRoutes_LaboratoryId",
                table: "LocationRoutes",
                column: "LaboratoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalTests_Code",
                table: "MedicalTests",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MedicalTests_CreatedAt",
                table: "MedicalTests",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalTests_IsActive",
                table: "MedicalTests",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalTests_IsDeleted",
                table: "MedicalTests",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalTests_Name",
                table: "MedicalTests",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_Code",
                table: "MenuItems",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_CreatedAt",
                table: "MenuItems",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_IsActive",
                table: "MenuItems",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_IsDeleted",
                table: "MenuItems",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_ParentMenuItemId",
                table: "MenuItems",
                column: "ParentMenuItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_ScreenId",
                table: "MenuItems",
                column: "ScreenId");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationTemplates_Code",
                table: "NotificationTemplates",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NotificationTemplates_CreatedAt",
                table: "NotificationTemplates",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationTemplates_IsActive",
                table: "NotificationTemplates",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationTemplates_IsDeleted",
                table: "NotificationTemplates",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationTemplates_Type_Channel",
                table: "NotificationTemplates",
                columns: new[] { "Type", "Channel" });

            migrationBuilder.CreateIndex(
                name: "IX_Patients_AreaId",
                table: "Patients",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_CityId",
                table: "Patients",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_Cnic",
                table: "Patients",
                column: "Cnic");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_ContactNumber",
                table: "Patients",
                column: "ContactNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_CreatedAt",
                table: "Patients",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_ExternalReference",
                table: "Patients",
                column: "ExternalReference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Patients_IsActive",
                table: "Patients",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_IsDeleted",
                table: "Patients",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_RegisteredAt",
                table: "Patients",
                column: "RegisteredAt");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_RegisteredByUserId",
                table: "Patients",
                column: "RegisteredByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientTests_CreatedAt",
                table: "PatientTests",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_PatientTests_IsActive",
                table: "PatientTests",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_PatientTests_IsDeleted",
                table: "PatientTests",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_PatientTests_MedicalTestId",
                table: "PatientTests",
                column: "MedicalTestId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientTests_PatientId",
                table: "PatientTests",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientTests_SampleTicketId",
                table: "PatientTests",
                column: "SampleTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientTests_SampleTicketId_MedicalTestId",
                table: "PatientTests",
                columns: new[] { "SampleTicketId", "MedicalTestId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_Code",
                table: "Permissions",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_CreatedAt",
                table: "Permissions",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_IsActive",
                table: "Permissions",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_IsDeleted",
                table: "Permissions",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_Module",
                table: "Permissions",
                column: "Module");

            migrationBuilder.CreateIndex(
                name: "IX_RiderBmuAutoAssignmentRules_BmuId",
                table: "RiderBmuAutoAssignmentRules",
                column: "BmuId");

            migrationBuilder.CreateIndex(
                name: "IX_RiderBmuAutoAssignmentRules_CreatedAt",
                table: "RiderBmuAutoAssignmentRules",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_RiderBmuAutoAssignmentRules_IsActive",
                table: "RiderBmuAutoAssignmentRules",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_RiderBmuAutoAssignmentRules_IsDeleted",
                table: "RiderBmuAutoAssignmentRules",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_RiderBmuAutoAssignmentRules_LaboratoryId",
                table: "RiderBmuAutoAssignmentRules",
                column: "LaboratoryId");

            migrationBuilder.CreateIndex(
                name: "IX_RiderBmuAutoAssignmentRules_Priority",
                table: "RiderBmuAutoAssignmentRules",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_RiderBmuAutoAssignmentRules_RiderId",
                table: "RiderBmuAutoAssignmentRules",
                column: "RiderId");

            migrationBuilder.CreateIndex(
                name: "IX_RiderBmuAutoAssignmentRules_RiderId_BmuId",
                table: "RiderBmuAutoAssignmentRules",
                columns: new[] { "RiderId", "BmuId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiderBmuAutoAssignmentRules_RiderUserId",
                table: "RiderBmuAutoAssignmentRules",
                column: "RiderUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RiderDeliveryConfirmations_BmuRiderAssignmentId",
                table: "RiderDeliveryConfirmations",
                column: "BmuRiderAssignmentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiderDeliveryConfirmations_CreatedAt",
                table: "RiderDeliveryConfirmations",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_RiderDeliveryConfirmations_DeliveredAt",
                table: "RiderDeliveryConfirmations",
                column: "DeliveredAt");

            migrationBuilder.CreateIndex(
                name: "IX_RiderDeliveryConfirmations_IsActive",
                table: "RiderDeliveryConfirmations",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_RiderDeliveryConfirmations_IsDeleted",
                table: "RiderDeliveryConfirmations",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_RiderDeliveryConfirmations_RiderId",
                table: "RiderDeliveryConfirmations",
                column: "RiderId");

            migrationBuilder.CreateIndex(
                name: "IX_RiderDeliveryConfirmations_RiderJourneyId",
                table: "RiderDeliveryConfirmations",
                column: "RiderJourneyId");

            migrationBuilder.CreateIndex(
                name: "IX_RiderJourneys_BmuRiderAssignmentId",
                table: "RiderJourneys",
                column: "BmuRiderAssignmentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiderJourneys_CreatedAt",
                table: "RiderJourneys",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_RiderJourneys_IsActive",
                table: "RiderJourneys",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_RiderJourneys_IsDeleted",
                table: "RiderJourneys",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_RiderJourneys_RiderId",
                table: "RiderJourneys",
                column: "RiderId");

            migrationBuilder.CreateIndex(
                name: "IX_RiderJourneys_RiderUserId",
                table: "RiderJourneys",
                column: "RiderUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RiderJourneys_StartedAt",
                table: "RiderJourneys",
                column: "StartedAt");

            migrationBuilder.CreateIndex(
                name: "IX_RiderJourneys_Status",
                table: "RiderJourneys",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_RiderJourneys_TimingStatus",
                table: "RiderJourneys",
                column: "TimingStatus");

            migrationBuilder.CreateIndex(
                name: "IX_RiderJourneyTrackings_CreatedAt",
                table: "RiderJourneyTrackings",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_RiderJourneyTrackings_RiderJourneyId",
                table: "RiderJourneyTrackings",
                column: "RiderJourneyId");

            migrationBuilder.CreateIndex(
                name: "IX_RiderJourneyTrackings_TrackedAt",
                table: "RiderJourneyTrackings",
                column: "TrackedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Riders_AreaId",
                table: "Riders",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_Riders_CityId",
                table: "Riders",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Riders_CreatedAt",
                table: "Riders",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Riders_IsActive",
                table: "Riders",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Riders_IsDeleted",
                table: "Riders",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Riders_RiderType",
                table: "Riders",
                column: "RiderType");

            migrationBuilder.CreateIndex(
                name: "IX_Riders_RiderUserId",
                table: "Riders",
                column: "RiderUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RoleClaims_RoleId",
                table: "RoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_CreatedAt",
                table: "RolePermissions",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_IsActive",
                table: "RolePermissions",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_IsDeleted",
                table: "RolePermissions",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_RoleId",
                table: "RolePermissions",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_RoleId_PermissionId",
                table: "RolePermissions",
                columns: new[] { "RoleId", "PermissionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_RoleId_ScreenId",
                table: "RolePermissions",
                columns: new[] { "RoleId", "ScreenId" });

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_ScreenId",
                table: "RolePermissions",
                column: "ScreenId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_CreatedAt",
                table: "Roles",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_IsActive",
                table: "Roles",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_IsDeleted",
                table: "Roles",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "Roles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodes_BarcodeStatus",
                table: "SampleBarcodes",
                column: "BarcodeStatus");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodes_BarcodeValue",
                table: "SampleBarcodes",
                column: "BarcodeValue",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodes_CNNumber",
                table: "SampleBarcodes",
                column: "CNNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodes_CreatedAt",
                table: "SampleBarcodes",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodes_CurrentSampleStatus",
                table: "SampleBarcodes",
                column: "CurrentSampleStatus");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodes_IsActive",
                table: "SampleBarcodes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodes_IsDeleted",
                table: "SampleBarcodes",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodes_PatientId",
                table: "SampleBarcodes",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodes_SampleBottleId",
                table: "SampleBarcodes",
                column: "SampleBottleId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodes_SampleTicketId",
                table: "SampleBarcodes",
                column: "SampleTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodes_UsedAt",
                table: "SampleBarcodes",
                column: "UsedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodes_UsedByBmuUserId",
                table: "SampleBarcodes",
                column: "UsedByBmuUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodeScanHistories_BarcodeValue",
                table: "SampleBarcodeScanHistories",
                column: "BarcodeValue");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodeScanHistories_BmuId",
                table: "SampleBarcodeScanHistories",
                column: "BmuId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodeScanHistories_CNNumber",
                table: "SampleBarcodeScanHistories",
                column: "CNNumber");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodeScanHistories_CreatedAt",
                table: "SampleBarcodeScanHistories",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodeScanHistories_LaboratoryId",
                table: "SampleBarcodeScanHistories",
                column: "LaboratoryId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodeScanHistories_RiderId",
                table: "SampleBarcodeScanHistories",
                column: "RiderId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodeScanHistories_SampleBarcodeId_ScanStage",
                table: "SampleBarcodeScanHistories",
                columns: new[] { "SampleBarcodeId", "ScanStage" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodeScanHistories_SampleTicketId",
                table: "SampleBarcodeScanHistories",
                column: "SampleTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodeScanHistories_ScannedAt",
                table: "SampleBarcodeScanHistories",
                column: "ScannedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodeScanHistories_ScannedByUserId",
                table: "SampleBarcodeScanHistories",
                column: "ScannedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodeScanHistories_ScanResult",
                table: "SampleBarcodeScanHistories",
                column: "ScanResult");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBarcodeScanHistories_ScanStage",
                table: "SampleBarcodeScanHistories",
                column: "ScanStage");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBottles_BottleNumber",
                table: "SampleBottles",
                column: "BottleNumber");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBottles_CreatedAt",
                table: "SampleBottles",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBottles_IsActive",
                table: "SampleBottles",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBottles_IsDeleted",
                table: "SampleBottles",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBottles_MedicalTestId",
                table: "SampleBottles",
                column: "MedicalTestId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleBottles_SampleTicketId",
                table: "SampleBottles",
                column: "SampleTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleCollectionConfirmations_ConfirmedAt",
                table: "SampleCollectionConfirmations",
                column: "ConfirmedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SampleCollectionConfirmations_ConfirmedByUserId",
                table: "SampleCollectionConfirmations",
                column: "ConfirmedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleCollectionConfirmations_CreatedAt",
                table: "SampleCollectionConfirmations",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SampleCollectionConfirmations_IsActive",
                table: "SampleCollectionConfirmations",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_SampleCollectionConfirmations_IsDeleted",
                table: "SampleCollectionConfirmations",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_SampleCollectionConfirmations_SampleTicketId",
                table: "SampleCollectionConfirmations",
                column: "SampleTicketId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SampleStatusHistories_ChangedAt",
                table: "SampleStatusHistories",
                column: "ChangedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SampleStatusHistories_CreatedAt",
                table: "SampleStatusHistories",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SampleStatusHistories_NewStatus",
                table: "SampleStatusHistories",
                column: "NewStatus");

            migrationBuilder.CreateIndex(
                name: "IX_SampleStatusHistories_SampleTicketId",
                table: "SampleStatusHistories",
                column: "SampleTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleTickets_BmuId",
                table: "SampleTickets",
                column: "BmuId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleTickets_BmuUserId",
                table: "SampleTickets",
                column: "BmuUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleTickets_CreatedAt",
                table: "SampleTickets",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SampleTickets_IsActive",
                table: "SampleTickets",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_SampleTickets_IsDeleted",
                table: "SampleTickets",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_SampleTickets_LaboratoryId",
                table: "SampleTickets",
                column: "LaboratoryId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleTickets_PatientId",
                table: "SampleTickets",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleTickets_RegistrationTime",
                table: "SampleTickets",
                column: "RegistrationTime");

            migrationBuilder.CreateIndex(
                name: "IX_SampleTickets_Status",
                table: "SampleTickets",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_SampleTickets_TicketNumber",
                table: "SampleTickets",
                column: "TicketNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Screens_Code",
                table: "Screens",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Screens_CreatedAt",
                table: "Screens",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Screens_IsActive",
                table: "Screens",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Screens_IsDeleted",
                table: "Screens",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Screens_Module",
                table: "Screens",
                column: "Module");

            migrationBuilder.CreateIndex(
                name: "IX_SmsNotificationLogs_CreatedAt",
                table: "SmsNotificationLogs",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SmsNotificationLogs_LabReportId",
                table: "SmsNotificationLogs",
                column: "LabReportId");

            migrationBuilder.CreateIndex(
                name: "IX_SmsNotificationLogs_PatientId",
                table: "SmsNotificationLogs",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_SmsNotificationLogs_SampleTicketId",
                table: "SmsNotificationLogs",
                column: "SampleTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_SmsNotificationLogs_SentAt",
                table: "SmsNotificationLogs",
                column: "SentAt");

            migrationBuilder.CreateIndex(
                name: "IX_SmsNotificationLogs_Status",
                table: "SmsNotificationLogs",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_TargetDeliveryTimes_BmuId",
                table: "TargetDeliveryTimes",
                column: "BmuId");

            migrationBuilder.CreateIndex(
                name: "IX_TargetDeliveryTimes_CreatedAt",
                table: "TargetDeliveryTimes",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_TargetDeliveryTimes_EffectiveFrom",
                table: "TargetDeliveryTimes",
                column: "EffectiveFrom");

            migrationBuilder.CreateIndex(
                name: "IX_TargetDeliveryTimes_IsActive",
                table: "TargetDeliveryTimes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_TargetDeliveryTimes_IsDeleted",
                table: "TargetDeliveryTimes",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TargetDeliveryTimes_LaboratoryId",
                table: "TargetDeliveryTimes",
                column: "LaboratoryId");

            migrationBuilder.CreateIndex(
                name: "IX_UserClaims_UserId",
                table: "UserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLogins_UserId",
                table: "UserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissions_CreatedAt",
                table: "UserPermissions",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissions_IsActive",
                table: "UserPermissions",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissions_IsDeleted",
                table: "UserPermissions",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissions_PermissionId",
                table: "UserPermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissions_ScreenId",
                table: "UserPermissions",
                column: "ScreenId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissions_UserId",
                table: "UserPermissions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissions_UserId_PermissionId",
                table: "UserPermissions",
                columns: new[] { "UserId", "PermissionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissions_UserId_ScreenId",
                table: "UserPermissions",
                columns: new[] { "UserId", "ScreenId" });

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_AreaId",
                table: "UserProfiles",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_BmuId",
                table: "UserProfiles",
                column: "BmuId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_CityId",
                table: "UserProfiles",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_CreatedAt",
                table: "UserProfiles",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_IsActive",
                table: "UserProfiles",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_IsDeleted",
                table: "UserProfiles",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_LaboratoryId",
                table: "UserProfiles",
                column: "LaboratoryId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_RiderId",
                table: "UserProfiles",
                column: "RiderId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_UserId",
                table: "UserProfiles",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_UserType",
                table: "UserProfiles",
                column: "UserType");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "Users",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_Users_CreatedAt",
                table: "Users",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Users_IsActive",
                table: "Users",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Users_IsDeleted",
                table: "Users",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "Users",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppNotificationLogs_CreatedAt",
                table: "WhatsAppNotificationLogs",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppNotificationLogs_LabReportId",
                table: "WhatsAppNotificationLogs",
                column: "LabReportId");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppNotificationLogs_PatientId",
                table: "WhatsAppNotificationLogs",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppNotificationLogs_SampleTicketId",
                table: "WhatsAppNotificationLogs",
                column: "SampleTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppNotificationLogs_SentAt",
                table: "WhatsAppNotificationLogs",
                column: "SentAt");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppNotificationLogs_Status",
                table: "WhatsAppNotificationLogs",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "BmuRiderAssignmentItems");

            migrationBuilder.DropTable(
                name: "LaboratorySampleReceivingItems");

            migrationBuilder.DropTable(
                name: "LabReportStatusHistories");

            migrationBuilder.DropTable(
                name: "LabReportTests");

            migrationBuilder.DropTable(
                name: "LabReportUploads");

            migrationBuilder.DropTable(
                name: "LocationRoutes");

            migrationBuilder.DropTable(
                name: "MenuItems");

            migrationBuilder.DropTable(
                name: "NotificationTemplates");

            migrationBuilder.DropTable(
                name: "RiderDeliveryConfirmations");

            migrationBuilder.DropTable(
                name: "RiderJourneyTrackings");

            migrationBuilder.DropTable(
                name: "RoleClaims");

            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "SampleBarcodeScanHistories");

            migrationBuilder.DropTable(
                name: "SampleCollectionConfirmations");

            migrationBuilder.DropTable(
                name: "SampleStatusHistories");

            migrationBuilder.DropTable(
                name: "SmsNotificationLogs");

            migrationBuilder.DropTable(
                name: "TargetDeliveryTimes");

            migrationBuilder.DropTable(
                name: "UserClaims");

            migrationBuilder.DropTable(
                name: "UserLogins");

            migrationBuilder.DropTable(
                name: "UserPermissions");

            migrationBuilder.DropTable(
                name: "UserProfiles");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "UserTokens");

            migrationBuilder.DropTable(
                name: "WhatsAppNotificationLogs");

            migrationBuilder.DropTable(
                name: "LaboratorySampleReceivings");

            migrationBuilder.DropTable(
                name: "PatientTests");

            migrationBuilder.DropTable(
                name: "RiderJourneys");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "Screens");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "LabReports");

            migrationBuilder.DropTable(
                name: "BmuRiderAssignments");

            migrationBuilder.DropTable(
                name: "SampleBarcodes");

            migrationBuilder.DropTable(
                name: "RiderBmuAutoAssignmentRules");

            migrationBuilder.DropTable(
                name: "SampleBottles");

            migrationBuilder.DropTable(
                name: "Riders");

            migrationBuilder.DropTable(
                name: "MedicalTests");

            migrationBuilder.DropTable(
                name: "SampleTickets");

            migrationBuilder.DropTable(
                name: "Bmus");

            migrationBuilder.DropTable(
                name: "Patients");

            migrationBuilder.DropTable(
                name: "Laboratories");

            migrationBuilder.DropTable(
                name: "Areas");

            migrationBuilder.DropTable(
                name: "Cities");
        }
    }
}
