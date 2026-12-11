BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [SortingZones] ADD [CreatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [SortingZones] ADD [CreatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [SortingZones] ADD [UpdatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [SortingZones] ADD [UpdatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Shipments] ADD [CreatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Shipments] ADD [CreatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Shipments] ADD [UpdatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Shipments] ADD [UpdatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Products] ADD [CreatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Products] ADD [CreatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Products] ADD [UpdatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Products] ADD [UpdatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [ProductCategories] ADD [CreatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [ProductCategories] ADD [CreatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [ProductCategories] ADD [UpdatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [ProductCategories] ADD [UpdatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [PackingStations] ADD [CreatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [PackingStations] ADD [CreatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [PackingStations] ADD [UpdatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [PackingStations] ADD [UpdatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [PackageTypes] ADD [CreatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [PackageTypes] ADD [CreatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [PackageTypes] ADD [UpdatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [PackageTypes] ADD [UpdatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Packages] ADD [CreatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Packages] ADD [CreatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Packages] ADD [UpdatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Packages] ADD [UpdatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Orders] ADD [CreatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Orders] ADD [CreatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Orders] ADD [UpdatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Orders] ADD [UpdatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [ExceptionReasonCodes] ADD [CreatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [ExceptionReasonCodes] ADD [CreatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [ExceptionReasonCodes] ADD [UpdatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [ExceptionReasonCodes] ADD [UpdatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [ExceptionCases] ADD [CreatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [ExceptionCases] ADD [CreatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [ExceptionCases] ADD [UpdatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [ExceptionCases] ADD [UpdatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Employees] ADD [CreatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Employees] ADD [CreatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Employees] ADD [UpdatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Employees] ADD [UpdatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Customers] ADD [CreatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Customers] ADD [UpdatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Customers] ADD [UpdatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [ConveyorLines] ADD [CreatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [ConveyorLines] ADD [CreatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [ConveyorLines] ADD [UpdatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [ConveyorLines] ADD [UpdatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Carriers] ADD [CreatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Carriers] ADD [CreatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Carriers] ADD [UpdatedAtUtc] datetimeoffset NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    ALTER TABLE [Carriers] ADD [UpdatedBy] nvarchar(128) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211183453_AddEntityAuditColumns'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261211183453_AddEntityAuditColumns', N'11.0.0');
END;

COMMIT;
GO

