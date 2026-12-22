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

CREATE SEQUENCE [OrderNumberSequence] AS int START WITH 1 INCREMENT BY 1 NO MINVALUE NO MAXVALUE NO CYCLE;
GO

CREATE TABLE [Categories] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [SortOrder] int NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [CustomerSessions] (
    [Id] int NOT NULL IDENTITY,
    [Token] uniqueidentifier NOT NULL,
    [CreatedAtUtc] datetime2 NOT NULL,
    [LastActivityAtUtc] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_CustomerSessions] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Products] (
    [Id] int NOT NULL IDENTITY,
    [CategoryId] int NOT NULL,
    [Name] nvarchar(150) NOT NULL,
    [Description] nvarchar(max) NULL,
    [ImageUrl] nvarchar(max) NULL,
    [Price] decimal(12,2) NOT NULL,
    [IsAvailable] bit NOT NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Orders] (
    [Id] int NOT NULL IDENTITY,
    [OrderNumber] int NOT NULL DEFAULT (NEXT VALUE FOR [OrderNumberSequence]),
    [CustomerSessionId] int NOT NULL,
    [CreatedAtUtc] datetime2 NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [Total] decimal(12,2) NOT NULL,
    [IsPrinted] bit NOT NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Orders_CustomerSessions_CustomerSessionId] FOREIGN KEY ([CustomerSessionId]) REFERENCES [CustomerSessions] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [ProductOptionGroups] (
    [Id] int NOT NULL IDENTITY,
    [ProductId] int NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [IsRequired] bit NOT NULL,
    [MinSelections] int NOT NULL,
    [MaxSelections] int NOT NULL,
    CONSTRAINT [PK_ProductOptionGroups] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProductOptionGroups_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [OrderDetails] (
    [Id] int NOT NULL IDENTITY,
    [OrderId] int NOT NULL,
    [ProductId] int NOT NULL,
    [ProductName] nvarchar(max) NOT NULL,
    [UnitPrice] decimal(12,2) NOT NULL,
    [Quantity] int NOT NULL,
    [LineTotal] decimal(12,2) NOT NULL,
    CONSTRAINT [PK_OrderDetails] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OrderDetails_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [ProductOptions] (
    [Id] int NOT NULL IDENTITY,
    [ProductOptionGroupId] int NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [ExtraPrice] decimal(12,2) NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_ProductOptions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProductOptions_ProductOptionGroups_ProductOptionGroupId] FOREIGN KEY ([ProductOptionGroupId]) REFERENCES [ProductOptionGroups] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [OrderDetailOptions] (
    [Id] int NOT NULL IDENTITY,
    [OrderDetailId] int NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [ExtraPrice] decimal(12,2) NOT NULL,
    CONSTRAINT [PK_OrderDetailOptions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OrderDetailOptions_OrderDetails_OrderDetailId] FOREIGN KEY ([OrderDetailId]) REFERENCES [OrderDetails] ([Id]) ON DELETE CASCADE
);
GO

CREATE UNIQUE INDEX [IX_CustomerSessions_Token] ON [CustomerSessions] ([Token]);
GO

CREATE INDEX [IX_OrderDetailOptions_OrderDetailId] ON [OrderDetailOptions] ([OrderDetailId]);
GO

CREATE INDEX [IX_OrderDetails_OrderId] ON [OrderDetails] ([OrderId]);
GO

CREATE INDEX [IX_Orders_CustomerSessionId] ON [Orders] ([CustomerSessionId]);
GO

CREATE UNIQUE INDEX [IX_Orders_OrderNumber] ON [Orders] ([OrderNumber]);
GO

CREATE INDEX [IX_ProductOptionGroups_ProductId] ON [ProductOptionGroups] ([ProductId]);
GO

CREATE INDEX [IX_ProductOptions_ProductOptionGroupId] ON [ProductOptions] ([ProductOptionGroupId]);
GO

CREATE INDEX [IX_Products_CategoryId] ON [Products] ([CategoryId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261220203044_InitialCreate', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'Total');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [Orders] ALTER COLUMN [Total] decimal(18,2) NOT NULL;
GO

ALTER TABLE [Orders] ADD [OrderStatus] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [Orders] ADD [PaymentStatus] int NOT NULL DEFAULT 0;
GO

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[OrderDetails]') AND [c].[name] = N'UnitPrice');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [OrderDetails] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [OrderDetails] ALTER COLUMN [UnitPrice] decimal(18,2) NOT NULL;
GO

ALTER TABLE [OrderDetails] ADD [Subtotal] decimal(18,2) NOT NULL DEFAULT 0.0;
GO

CREATE INDEX [IX_OrderDetails_ProductId] ON [OrderDetails] ([ProductId]);
GO

ALTER TABLE [OrderDetails] ADD CONSTRAINT [FK_OrderDetails_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221160213_AddOrderAndPaymentStatus', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DROP INDEX [IX_Orders_CustomerSessionId] ON [Orders];
GO

ALTER TABLE [Orders] ADD [ClientRequestId] uniqueidentifier NULL;
GO

CREATE UNIQUE INDEX [IX_Orders_CustomerSessionId_ClientRequestId] ON [Orders] ([CustomerSessionId], [ClientRequestId]) WHERE [ClientRequestId] IS NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221210401_AddOrderClientRequestId', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Orders] ADD [PublicId] uniqueidentifier NOT NULL DEFAULT (NEWID());
GO

CREATE UNIQUE INDEX [IX_Orders_PublicId] ON [Orders] ([PublicId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221214805_AddOrderPublicId', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Orders] DROP CONSTRAINT [FK_Orders_CustomerSessions_CustomerSessionId];
GO

ALTER TABLE [Orders] ADD CONSTRAINT [FK_Orders_CustomerSessions_CustomerSessionId] FOREIGN KEY ([CustomerSessionId]) REFERENCES [CustomerSessions] ([Id]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221222218_ConfigureCascadeDeleteRules', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'Status');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [Orders] DROP COLUMN [Status];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221222720_RemoveDuplicateOrderStatus', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var3 sysname;
SELECT @var3 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Products]') AND [c].[name] = N'Price');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [Products] DROP CONSTRAINT [' + @var3 + '];');
ALTER TABLE [Products] ALTER COLUMN [Price] decimal(18,2) NOT NULL;
GO

DECLARE @var4 sysname;
SELECT @var4 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Products]') AND [c].[name] = N'ImageUrl');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [Products] DROP CONSTRAINT [' + @var4 + '];');
ALTER TABLE [Products] ALTER COLUMN [ImageUrl] nvarchar(2048) NULL;
GO

DECLARE @var5 sysname;
SELECT @var5 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Products]') AND [c].[name] = N'Description');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [Products] DROP CONSTRAINT [' + @var5 + '];');
ALTER TABLE [Products] ALTER COLUMN [Description] nvarchar(500) NULL;
GO

DECLARE @var6 sysname;
SELECT @var6 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ProductOptions]') AND [c].[name] = N'Name');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [ProductOptions] DROP CONSTRAINT [' + @var6 + '];');
ALTER TABLE [ProductOptions] ALTER COLUMN [Name] nvarchar(100) NOT NULL;
GO

