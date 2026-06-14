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
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614190356_InitialCreate'
)
BEGIN
    CREATE TABLE [PdfDocuments] (
        [Id] uniqueidentifier NOT NULL,
        [FileName] nvarchar(500) NOT NULL,
        [StoredFileName] nvarchar(500) NOT NULL,
        [FileSizeBytes] bigint NOT NULL,
        [ContentType] nvarchar(100) NOT NULL,
        [UploadedAt] datetime2 NOT NULL,
        [ProcessedAt] datetime2 NULL,
        [Status] int NOT NULL,
        [CreatedBy] nvarchar(200) NOT NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_PdfDocuments] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614190356_InitialCreate'
)
BEGIN
    CREATE TABLE [ExtractedRecords] (
        [Id] uniqueidentifier NOT NULL,
        [PdfDocumentId] uniqueidentifier NOT NULL,
        [Name] nvarchar(500) NOT NULL,
        [Email] nvarchar(500) NOT NULL,
        [Phone] nvarchar(100) NOT NULL,
        [Experience] nvarchar(500) NOT NULL,
        [RawAiResponse] nvarchar(max) NOT NULL,
        [IsEdited] bit NOT NULL,
        [SavedAt] datetime2 NOT NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_ExtractedRecords] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ExtractedRecords_PdfDocuments_PdfDocumentId] FOREIGN KEY ([PdfDocumentId]) REFERENCES [PdfDocuments] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614190356_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ExtractedRecords_PdfDocumentId] ON [ExtractedRecords] ([PdfDocumentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614190356_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260614190356_InitialCreate', N'8.0.11');
END;
GO

COMMIT;
GO

