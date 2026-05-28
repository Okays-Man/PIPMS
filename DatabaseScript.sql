IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE TABLE [ConstructionTypes] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [CreatedBy] uniqueidentifier NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedBy] uniqueidentifier NULL,
        [UpdatedAt] datetime2 NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_ConstructionTypes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE TABLE [OutboxMessages] (
        [Id] uniqueidentifier NOT NULL,
        [Type] nvarchar(max) NOT NULL,
        [Content] nvarchar(max) NOT NULL,
        [OccurredOn] datetime2 NOT NULL,
        [ProcessedOn] datetime2 NULL,
        [Error] nvarchar(max) NULL,
        [RetryCount] int NOT NULL,
        [LockedOn] datetime2 NULL,
        [LockedBy] nvarchar(max) NULL,
        CONSTRAINT [PK_OutboxMessages] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE TABLE [Policies] (
        [Id] uniqueidentifier NOT NULL,
        [PolicyNumber] nvarchar(50) NOT NULL,
        [InsuredName] nvarchar(150) NOT NULL,
        [ContactNumber] nvarchar(20) NOT NULL,
        [EmailAddress] nvarchar(150) NOT NULL,
        [CitizenshipNumber] nvarchar(50) NOT NULL,
        [PropertyTypeId] uniqueidentifier NOT NULL,
        [PropertyTypeName] nvarchar(100) NOT NULL,
        [ConstructionTypeId] uniqueidentifier NOT NULL,
        [ConstructionTypeName] nvarchar(100) NOT NULL,
        [YearBuilt] int NOT NULL,
        [NumberOfFloors] int NOT NULL,
        [ProvinceId] uniqueidentifier NOT NULL,
        [ProvinceName] nvarchar(100) NOT NULL,
        [DistrictId] uniqueidentifier NOT NULL,
        [DistrictName] nvarchar(100) NOT NULL,
        [MunicipalityId] uniqueidentifier NOT NULL,
        [MunicipalityName] nvarchar(100) NOT NULL,
        [Latitude] float NOT NULL,
        [Longitude] float NOT NULL,
        [SumInsuredAmount] decimal(18,2) NOT NULL,
        [SumInsuredCurrency] nvarchar(5) NOT NULL,
        [PremiumAmount] decimal(18,2) NOT NULL,
        [PremiumCurrency] nvarchar(5) NOT NULL,
        [RiskTypeId] uniqueidentifier NOT NULL,
        [RiskTypeName] nvarchar(50) NOT NULL,
        [StartDate] date NOT NULL,
        [EndDate] date NOT NULL,
        [CreatedBy] uniqueidentifier NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedBy] uniqueidentifier NULL,
        [UpdatedAt] datetime2 NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Policies] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE TABLE [PropertyTypes] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [CreatedBy] uniqueidentifier NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedBy] uniqueidentifier NULL,
        [UpdatedAt] datetime2 NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_PropertyTypes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE TABLE [Provinces] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [CreatedBy] uniqueidentifier NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedBy] uniqueidentifier NULL,
        [UpdatedAt] datetime2 NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Provinces] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE TABLE [RiskTypes] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [CreatedBy] uniqueidentifier NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedBy] uniqueidentifier NULL,
        [UpdatedAt] datetime2 NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_RiskTypes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE TABLE [Roles] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE TABLE [Users] (
        [Id] uniqueidentifier NOT NULL,
        [FullName] nvarchar(max) NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE TABLE [Districts] (
        [Id] uniqueidentifier NOT NULL,
        [ProvinceId] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [CreatedBy] uniqueidentifier NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedBy] uniqueidentifier NULL,
        [UpdatedAt] datetime2 NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Districts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Districts_Provinces_ProvinceId] FOREIGN KEY ([ProvinceId]) REFERENCES [Provinces] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE TABLE [RoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] uniqueidentifier NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_RoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoleClaims_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE TABLE [UserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] uniqueidentifier NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_UserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserClaims_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE TABLE [UserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_UserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_UserLogins_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE TABLE [UserRoles] (
        [UserId] uniqueidentifier NOT NULL,
        [RoleId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE TABLE [UserTokens] (
        [UserId] uniqueidentifier NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_UserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_UserTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE TABLE [Municipalities] (
        [Id] uniqueidentifier NOT NULL,
        [DistrictId] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [CreatedBy] uniqueidentifier NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedBy] uniqueidentifier NULL,
        [UpdatedAt] datetime2 NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Municipalities] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Municipalities_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'Name', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[ConstructionTypes]'))
        SET IDENTITY_INSERT [ConstructionTypes] ON;
    EXEC(N'INSERT INTO [ConstructionTypes] ([Id], [CreatedAt], [CreatedBy], [Name], [UpdatedAt], [UpdatedBy])
    VALUES (''e0000001-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''RCC'', NULL, NULL),
    (''e0000002-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Load Bearing'', NULL, NULL),
    (''e0000003-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Steel Frame'', NULL, NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'Name', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[ConstructionTypes]'))
        SET IDENTITY_INSERT [ConstructionTypes] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'PolicyNumber', N'UpdatedAt', N'UpdatedBy', N'PremiumAmount', N'PremiumCurrency', N'SumInsuredAmount', N'SumInsuredCurrency', N'DistrictId', N'DistrictName', N'MunicipalityId', N'MunicipalityName', N'ProvinceId', N'ProvinceName', N'Latitude', N'Longitude', N'CitizenshipNumber', N'ContactNumber', N'EmailAddress', N'InsuredName', N'EndDate', N'StartDate', N'ConstructionTypeId', N'ConstructionTypeName', N'NumberOfFloors', N'PropertyTypeId', N'PropertyTypeName', N'YearBuilt', N'RiskTypeId', N'RiskTypeName') AND [object_id] = OBJECT_ID(N'[Policies]'))
        SET IDENTITY_INSERT [Policies] ON;
    EXEC(N'INSERT INTO [Policies] ([Id], [CreatedAt], [CreatedBy], [PolicyNumber], [UpdatedAt], [UpdatedBy], [PremiumAmount], [PremiumCurrency], [SumInsuredAmount], [SumInsuredCurrency], [DistrictId], [DistrictName], [MunicipalityId], [MunicipalityName], [ProvinceId], [ProvinceName], [Latitude], [Longitude], [CitizenshipNumber], [ContactNumber], [EmailAddress], [InsuredName], [EndDate], [StartDate], [ConstructionTypeId], [ConstructionTypeName], [NumberOfFloors], [PropertyTypeId], [PropertyTypeName], [YearBuilt], [RiskTypeId], [RiskTypeName])
    VALUES (''90000001-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''POL-2026-KTM-01'', NULL, NULL, 20000.0, N''NPR'', 12000000.0, N''NPR'', ''b0000004-0000-0000-0000-000000000000'', N''Kathmandu'', ''c0000006-0000-0000-0000-000000000000'', N''Kathmandu Metropolitan'', ''a0000003-0000-0000-0000-000000000000'', N''Bagmati'', 27.712E0, 85.312899999999999E0, N''27-01-79-111'', N''9841234567'', N''rabindra@test.com'', N''Rabindra Kumar Lamicchane'', ''2027-01-15'', ''2026-01-15'', ''e0000001-0000-0000-0000-000000000000'', N''RCC'', 3, ''d0000002-0000-0000-0000-000000000000'', N''Residential'', 2021, ''f0000002-0000-0000-0000-000000000000'', N''Medium''),
    (''90000002-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''POL-2026-LAL-02'', NULL, NULL, 15000.0, N''NPR'', 8500000.0, N''NPR'', ''b0000005-0000-0000-0000-000000000000'', N''Lalitpur'', ''c0000007-0000-0000-0000-000000000000'', N''Lalitpur Metropolitan'', ''a0000003-0000-0000-0000-000000000000'', N''Bagmati'', 27.671199999999999E0, 85.318799999999996E0, N''28-02-80-222'', N''9851000000'', N''ejan@test.com'', N''Ejan Shrestha'', ''2027-02-10'', ''2026-02-10'', ''e0000003-0000-0000-0000-000000000000'', N''Steel Frame'', 5, ''d0000001-0000-0000-0000-000000000000'', N''Commercial'', 2018, ''f0000001-0000-0000-0000-000000000000'', N''Low''),
    (''90000003-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''POL-2026-JHP-03'', NULL, NULL, 18000.0, N''NPR'', 9000000.0, N''NPR'', ''b0000001-0000-0000-0000-000000000000'', N''Jhapa'', ''c0000001-0000-0000-0000-000000000000'', N''Birtamod Municipality'', ''a0000001-0000-0000-0000-000000000000'', N''Koshi'', 26.635000000000002E0, 87.980000000000004E0, N''01-02-03-333'', N''9801234567'', N''krisha@test.com'', N''Krisha Shrestha'', ''2027-03-01'', ''2026-03-01'', ''e0000001-0000-0000-0000-000000000000'', N''RCC'', 2, ''d0000002-0000-0000-0000-000000000000'', N''Residential'', 2020, ''f0000002-0000-0000-0000-000000000000'', N''Medium''),
    (''90000004-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''POL-2026-KSK-04'', NULL, NULL, 30000.0, N''NPR'', 15000000.0, N''NPR'', ''b0000006-0000-0000-0000-000000000000'', N''Kaski'', ''c0000008-0000-0000-0000-000000000000'', N''Pokhara Metropolitan'', ''a0000004-0000-0000-0000-000000000000'', N''Gandaki'', 28.215E0, 83.989999999999995E0, N''04-05-06-444'', N''9861234567'', N''prakash@test.com'', N''Prakash Dhakal'', ''2027-04-12'', ''2026-04-12'', ''e0000003-0000-0000-0000-000000000000'', N''Steel Frame'', 2, ''d0000003-0000-0000-0000-000000000000'', N''Industrial'', 2015, ''f0000003-0000-0000-0000-000000000000'', N''High''),
    (''90000005-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''POL-2026-SRK-05'', NULL, NULL, 12000.0, N''NPR'', 6000000.0, N''NPR'', ''b0000008-0000-0000-0000-000000000000'', N''Surkhet'', ''c0000010-0000-0000-0000-000000000000'', N''Birendranagar Municipality'', ''a0000006-0000-0000-0000-000000000000'', N''Karnali'', 28.601199999999999E0, 81.635000000000005E0, N''29-01-81-555'', N''9812345678'', N''suraj@test.com'', N''Suraj Khadka'', ''2027-05-10'', ''2026-05-10'', ''e0000002-0000-0000-0000-000000000000'', N''Load Bearing'', 2, ''d0000002-0000-0000-0000-000000000000'', N''Residential'', 2011, ''f0000003-0000-0000-0000-000000000000'', N''High''),
    (''90000006-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''POL-2026-DHN-06'', NULL, NULL, 14000.0, N''NPR'', 7500000.0, N''NPR'', ''b0000003-0000-0000-0000-000000000000'', N''Dhanusha'', ''c0000005-0000-0000-0000-000000000000'', N''Janakpur Sub-Metropolitan'', ''a0000002-0000-0000-0000-000000000000'', N''Madhesh'', 26.7288E0, 85.924999999999997E0, N''30-03-82-666'', N''9841000111'', N''ramesh@test.com'', N''Ramesh Mahato'', ''2027-03-20'', ''2026-03-20'', ''e0000001-0000-0000-0000-000000000000'', N''RCC'', 4, ''d0000001-0000-0000-0000-000000000000'', N''Commercial'', 2019, ''f0000002-0000-0000-0000-000000000000'', N''Medium''),
    (''90000007-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''POL-2026-RUP-07'', NULL, NULL, 90000.0, N''NPR'', 50000000.0, N''NPR'', ''b0000007-0000-0000-0000-000000000000'', N''Rupandehi'', ''c0000009-0000-0000-0000-000000000000'', N''Butwal Sub-Metropolitan'', ''a0000005-0000-0000-0000-000000000000'', N''Lumbini'', 27.702000000000002E0, 83.450999999999993E0, N''31-04-83-777'', N''9851010101'', N''binod@test.com'', N''Binod Chaudhary'', ''2027-01-01'', ''2026-01-01'', ''e0000003-0000-0000-0000-000000000000'', N''Steel Frame'', 8, ''d0000001-0000-0000-0000-000000000000'', N''Commercial'', 2022, ''f0000003-0000-0000-0000-000000000000'', N''High''),
    (''90000008-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''POL-2026-KLL-08'', NULL, NULL, 10000.0, N''NPR'', 5000000.0, N''NPR'', ''b0000009-0000-0000-0000-000000000000'', N''Kailali'', ''c0000011-0000-0000-0000-000000000000'', N''Dhangadhi Sub-Metropolitan'', ''a0000007-0000-0000-0000-000000000000'', N''Sudurpashchim'', 28.684999999999999E0, 80.584999999999994E0, N''32-05-84-888'', N''9862020202'', N''maya@test.com'', N''Maya Bam'', ''2027-06-01'', ''2026-06-01'', ''e0000002-0000-0000-0000-000000000000'', N''Load Bearing'', 2, ''d0000002-0000-0000-0000-000000000000'', N''Residential'', 2014, ''f0000001-0000-0000-0000-000000000000'', N''Low''),
    (''90000009-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''POL-2026-JHP-09'', NULL, NULL, 22000.0, N''NPR'', 11000000.0, N''NPR'', ''b0000001-0000-0000-0000-000000000000'', N''Jhapa'', ''c0000002-0000-0000-0000-000000000000'', N''Damak Municipality'', ''a0000001-0000-0000-0000-000000000000'', N''Koshi'', 26.669E0, 87.685000000000002E0, N''33-06-85-999'', N''9813030303'', N''hari@test.com'', N''Hari Prasad'', ''2027-02-28'', ''2026-02-28'', ''e0000001-0000-0000-0000-000000000000'', N''RCC'', 3, ''d0000001-0000-0000-0000-000000000000'', N''Commercial'', 2017, ''f0000002-0000-0000-0000-000000000000'', N''Medium''),
    (''90000010-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''POL-2026-MOR-10'', NULL, NULL, 28000.0, N''NPR'', 14000000.0, N''NPR'', ''b0000002-0000-0000-0000-000000000000'', N''Morang'', ''c0000004-0000-0000-0000-000000000000'', N''Biratnagar Metropolitan'', ''a0000001-0000-0000-0000-000000000000'', N''Koshi'', 26.452999999999999E0, 87.272000000000006E0, N''34-07-86-000'', N''9804040404'', N''gita@test.com'', N''Gita Thapa'', ''2027-05-15'', ''2026-05-15'', ''e0000003-0000-0000-0000-000000000000'', N''Steel Frame'', 3, ''d0000003-0000-0000-0000-000000000000'', N''Industrial'', 2016, ''f0000003-0000-0000-0000-000000000000'', N''High'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'PolicyNumber', N'UpdatedAt', N'UpdatedBy', N'PremiumAmount', N'PremiumCurrency', N'SumInsuredAmount', N'SumInsuredCurrency', N'DistrictId', N'DistrictName', N'MunicipalityId', N'MunicipalityName', N'ProvinceId', N'ProvinceName', N'Latitude', N'Longitude', N'CitizenshipNumber', N'ContactNumber', N'EmailAddress', N'InsuredName', N'EndDate', N'StartDate', N'ConstructionTypeId', N'ConstructionTypeName', N'NumberOfFloors', N'PropertyTypeId', N'PropertyTypeName', N'YearBuilt', N'RiskTypeId', N'RiskTypeName') AND [object_id] = OBJECT_ID(N'[Policies]'))
        SET IDENTITY_INSERT [Policies] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'Name', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[PropertyTypes]'))
        SET IDENTITY_INSERT [PropertyTypes] ON;
    EXEC(N'INSERT INTO [PropertyTypes] ([Id], [CreatedAt], [CreatedBy], [Name], [UpdatedAt], [UpdatedBy])
    VALUES (''d0000001-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Commercial'', NULL, NULL),
    (''d0000002-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Residential'', NULL, NULL),
    (''d0000003-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Industrial'', NULL, NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'Name', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[PropertyTypes]'))
        SET IDENTITY_INSERT [PropertyTypes] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'Name', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[Provinces]'))
        SET IDENTITY_INSERT [Provinces] ON;
    EXEC(N'INSERT INTO [Provinces] ([Id], [CreatedAt], [CreatedBy], [Name], [UpdatedAt], [UpdatedBy])
    VALUES (''a0000001-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Koshi'', NULL, NULL),
    (''a0000002-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Madhesh'', NULL, NULL),
    (''a0000003-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Bagmati'', NULL, NULL),
    (''a0000004-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Gandaki'', NULL, NULL),
    (''a0000005-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Lumbini'', NULL, NULL),
    (''a0000006-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Karnali'', NULL, NULL),
    (''a0000007-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Sudurpashchim'', NULL, NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'Name', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[Provinces]'))
        SET IDENTITY_INSERT [Provinces] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'Name', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[RiskTypes]'))
        SET IDENTITY_INSERT [RiskTypes] ON;
    EXEC(N'INSERT INTO [RiskTypes] ([Id], [CreatedAt], [CreatedBy], [Name], [UpdatedAt], [UpdatedBy])
    VALUES (''f0000001-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Low'', NULL, NULL),
    (''f0000002-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Medium'', NULL, NULL),
    (''f0000003-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''High'', NULL, NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'Name', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[RiskTypes]'))
        SET IDENTITY_INSERT [RiskTypes] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ConcurrencyStamp', N'Name', N'NormalizedName') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] ON;
    EXEC(N'INSERT INTO [Roles] ([Id], [ConcurrencyStamp], [Name], [NormalizedName])
    VALUES (''11111111-1111-1111-1111-111111111111'', N''11111111-1111-1111-1111-111111111111'', N''Admin'', N''ADMIN'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ConcurrencyStamp', N'Name', N'NormalizedName') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AccessFailedCount', N'ConcurrencyStamp', N'Email', N'EmailConfirmed', N'FullName', N'LockoutEnabled', N'LockoutEnd', N'NormalizedEmail', N'NormalizedUserName', N'PasswordHash', N'PhoneNumber', N'PhoneNumberConfirmed', N'SecurityStamp', N'TwoFactorEnabled', N'UserName') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] ON;
    EXEC(N'INSERT INTO [Users] ([Id], [AccessFailedCount], [ConcurrencyStamp], [Email], [EmailConfirmed], [FullName], [LockoutEnabled], [LockoutEnd], [NormalizedEmail], [NormalizedUserName], [PasswordHash], [PhoneNumber], [PhoneNumberConfirmed], [SecurityStamp], [TwoFactorEnabled], [UserName])
    VALUES (''22222222-2222-2222-2222-222222222222'', 0, N''66666666-6666-6666-6666-666666666666'', N''admin@pipms.com'', CAST(1 AS bit), N''System Administrator'', CAST(0 AS bit), NULL, N''ADMIN@PIPMS.COM'', N''ADMIN@PIPMS.COM'', N''AQAAAAIAAYagAAAAEODdXfoJg9QaIh0KZuwdn5m+jzFPc7tq7ok2hEqqTSkV1L7p1DuI3ppSLI4uG/md0g=='', NULL, CAST(0 AS bit), N''55555555-5555-5555-5555-555555555555'', CAST(0 AS bit), N''admin@pipms.com'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AccessFailedCount', N'ConcurrencyStamp', N'Email', N'EmailConfirmed', N'FullName', N'LockoutEnabled', N'LockoutEnd', N'NormalizedEmail', N'NormalizedUserName', N'PasswordHash', N'PhoneNumber', N'PhoneNumberConfirmed', N'SecurityStamp', N'TwoFactorEnabled', N'UserName') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'Name', N'ProvinceId', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[Districts]'))
        SET IDENTITY_INSERT [Districts] ON;
    EXEC(N'INSERT INTO [Districts] ([Id], [CreatedAt], [CreatedBy], [Name], [ProvinceId], [UpdatedAt], [UpdatedBy])
    VALUES (''b0000001-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Jhapa'', ''a0000001-0000-0000-0000-000000000000'', NULL, NULL),
    (''b0000002-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Morang'', ''a0000001-0000-0000-0000-000000000000'', NULL, NULL),
    (''b0000003-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Dhanusha'', ''a0000002-0000-0000-0000-000000000000'', NULL, NULL),
    (''b0000004-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Kathmandu'', ''a0000003-0000-0000-0000-000000000000'', NULL, NULL),
    (''b0000005-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Lalitpur'', ''a0000003-0000-0000-0000-000000000000'', NULL, NULL),
    (''b0000006-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Kaski'', ''a0000004-0000-0000-0000-000000000000'', NULL, NULL),
    (''b0000007-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Rupandehi'', ''a0000005-0000-0000-0000-000000000000'', NULL, NULL),
    (''b0000008-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Surkhet'', ''a0000006-0000-0000-0000-000000000000'', NULL, NULL),
    (''b0000009-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', N''Kailali'', ''a0000007-0000-0000-0000-000000000000'', NULL, NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'Name', N'ProvinceId', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[Districts]'))
        SET IDENTITY_INSERT [Districts] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleId', N'UserId') AND [object_id] = OBJECT_ID(N'[UserRoles]'))
        SET IDENTITY_INSERT [UserRoles] ON;
    EXEC(N'INSERT INTO [UserRoles] ([RoleId], [UserId])
    VALUES (''11111111-1111-1111-1111-111111111111'', ''22222222-2222-2222-2222-222222222222'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleId', N'UserId') AND [object_id] = OBJECT_ID(N'[UserRoles]'))
        SET IDENTITY_INSERT [UserRoles] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'DistrictId', N'Name', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[Municipalities]'))
        SET IDENTITY_INSERT [Municipalities] ON;
    EXEC(N'INSERT INTO [Municipalities] ([Id], [CreatedAt], [CreatedBy], [DistrictId], [Name], [UpdatedAt], [UpdatedBy])
    VALUES (''c0000001-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', ''b0000001-0000-0000-0000-000000000000'', N''Birtamod Municipality'', NULL, NULL),
    (''c0000002-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', ''b0000001-0000-0000-0000-000000000000'', N''Damak Municipality'', NULL, NULL),
    (''c0000003-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', ''b0000001-0000-0000-0000-000000000000'', N''Bhadrapur Municipality'', NULL, NULL),
    (''c0000004-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', ''b0000002-0000-0000-0000-000000000000'', N''Biratnagar Metropolitan'', NULL, NULL),
    (''c0000005-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', ''b0000003-0000-0000-0000-000000000000'', N''Janakpur Sub-Metropolitan'', NULL, NULL),
    (''c0000006-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', ''b0000004-0000-0000-0000-000000000000'', N''Kathmandu Metropolitan'', NULL, NULL),
    (''c0000007-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', ''b0000005-0000-0000-0000-000000000000'', N''Lalitpur Metropolitan'', NULL, NULL),
    (''c0000008-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', ''b0000006-0000-0000-0000-000000000000'', N''Pokhara Metropolitan'', NULL, NULL),
    (''c0000009-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', ''b0000007-0000-0000-0000-000000000000'', N''Butwal Sub-Metropolitan'', NULL, NULL),
    (''c0000010-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', ''b0000008-0000-0000-0000-000000000000'', N''Birendranagar Municipality'', NULL, NULL),
    (''c0000011-0000-0000-0000-000000000000'', ''2026-01-01T00:00:00.0000000Z'', ''22222222-2222-2222-2222-222222222222'', ''b0000009-0000-0000-0000-000000000000'', N''Dhangadhi Sub-Metropolitan'', NULL, NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'DistrictId', N'Name', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[Municipalities]'))
        SET IDENTITY_INSERT [Municipalities] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE INDEX [IX_Districts_ProvinceId] ON [Districts] ([ProvinceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE INDEX [IX_Municipalities_DistrictId] ON [Municipalities] ([DistrictId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE INDEX [IX_OutboxMessages_ProcessedOn_LockedOn_OccurredOn] ON [OutboxMessages] ([ProcessedOn], [LockedOn], [OccurredOn]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE INDEX [IX_Policies_InsuredName] ON [Policies] ([InsuredName]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Policies_PolicyNumber] ON [Policies] ([PolicyNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE INDEX [IX_Policies_ProvinceId_DistrictId] ON [Policies] ([ProvinceId], [DistrictId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE INDEX [IX_Policies_RiskTypeId] ON [Policies] ([RiskTypeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE INDEX [IX_Policies_StartDate] ON [Policies] ([StartDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE INDEX [IX_RoleClaims_RoleId] ON [RoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [Roles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE INDEX [IX_UserClaims_UserId] ON [UserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE INDEX [IX_UserLogins_UserId] ON [UserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE INDEX [IX_UserRoles_RoleId] ON [UserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [Users] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [Users] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260528092220_IntialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260528092220_IntialCreate', N'10.0.0');
END;

COMMIT;
GO

