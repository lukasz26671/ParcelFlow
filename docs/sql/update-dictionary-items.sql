BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211185119_RemoveDictionaryItemSortOrder'
)
BEGIN
    DROP INDEX [IX_DictionaryItems_DictionaryType_SortOrder] ON [DictionaryItems];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211185119_RemoveDictionaryItemSortOrder'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME(OBJECT_NAME([c].[default_object_id]))
    FROM [sys].[columns] [c]
    WHERE [c].[object_id] = OBJECT_ID(N'[DictionaryItems]') AND [c].[name] = N'SortOrder';
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [DictionaryItems] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [DictionaryItems] DROP COLUMN [SortOrder];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211185119_RemoveDictionaryItemSortOrder'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261211185119_RemoveDictionaryItemSortOrder', N'11.0.0');
END;

COMMIT;
GO

