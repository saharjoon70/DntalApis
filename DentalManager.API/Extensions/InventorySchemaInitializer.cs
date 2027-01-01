using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.API.Extensions;

public static class InventorySchemaInitializer
{
    /// <summary>
    /// ایجاد ایمن و idempotent جداول ماژول انبار و تأمین‌کنندگان در SQL Server در صورت نبودن.
    /// </summary>
    public static async Task EnsureInventoryTablesAsync(DentalContext ctx)
    {
        const string sql = @"
IF OBJECT_ID(N'dbo.InventoryCategories', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[InventoryCategories] (
        [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Key] nvarchar(50) NOT NULL,
        [Label] nvarchar(100) NOT NULL,
        [Icon] nvarchar(80) NOT NULL,
        [SortOrder] int NOT NULL CONSTRAINT [DF_InvCat_Sort] DEFAULT (0),
        [IsActive] bit NOT NULL CONSTRAINT [DF_InvCat_Active] DEFAULT (1)
    );
    CREATE UNIQUE INDEX [IX_InventoryCategories_Key] ON [dbo].[InventoryCategories]([Key]);
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[InventoryCategories])
BEGIN
    INSERT INTO [dbo].[InventoryCategories] ([Key], [Label], [Icon], [SortOrder], [IsActive]) VALUES
    (N'restoration', N'مواد ترمیمی', N'fa-solid fa-tooth', 1, 1),
    (N'anesthesia', N'مواد بیحسی', N'fa-solid fa-syringe', 2, 1),
    (N'disposable', N'لوازم یکبار مصرف', N'fa-solid fa-hand-sparkles', 3, 1),
    (N'sterilization', N'لوازم استریلیزاسیون', N'fa-solid fa-soap', 4, 1),
    (N'radiology', N'مواد رادیوگرافی', N'fa-solid fa-x-ray', 5, 1),
    (N'impression', N'مواد قالب‌گیری', N'fa-solid fa-cube', 6, 1),
    (N'tools', N'ابزار و لوازم', N'fa-solid fa-screwdriver-wrench', 7, 1),
    (N'hygiene', N'محصولات بهداشتی', N'fa-solid fa-pump-soap', 8, 1),
    (N'equipment', N'تجهیزات', N'fa-solid fa-chair', 9, 1),
    (N'cleaning', N'مواد شوینده', N'fa-solid fa-broom', 10, 1),
    (N'office', N'اداری', N'fa-solid fa-paperclip', 11, 1),
    (N'other', N'سایر', N'fa-solid fa-box', 12, 1);
END

IF OBJECT_ID(N'dbo.InventorySuppliers', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[InventorySuppliers] (
        [Id] bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] nvarchar(160) NOT NULL,
        [Phone] nvarchar(40) NULL,
        [Email] nvarchar(150) NULL,
        [Address] nvarchar(400) NULL,
        [Notes] nvarchar(600) NULL,
        [Debt] decimal(18,2) NOT NULL CONSTRAINT [DF_InvSup_Debt] DEFAULT (0),
        [IsActive] bit NOT NULL CONSTRAINT [DF_InvSup_Active] DEFAULT (1),
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL
    );
    CREATE INDEX [IX_InventorySuppliers_Name] ON [dbo].[InventorySuppliers]([Name]);
END

IF OBJECT_ID(N'dbo.InventoryItems', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[InventoryItems] (
        [Id] bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Code] nvarchar(40) NOT NULL,
        [Name] nvarchar(160) NOT NULL,
        [CategoryKey] nvarchar(50) NOT NULL,
        [Unit] nvarchar(30) NOT NULL,
        [Stock] decimal(18,2) NOT NULL CONSTRAINT [DF_InvItem_Stock] DEFAULT (0),
        [MinStock] decimal(18,2) NOT NULL CONSTRAINT [DF_InvItem_MinStock] DEFAULT (0),
        [UnitPrice] decimal(18,2) NOT NULL CONSTRAINT [DF_InvItem_Price] DEFAULT (0),
        [ExpiryDate] nvarchar(20) NULL,
        [IsActive] bit NOT NULL CONSTRAINT [DF_InvItem_Active] DEFAULT (1),
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL
    );
    CREATE UNIQUE INDEX [IX_InventoryItems_Code] ON [dbo].[InventoryItems]([Code]);
    CREATE INDEX [IX_InventoryItems_CategoryKey] ON [dbo].[InventoryItems]([CategoryKey]);
    CREATE INDEX [IX_InventoryItems_IsActive] ON [dbo].[InventoryItems]([IsActive]);
END

IF OBJECT_ID(N'dbo.InventoryEntries', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[InventoryEntries] (
        [Id] bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [InvoiceNumber] nvarchar(60) NOT NULL,
        [SupplierId] bigint NULL,
        [SupplierName] nvarchar(160) NOT NULL,
        [Date] nvarchar(20) NOT NULL,
        [ItemCount] int NOT NULL CONSTRAINT [DF_InvEntry_Count] DEFAULT (0),
        [TotalAmount] decimal(18,2) NOT NULL CONSTRAINT [DF_InvEntry_Total] DEFAULT (0),
        [PaidAmount] decimal(18,2) NOT NULL CONSTRAINT [DF_InvEntry_Paid] DEFAULT (0),
        [CreditAmount] decimal(18,2) NOT NULL CONSTRAINT [DF_InvEntry_Credit] DEFAULT (0),
        [PaymentSummary] nvarchar(500) NULL,
        [Description] nvarchar(600) NULL,
        [RecordedBy] nvarchar(120) NULL,
        [RecordedByUserId] nvarchar(450) NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [FK_InventoryEntries_Suppliers] FOREIGN KEY ([SupplierId]) REFERENCES [dbo].[InventorySuppliers]([Id]) ON DELETE SET NULL
    );
    CREATE INDEX [IX_InventoryEntries_Date] ON [dbo].[InventoryEntries]([Date]);
    CREATE INDEX [IX_InventoryEntries_SupplierId] ON [dbo].[InventoryEntries]([SupplierId]);
END

IF OBJECT_ID(N'dbo.InventoryEntryItems', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[InventoryEntryItems] (
        [Id] bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [EntryId] bigint NOT NULL,
        [InventoryItemId] bigint NOT NULL,
        [ItemName] nvarchar(160) NOT NULL,
        [Quantity] decimal(18,2) NOT NULL,
        [UnitPrice] decimal(18,2) NOT NULL,
        [TotalPrice] decimal(18,2) NOT NULL,
        [ExpiryDate] nvarchar(20) NULL,
        CONSTRAINT [FK_InventoryEntryItems_Entries] FOREIGN KEY ([EntryId]) REFERENCES [dbo].[InventoryEntries]([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_InventoryEntryItems_Items] FOREIGN KEY ([InventoryItemId]) REFERENCES [dbo].[InventoryItems]([Id])
    );
    CREATE INDEX [IX_InventoryEntryItems_EntryId] ON [dbo].[InventoryEntryItems]([EntryId]);
    CREATE INDEX [IX_InventoryEntryItems_ItemId] ON [dbo].[InventoryEntryItems]([InventoryItemId]);
END

IF OBJECT_ID(N'dbo.InventoryEntryPayments', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[InventoryEntryPayments] (
        [Id] bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [EntryId] bigint NOT NULL,
        [Method] nvarchar(30) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        CONSTRAINT [FK_InventoryEntryPayments_Entries] FOREIGN KEY ([EntryId]) REFERENCES [dbo].[InventoryEntries]([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_InventoryEntryPayments_EntryId] ON [dbo].[InventoryEntryPayments]([EntryId]);
END

IF OBJECT_ID(N'dbo.InventoryExits', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[InventoryExits] (
        [Id] bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [InventoryItemId] bigint NOT NULL,
        [ItemName] nvarchar(160) NOT NULL,
        [Date] nvarchar(20) NOT NULL,
        [Quantity] decimal(18,2) NOT NULL,
        [Type] nvarchar(30) NOT NULL,
        [PatientFolderId] bigint NULL,
        [PatientName] nvarchar(160) NULL,
        [Description] nvarchar(600) NULL,
        [RecordedBy] nvarchar(120) NULL,
        [RecordedByUserId] nvarchar(450) NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [FK_InventoryExits_Items] FOREIGN KEY ([InventoryItemId]) REFERENCES [dbo].[InventoryItems]([Id]),
        CONSTRAINT [FK_InventoryExits_Patients] FOREIGN KEY ([PatientFolderId]) REFERENCES [dbo].[PatientFolders]([Id]) ON DELETE SET NULL
    );
    CREATE INDEX [IX_InventoryExits_Date] ON [dbo].[InventoryExits]([Date]);
    CREATE INDEX [IX_InventoryExits_ItemId] ON [dbo].[InventoryExits]([InventoryItemId]);
    CREATE INDEX [IX_InventoryExits_Type] ON [dbo].[InventoryExits]([Type]);
END

IF OBJECT_ID(N'dbo.InventoryStocktakings', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[InventoryStocktakings] (
        [Id] bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Date] nvarchar(20) NOT NULL,
        [Responsible] nvarchar(120) NOT NULL,
        [ItemCount] int NOT NULL CONSTRAINT [DF_InvSt_Count] DEFAULT (0),
        [Discrepancies] int NOT NULL CONSTRAINT [DF_InvSt_Disc] DEFAULT (0),
        [Status] nvarchar(20) NOT NULL CONSTRAINT [DF_InvSt_Status] DEFAULT (N'done'),
        [Notes] nvarchar(600) NULL,
        [RecordedByUserId] nvarchar(450) NULL,
        [CreatedAt] datetime2 NOT NULL
    );
    CREATE INDEX [IX_InventoryStocktakings_Date] ON [dbo].[InventoryStocktakings]([Date]);
END

IF OBJECT_ID(N'dbo.InventoryStocktakingLines', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[InventoryStocktakingLines] (
        [Id] bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [StocktakingId] bigint NOT NULL,
        [InventoryItemId] bigint NOT NULL,
        [ItemName] nvarchar(160) NOT NULL,
        [SystemStock] decimal(18,2) NOT NULL,
        [ActualStock] decimal(18,2) NOT NULL,
        [Difference] decimal(18,2) NOT NULL,
        CONSTRAINT [FK_InventoryStocktakingLines_Header] FOREIGN KEY ([StocktakingId]) REFERENCES [dbo].[InventoryStocktakings]([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_InventoryStocktakingLines_Items] FOREIGN KEY ([InventoryItemId]) REFERENCES [dbo].[InventoryItems]([Id])
    );
    CREATE INDEX [IX_InventoryStocktakingLines_HeaderId] ON [dbo].[InventoryStocktakingLines]([StocktakingId]);
END";
        await ctx.Database.ExecuteSqlRawAsync(sql);
    }
}
