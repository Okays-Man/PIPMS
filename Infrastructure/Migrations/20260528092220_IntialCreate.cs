using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class IntialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConstructionTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConstructionTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OutboxMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OccurredOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProcessedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Error = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RetryCount = table.Column<int>(type: "int", nullable: false),
                    LockedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LockedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutboxMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Policies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PolicyNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    InsuredName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ContactNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EmailAddress = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CitizenshipNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PropertyTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropertyTypeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ConstructionTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConstructionTypeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    YearBuilt = table.Column<int>(type: "int", nullable: false),
                    NumberOfFloors = table.Column<int>(type: "int", nullable: false),
                    ProvinceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProvinceName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DistrictId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DistrictName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MunicipalityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MunicipalityName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    SumInsuredAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SumInsuredCurrency = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    PremiumAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PremiumCurrency = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    RiskTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RiskTypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Policies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Provinces",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Provinces", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RiskTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Districts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProvinceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Districts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Districts_Provinces_ProvinceId",
                        column: x => x.ProvinceId,
                        principalTable: "Provinces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleClaims_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserClaims_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_UserLogins_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserTokens",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_UserTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Municipalities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DistrictId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Municipalities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Municipalities_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "ConstructionTypes",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "Name", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("e0000001-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "RCC", null, null },
                    { new Guid("e0000002-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Load Bearing", null, null },
                    { new Guid("e0000003-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Steel Frame", null, null }
                });

            migrationBuilder.InsertData(
                table: "Policies",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "PolicyNumber", "UpdatedAt", "UpdatedBy", "PremiumAmount", "PremiumCurrency", "SumInsuredAmount", "SumInsuredCurrency", "DistrictId", "DistrictName", "MunicipalityId", "MunicipalityName", "ProvinceId", "ProvinceName", "Latitude", "Longitude", "CitizenshipNumber", "ContactNumber", "EmailAddress", "InsuredName", "EndDate", "StartDate", "ConstructionTypeId", "ConstructionTypeName", "NumberOfFloors", "PropertyTypeId", "PropertyTypeName", "YearBuilt", "RiskTypeId", "RiskTypeName" },
                values: new object[,]
                {
                    { new Guid("90000001-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "POL-2026-KTM-01", null, null, 20000m, "NPR", 12000000m, "NPR", new Guid("b0000004-0000-0000-0000-000000000000"), "Kathmandu", new Guid("c0000006-0000-0000-0000-000000000000"), "Kathmandu Metropolitan", new Guid("a0000003-0000-0000-0000-000000000000"), "Bagmati", 27.712, 85.312899999999999, "27-01-79-111", "9841234567", "rabindra@test.com", "Rabindra Kumar Lamicchane", new DateOnly(2027, 1, 15), new DateOnly(2026, 1, 15), new Guid("e0000001-0000-0000-0000-000000000000"), "RCC", 3, new Guid("d0000002-0000-0000-0000-000000000000"), "Residential", 2021, new Guid("f0000002-0000-0000-0000-000000000000"), "Medium" },
                    { new Guid("90000002-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "POL-2026-LAL-02", null, null, 15000m, "NPR", 8500000m, "NPR", new Guid("b0000005-0000-0000-0000-000000000000"), "Lalitpur", new Guid("c0000007-0000-0000-0000-000000000000"), "Lalitpur Metropolitan", new Guid("a0000003-0000-0000-0000-000000000000"), "Bagmati", 27.671199999999999, 85.318799999999996, "28-02-80-222", "9851000000", "ejan@test.com", "Ejan Shrestha", new DateOnly(2027, 2, 10), new DateOnly(2026, 2, 10), new Guid("e0000003-0000-0000-0000-000000000000"), "Steel Frame", 5, new Guid("d0000001-0000-0000-0000-000000000000"), "Commercial", 2018, new Guid("f0000001-0000-0000-0000-000000000000"), "Low" },
                    { new Guid("90000003-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "POL-2026-JHP-03", null, null, 18000m, "NPR", 9000000m, "NPR", new Guid("b0000001-0000-0000-0000-000000000000"), "Jhapa", new Guid("c0000001-0000-0000-0000-000000000000"), "Birtamod Municipality", new Guid("a0000001-0000-0000-0000-000000000000"), "Koshi", 26.635000000000002, 87.980000000000004, "01-02-03-333", "9801234567", "krisha@test.com", "Krisha Shrestha", new DateOnly(2027, 3, 1), new DateOnly(2026, 3, 1), new Guid("e0000001-0000-0000-0000-000000000000"), "RCC", 2, new Guid("d0000002-0000-0000-0000-000000000000"), "Residential", 2020, new Guid("f0000002-0000-0000-0000-000000000000"), "Medium" },
                    { new Guid("90000004-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "POL-2026-KSK-04", null, null, 30000m, "NPR", 15000000m, "NPR", new Guid("b0000006-0000-0000-0000-000000000000"), "Kaski", new Guid("c0000008-0000-0000-0000-000000000000"), "Pokhara Metropolitan", new Guid("a0000004-0000-0000-0000-000000000000"), "Gandaki", 28.215, 83.989999999999995, "04-05-06-444", "9861234567", "prakash@test.com", "Prakash Dhakal", new DateOnly(2027, 4, 12), new DateOnly(2026, 4, 12), new Guid("e0000003-0000-0000-0000-000000000000"), "Steel Frame", 2, new Guid("d0000003-0000-0000-0000-000000000000"), "Industrial", 2015, new Guid("f0000003-0000-0000-0000-000000000000"), "High" },
                    { new Guid("90000005-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "POL-2026-SRK-05", null, null, 12000m, "NPR", 6000000m, "NPR", new Guid("b0000008-0000-0000-0000-000000000000"), "Surkhet", new Guid("c0000010-0000-0000-0000-000000000000"), "Birendranagar Municipality", new Guid("a0000006-0000-0000-0000-000000000000"), "Karnali", 28.601199999999999, 81.635000000000005, "29-01-81-555", "9812345678", "suraj@test.com", "Suraj Khadka", new DateOnly(2027, 5, 10), new DateOnly(2026, 5, 10), new Guid("e0000002-0000-0000-0000-000000000000"), "Load Bearing", 2, new Guid("d0000002-0000-0000-0000-000000000000"), "Residential", 2011, new Guid("f0000003-0000-0000-0000-000000000000"), "High" },
                    { new Guid("90000006-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "POL-2026-DHN-06", null, null, 14000m, "NPR", 7500000m, "NPR", new Guid("b0000003-0000-0000-0000-000000000000"), "Dhanusha", new Guid("c0000005-0000-0000-0000-000000000000"), "Janakpur Sub-Metropolitan", new Guid("a0000002-0000-0000-0000-000000000000"), "Madhesh", 26.7288, 85.924999999999997, "30-03-82-666", "9841000111", "ramesh@test.com", "Ramesh Mahato", new DateOnly(2027, 3, 20), new DateOnly(2026, 3, 20), new Guid("e0000001-0000-0000-0000-000000000000"), "RCC", 4, new Guid("d0000001-0000-0000-0000-000000000000"), "Commercial", 2019, new Guid("f0000002-0000-0000-0000-000000000000"), "Medium" },
                    { new Guid("90000007-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "POL-2026-RUP-07", null, null, 90000m, "NPR", 50000000m, "NPR", new Guid("b0000007-0000-0000-0000-000000000000"), "Rupandehi", new Guid("c0000009-0000-0000-0000-000000000000"), "Butwal Sub-Metropolitan", new Guid("a0000005-0000-0000-0000-000000000000"), "Lumbini", 27.702000000000002, 83.450999999999993, "31-04-83-777", "9851010101", "binod@test.com", "Binod Chaudhary", new DateOnly(2027, 1, 1), new DateOnly(2026, 1, 1), new Guid("e0000003-0000-0000-0000-000000000000"), "Steel Frame", 8, new Guid("d0000001-0000-0000-0000-000000000000"), "Commercial", 2022, new Guid("f0000003-0000-0000-0000-000000000000"), "High" },
                    { new Guid("90000008-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "POL-2026-KLL-08", null, null, 10000m, "NPR", 5000000m, "NPR", new Guid("b0000009-0000-0000-0000-000000000000"), "Kailali", new Guid("c0000011-0000-0000-0000-000000000000"), "Dhangadhi Sub-Metropolitan", new Guid("a0000007-0000-0000-0000-000000000000"), "Sudurpashchim", 28.684999999999999, 80.584999999999994, "32-05-84-888", "9862020202", "maya@test.com", "Maya Bam", new DateOnly(2027, 6, 1), new DateOnly(2026, 6, 1), new Guid("e0000002-0000-0000-0000-000000000000"), "Load Bearing", 2, new Guid("d0000002-0000-0000-0000-000000000000"), "Residential", 2014, new Guid("f0000001-0000-0000-0000-000000000000"), "Low" },
                    { new Guid("90000009-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "POL-2026-JHP-09", null, null, 22000m, "NPR", 11000000m, "NPR", new Guid("b0000001-0000-0000-0000-000000000000"), "Jhapa", new Guid("c0000002-0000-0000-0000-000000000000"), "Damak Municipality", new Guid("a0000001-0000-0000-0000-000000000000"), "Koshi", 26.669, 87.685000000000002, "33-06-85-999", "9813030303", "hari@test.com", "Hari Prasad", new DateOnly(2027, 2, 28), new DateOnly(2026, 2, 28), new Guid("e0000001-0000-0000-0000-000000000000"), "RCC", 3, new Guid("d0000001-0000-0000-0000-000000000000"), "Commercial", 2017, new Guid("f0000002-0000-0000-0000-000000000000"), "Medium" },
                    { new Guid("90000010-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "POL-2026-MOR-10", null, null, 28000m, "NPR", 14000000m, "NPR", new Guid("b0000002-0000-0000-0000-000000000000"), "Morang", new Guid("c0000004-0000-0000-0000-000000000000"), "Biratnagar Metropolitan", new Guid("a0000001-0000-0000-0000-000000000000"), "Koshi", 26.452999999999999, 87.272000000000006, "34-07-86-000", "9804040404", "gita@test.com", "Gita Thapa", new DateOnly(2027, 5, 15), new DateOnly(2026, 5, 15), new Guid("e0000003-0000-0000-0000-000000000000"), "Steel Frame", 3, new Guid("d0000003-0000-0000-0000-000000000000"), "Industrial", 2016, new Guid("f0000003-0000-0000-0000-000000000000"), "High" }
                });

            migrationBuilder.InsertData(
                table: "PropertyTypes",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "Name", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("d0000001-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Commercial", null, null },
                    { new Guid("d0000002-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Residential", null, null },
                    { new Guid("d0000003-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Industrial", null, null }
                });

            migrationBuilder.InsertData(
                table: "Provinces",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "Name", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("a0000001-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Koshi", null, null },
                    { new Guid("a0000002-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Madhesh", null, null },
                    { new Guid("a0000003-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Bagmati", null, null },
                    { new Guid("a0000004-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Gandaki", null, null },
                    { new Guid("a0000005-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Lumbini", null, null },
                    { new Guid("a0000006-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Karnali", null, null },
                    { new Guid("a0000007-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Sudurpashchim", null, null }
                });

            migrationBuilder.InsertData(
                table: "RiskTypes",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "Name", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("f0000001-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Low", null, null },
                    { new Guid("f0000002-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Medium", null, null },
                    { new Guid("f0000003-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "High", null, null }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), "11111111-1111-1111-1111-111111111111", "Admin", "ADMIN" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FullName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("22222222-2222-2222-2222-222222222222"), 0, "66666666-6666-6666-6666-666666666666", "admin@pipms.com", true, "System Administrator", false, null, "ADMIN@PIPMS.COM", "ADMIN@PIPMS.COM", "AQAAAAIAAYagAAAAEODdXfoJg9QaIh0KZuwdn5m+jzFPc7tq7ok2hEqqTSkV1L7p1DuI3ppSLI4uG/md0g==", null, false, "55555555-5555-5555-5555-555555555555", false, "admin@pipms.com" });

            migrationBuilder.InsertData(
                table: "Districts",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "Name", "ProvinceId", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("b0000001-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Jhapa", new Guid("a0000001-0000-0000-0000-000000000000"), null, null },
                    { new Guid("b0000002-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Morang", new Guid("a0000001-0000-0000-0000-000000000000"), null, null },
                    { new Guid("b0000003-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Dhanusha", new Guid("a0000002-0000-0000-0000-000000000000"), null, null },
                    { new Guid("b0000004-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Kathmandu", new Guid("a0000003-0000-0000-0000-000000000000"), null, null },
                    { new Guid("b0000005-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Lalitpur", new Guid("a0000003-0000-0000-0000-000000000000"), null, null },
                    { new Guid("b0000006-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Kaski", new Guid("a0000004-0000-0000-0000-000000000000"), null, null },
                    { new Guid("b0000007-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Rupandehi", new Guid("a0000005-0000-0000-0000-000000000000"), null, null },
                    { new Guid("b0000008-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Surkhet", new Guid("a0000006-0000-0000-0000-000000000000"), null, null },
                    { new Guid("b0000009-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), "Kailali", new Guid("a0000007-0000-0000-0000-000000000000"), null, null }
                });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), new Guid("22222222-2222-2222-2222-222222222222") });

            migrationBuilder.InsertData(
                table: "Municipalities",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "DistrictId", "Name", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("c0000001-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), new Guid("b0000001-0000-0000-0000-000000000000"), "Birtamod Municipality", null, null },
                    { new Guid("c0000002-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), new Guid("b0000001-0000-0000-0000-000000000000"), "Damak Municipality", null, null },
                    { new Guid("c0000003-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), new Guid("b0000001-0000-0000-0000-000000000000"), "Bhadrapur Municipality", null, null },
                    { new Guid("c0000004-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), new Guid("b0000002-0000-0000-0000-000000000000"), "Biratnagar Metropolitan", null, null },
                    { new Guid("c0000005-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), new Guid("b0000003-0000-0000-0000-000000000000"), "Janakpur Sub-Metropolitan", null, null },
                    { new Guid("c0000006-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), new Guid("b0000004-0000-0000-0000-000000000000"), "Kathmandu Metropolitan", null, null },
                    { new Guid("c0000007-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), new Guid("b0000005-0000-0000-0000-000000000000"), "Lalitpur Metropolitan", null, null },
                    { new Guid("c0000008-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), new Guid("b0000006-0000-0000-0000-000000000000"), "Pokhara Metropolitan", null, null },
                    { new Guid("c0000009-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), new Guid("b0000007-0000-0000-0000-000000000000"), "Butwal Sub-Metropolitan", null, null },
                    { new Guid("c0000010-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), new Guid("b0000008-0000-0000-0000-000000000000"), "Birendranagar Municipality", null, null },
                    { new Guid("c0000011-0000-0000-0000-000000000000"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), new Guid("b0000009-0000-0000-0000-000000000000"), "Dhangadhi Sub-Metropolitan", null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Districts_ProvinceId",
                table: "Districts",
                column: "ProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_Municipalities_DistrictId",
                table: "Municipalities",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_ProcessedOn_LockedOn_OccurredOn",
                table: "OutboxMessages",
                columns: new[] { "ProcessedOn", "LockedOn", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_Policies_InsuredName",
                table: "Policies",
                column: "InsuredName");

            migrationBuilder.CreateIndex(
                name: "IX_Policies_PolicyNumber",
                table: "Policies",
                column: "PolicyNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Policies_ProvinceId_DistrictId",
                table: "Policies",
                columns: new[] { "ProvinceId", "DistrictId" });

            migrationBuilder.CreateIndex(
                name: "IX_Policies_RiskTypeId",
                table: "Policies",
                column: "RiskTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Policies_StartDate",
                table: "Policies",
                column: "StartDate");

            migrationBuilder.CreateIndex(
                name: "IX_RoleClaims_RoleId",
                table: "RoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "Roles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserClaims_UserId",
                table: "UserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLogins_UserId",
                table: "UserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "Users",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "Users",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConstructionTypes");

            migrationBuilder.DropTable(
                name: "Municipalities");

            migrationBuilder.DropTable(
                name: "OutboxMessages");

            migrationBuilder.DropTable(
                name: "Policies");

            migrationBuilder.DropTable(
                name: "PropertyTypes");

            migrationBuilder.DropTable(
                name: "RiskTypes");

            migrationBuilder.DropTable(
                name: "RoleClaims");

            migrationBuilder.DropTable(
                name: "UserClaims");

            migrationBuilder.DropTable(
                name: "UserLogins");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "UserTokens");

            migrationBuilder.DropTable(
                name: "Districts");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Provinces");
        }
    }
}