DECLARE @var7 sysname;
SELECT @var7 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ProductOptions]') AND [c].[name] = N'ExtraPrice');
IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [ProductOptions] DROP CONSTRAINT [' + @var7 + '];');
ALTER TABLE [ProductOptions] ALTER COLUMN [ExtraPrice] decimal(18,2) NOT NULL;
GO

DECLARE @var8 sysname;
SELECT @var8 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ProductOptionGroups]') AND [c].[name] = N'Name');
IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [ProductOptionGroups] DROP CONSTRAINT [' + @var8 + '];');
ALTER TABLE [ProductOptionGroups] ALTER COLUMN [Name] nvarchar(100) NOT NULL;
GO

DECLARE @var9 sysname;
SELECT @var9 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[OrderDetails]') AND [c].[name] = N'ProductName');
IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [OrderDetails] DROP CONSTRAINT [' + @var9 + '];');
ALTER TABLE [OrderDetails] ALTER COLUMN [ProductName] nvarchar(150) NOT NULL;
GO

DECLARE @var10 sysname;
SELECT @var10 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[OrderDetails]') AND [c].[name] = N'LineTotal');
IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [OrderDetails] DROP CONSTRAINT [' + @var10 + '];');
ALTER TABLE [OrderDetails] ALTER COLUMN [LineTotal] decimal(18,2) NOT NULL;
GO

DECLARE @var11 sysname;
SELECT @var11 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[OrderDetailOptions]') AND [c].[name] = N'Name');
IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [OrderDetailOptions] DROP CONSTRAINT [' + @var11 + '];');
ALTER TABLE [OrderDetailOptions] ALTER COLUMN [Name] nvarchar(100) NOT NULL;
GO

DECLARE @var12 sysname;
SELECT @var12 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[OrderDetailOptions]') AND [c].[name] = N'ExtraPrice');
IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [OrderDetailOptions] DROP CONSTRAINT [' + @var12 + '];');
ALTER TABLE [OrderDetailOptions] ALTER COLUMN [ExtraPrice] decimal(18,2) NOT NULL;
GO

ALTER TABLE [Products] ADD CONSTRAINT [CK_Products_Price] CHECK ([Price] >= 0);
GO

ALTER TABLE [ProductOptions] ADD CONSTRAINT [CK_ProductOptions_ExtraPrice] CHECK ([ExtraPrice] >= 0);
GO

