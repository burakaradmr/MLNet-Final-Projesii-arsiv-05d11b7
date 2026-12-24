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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261224130747_InitialCreate')
BEGIN
    CREATE TABLE [TahminKayitlari] (
        [Id] int NOT NULL IDENTITY,
        [Tur] nvarchar(40) NOT NULL,
        [Girdi] nvarchar(500) NOT NULL,
        [Sonuc] nvarchar(300) NOT NULL,
        [IsActive] bit NOT NULL,
        [Created] datetime2 NOT NULL,
        [Updated] datetime2 NOT NULL,
        CONSTRAINT [PK_TahminKayitlari] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261224130747_InitialCreate')
BEGIN
    CREATE INDEX [IX_TahminKayitlari_Created] ON [TahminKayitlari] ([Created]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261224130747_InitialCreate')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261224130747_InitialCreate', N'7.0.20');
END;
GO

COMMIT;
GO

