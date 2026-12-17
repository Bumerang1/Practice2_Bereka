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
CREATE TABLE [Genres] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [Description] nvarchar(500) NOT NULL,
    CONSTRAINT [PK_Genres] PRIMARY KEY ([Id])
);

CREATE TABLE [Movies] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(200) NOT NULL,
    [GenreId] int NOT NULL,
    [Year] int NOT NULL,
    [Duration] int NOT NULL,
    [Director] nvarchar(150) NOT NULL,
    [Rating] decimal(4,2) NOT NULL,
    [PremiereDate] datetime2 NULL,
    CONSTRAINT [PK_Movies] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Movies_Genres_GenreId] FOREIGN KEY ([GenreId]) REFERENCES [Genres] ([Id]) ON DELETE NO ACTION
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[Genres]'))
    SET IDENTITY_INSERT [Genres] ON;
INSERT INTO [Genres] ([Id], [Description], [Name])
VALUES (1, N'Історії про людські долі та переживання.', N'Драма'),
(2, N'Вигадані світи, технології та незвичайні події.', N'Фантастика'),
(3, N'Мандрівки, пошуки та випробування.', N'Пригоди'),
(4, N'Гумористичні історії.', N'Комедія'),
(5, N'Розслідування та загадки.', N'Детектив');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[Genres]'))
    SET IDENTITY_INSERT [Genres] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Director', N'Duration', N'GenreId', N'PremiereDate', N'Rating', N'Title', N'Year') AND [object_id] = OBJECT_ID(N'[Movies]'))
    SET IDENTITY_INSERT [Movies] ON;
INSERT INTO [Movies] ([Id], [Director], [Duration], [GenreId], [PremiereDate], [Rating], [Title], [Year])
VALUES (1, N'Олена Коваль', 108, 1, NULL, 8.2, N'Останній сеанс', 2021),
(2, N'Максим Левченко', 126, 2, NULL, 8.8, N'Орбіта тиші', 2024),
(3, N'Ірина Савчук', 96, 3, NULL, 7.4, N'Дорога до моря', 2019),
(4, N'Андрій Бондар', 89, 4, NULL, 7.6, N'Кава о сьомій', 2023),
(5, N'Марія Гнатюк', 114, 5, NULL, 8.1, N'Сліди на склі', 2022),
(6, N'Олена Коваль', 102, 1, NULL, 7.9, N'Після дощу', 2020),
(7, N'Максим Левченко', 135, 2, NULL, 8.5, N'Місто без меж', 2025),
(8, N'Ірина Савчук', 101, 1, NULL, 7.8, N'Теплий вітер', 2022),
(9, N'Андрій Бондар', 110, 3, NULL, 8.0, N'Загублена карта', 2023),
(10, N'Марія Гнатюк', 117, 5, NULL, 8.4, N'Код опівночі', 2024);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Director', N'Duration', N'GenreId', N'PremiereDate', N'Rating', N'Title', N'Year') AND [object_id] = OBJECT_ID(N'[Movies]'))
    SET IDENTITY_INSERT [Movies] OFF;

CREATE UNIQUE INDEX [IX_Genres_Name] ON [Genres] ([Name]);

CREATE INDEX [IX_Movies_GenreId] ON [Movies] ([GenreId]);

CREATE UNIQUE INDEX [IX_Movies_Title_Year] ON [Movies] ([Title], [Year]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261217171330_InitialCreate', N'9.0.11');

ALTER TABLE [Movies] ADD [CreatedAt] datetime2 NULL DEFAULT (SYSUTCDATETIME());

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261217171342_AddCreatedAt', N'9.0.11');

ALTER TABLE [Movies] ADD [RowVersion] rowversion NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261217172737_AddRowVersion', N'9.0.11');

COMMIT;
GO