ALTER TABLE [ProductOptionGroups] ADD CONSTRAINT [CK_ProductOptionGroups_MaxSelections] CHECK ([MaxSelections] >= [MinSelections]);
GO

ALTER TABLE [ProductOptionGroups] ADD CONSTRAINT [CK_ProductOptionGroups_MinSelections] CHECK ([MinSelections] >= 0);
GO

CREATE INDEX [IX_Orders_CreatedAtUtc] ON [Orders] ([CreatedAtUtc]);
GO

CREATE INDEX [IX_Orders_CustomerSessionId] ON [Orders] ([CustomerSessionId]);
GO

CREATE INDEX [IX_Orders_OrderStatus_CreatedAtUtc] ON [Orders] ([OrderStatus], [CreatedAtUtc]);
GO

CREATE INDEX [IX_Orders_PaymentStatus_CreatedAtUtc] ON [Orders] ([PaymentStatus], [CreatedAtUtc]);
GO

ALTER TABLE [Orders] ADD CONSTRAINT [CK_Orders_Total] CHECK ([Total] >= 0);
GO

ALTER TABLE [OrderDetails] ADD CONSTRAINT [CK_OrderDetails_LineTotal] CHECK ([LineTotal] >= 0);
GO

ALTER TABLE [OrderDetails] ADD CONSTRAINT [CK_OrderDetails_Quantity] CHECK ([Quantity] > 0);
GO

ALTER TABLE [OrderDetails] ADD CONSTRAINT [CK_OrderDetails_Subtotal] CHECK ([Subtotal] >= 0);
GO

ALTER TABLE [OrderDetails] ADD CONSTRAINT [CK_OrderDetails_UnitPrice] CHECK ([UnitPrice] >= 0);
GO

ALTER TABLE [OrderDetailOptions] ADD CONSTRAINT [CK_OrderDetailOptions_ExtraPrice] CHECK ([ExtraPrice] >= 0);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221222938_AddDatabaseConstraintsAndIndexes', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DROP INDEX [IX_Orders_CustomerSessionId] ON [Orders];
GO

DECLARE @var13 sysname;
SELECT @var13 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'PublicId');
IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var13 + '];');
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221223322_AddDatabaseConstraintsAndIndexes1', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Products] ADD [EstablishmentId] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [Orders] ADD [EstablishmentId] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [CustomerSessions] ADD [EstablishmentId] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [Categories] ADD [EstablishmentId] int NOT NULL DEFAULT 0;
GO

CREATE TABLE [Establishments] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedAtUtc] datetime2 NOT NULL,
    CONSTRAINT [PK_Establishments] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Users] (
    [Id] int NOT NULL IDENTITY,
    [EstablishmentId] int NOT NULL,
    [Username] nvarchar(50) NOT NULL,
    [NormalizedUsername] nvarchar(50) NOT NULL,
    [PasswordHash] nvarchar(500) NOT NULL,
    [FullName] nvarchar(150) NOT NULL,
    [Role] int NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedAtUtc] datetime2 NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Users_Establishments_EstablishmentId] FOREIGN KEY ([EstablishmentId]) REFERENCES [Establishments] ([Id]) ON DELETE NO ACTION
);
GO

CREATE INDEX [IX_Products_EstablishmentId] ON [Products] ([EstablishmentId]);
GO

CREATE INDEX [IX_Orders_EstablishmentId] ON [Orders] ([EstablishmentId]);
GO

CREATE INDEX [IX_CustomerSessions_EstablishmentId] ON [CustomerSessions] ([EstablishmentId]);
GO

CREATE INDEX [IX_Categories_EstablishmentId] ON [Categories] ([EstablishmentId]);
GO

CREATE UNIQUE INDEX [IX_Users_EstablishmentId_NormalizedUsername] ON [Users] ([EstablishmentId], [NormalizedUsername]);
GO

ALTER TABLE [Categories] ADD CONSTRAINT [FK_Categories_Establishments_EstablishmentId] FOREIGN KEY ([EstablishmentId]) REFERENCES [Establishments] ([Id]) ON DELETE NO ACTION;
GO

ALTER TABLE [CustomerSessions] ADD CONSTRAINT [FK_CustomerSessions_Establishments_EstablishmentId] FOREIGN KEY ([EstablishmentId]) REFERENCES [Establishments] ([Id]) ON DELETE NO ACTION;
GO

ALTER TABLE [Orders] ADD CONSTRAINT [FK_Orders_Establishments_EstablishmentId] FOREIGN KEY ([EstablishmentId]) REFERENCES [Establishments] ([Id]) ON DELETE NO ACTION;
GO

ALTER TABLE [Products] ADD CONSTRAINT [FK_Products_Establishments_EstablishmentId] FOREIGN KEY ([EstablishmentId]) REFERENCES [Establishments] ([Id]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261222150126_EstablishmentAuthenticationUserRole', N'8.0.0');
GO

COMMIT;
GO

