using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.API.Extensions;

public static class LabSchemaInitializer
{
    /// <summary>
    /// ایجاد ایمن و idempotent جداول ماژول لابراتوار در SQL Server در صورت نبودن.
    /// اگر جداول قبلاً از طریق Migration یا اجرا ایجاد شده باشند هیچ تغییری نمی‌دهد.
    /// </summary>
    public static async Task EnsureLabTablesAsync(DentalContext ctx)
    {
        const string sql = @"
IF OBJECT_ID(N'dbo.Laboratories', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Laboratories] (
        [Id] bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] nvarchar(160) NOT NULL,
        [OwnerName] nvarchar(120) NULL,
        [Phone] nvarchar(30) NULL,
        [Mobile] nvarchar(30) NULL,
        [Address] nvarchar(400) NULL,
        [Email] nvarchar(150) NULL,
        [Specialty] nvarchar(200) NULL,
        [DefaultTurnaroundDays] int NOT NULL CONSTRAINT [DF_Laboratories_Turnaround] DEFAULT (5),
        [Notes] nvarchar(600) NULL,
        [IsActive] bit NOT NULL CONSTRAINT [DF_Laboratories_IsActive] DEFAULT (1),
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL
    );
    CREATE INDEX [IX_Laboratories_Name] ON [dbo].[Laboratories]([Name]);
    CREATE INDEX [IX_Laboratories_OwnerName] ON [dbo].[Laboratories]([OwnerName]);
    CREATE INDEX [IX_Laboratories_IsActive] ON [dbo].[Laboratories]([IsActive]);
END

IF OBJECT_ID(N'dbo.LabOrders', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[LabOrders] (
        [Id] bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [OrderNumber] nvarchar(40) NOT NULL,
        [PatientFolderId] bigint NOT NULL,
        [DoctorId] bigint NOT NULL,
        [LaboratoryId] bigint NOT NULL,
        [OrderDate] nvarchar(20) NOT NULL,
        [DueDate] nvarchar(20) NOT NULL,
        [DueTime] nvarchar(10) NULL,
        [EstimatedTurnaroundDays] int NULL,
        [TryInDate] nvarchar(20) NULL,
        [SentAt] datetime2 NULL,
        [ReadyAt] datetime2 NULL,
        [DeliveredAt] datetime2 NULL,
        [Status] smallint NOT NULL CONSTRAINT [DF_LabOrders_Status] DEFAULT (0),
        [Priority] nvarchar(20) NOT NULL CONSTRAINT [DF_LabOrders_Priority] DEFAULT (N'normal'),
        [CaseType] nvarchar(30) NOT NULL CONSTRAINT [DF_LabOrders_CaseType] DEFAULT (N'new'),
        [ImpressionType] nvarchar(40) NULL,
        [EnclosedItemsJson] nvarchar(max) NULL,
        [EnclosureNotes] nvarchar(400) NULL,
        [HasDigitalFiles] bit NOT NULL CONSTRAINT [DF_LabOrders_HasDigital] DEFAULT (0),
        [DigitalFileLink] nvarchar(300) NULL,
        [IsRemake] bit NOT NULL CONSTRAINT [DF_LabOrders_IsRemake] DEFAULT (0),
        [OriginalOrderId] bigint NULL,
        [RemakeReason] nvarchar(500) NULL,
        [Notes] nvarchar(1500) NULL,
        [LabNotes] nvarchar(1000) NULL,
        [TotalAmount] decimal(18,2) NOT NULL CONSTRAINT [DF_LabOrders_Total] DEFAULT (0),
        [DiscountAmount] decimal(18,2) NOT NULL CONSTRAINT [DF_LabOrders_Discount] DEFAULT (0),
        [PaidAmount] decimal(18,2) NOT NULL CONSTRAINT [DF_LabOrders_Paid] DEFAULT (0),
        [RemainingAmount] decimal(18,2) NOT NULL CONSTRAINT [DF_LabOrders_Remaining] DEFAULT (0),
        [PaymentStatus] nvarchar(20) NOT NULL CONSTRAINT [DF_LabOrders_PaymentStatus] DEFAULT (N'unpaid'),
        [PaymentMethod] nvarchar(30) NULL,
        [CreatedByUserId] nvarchar(450) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [FK_LabOrders_PatientFolders] FOREIGN KEY ([PatientFolderId]) REFERENCES [dbo].[PatientFolders]([Id]),
        CONSTRAINT [FK_LabOrders_Doctors] FOREIGN KEY ([DoctorId]) REFERENCES [dbo].[Doctors]([Id]),
        CONSTRAINT [FK_LabOrders_Laboratories] FOREIGN KEY ([LaboratoryId]) REFERENCES [dbo].[Laboratories]([Id]),
        CONSTRAINT [FK_LabOrders_OriginalOrder] FOREIGN KEY ([OriginalOrderId]) REFERENCES [dbo].[LabOrders]([Id])
    );
    CREATE UNIQUE INDEX [IX_LabOrders_OrderNumber] ON [dbo].[LabOrders]([OrderNumber]);
    CREATE INDEX [IX_LabOrders_Status] ON [dbo].[LabOrders]([Status]);
    CREATE INDEX [IX_LabOrders_OrderDate] ON [dbo].[LabOrders]([OrderDate]);
    CREATE INDEX [IX_LabOrders_DueDate] ON [dbo].[LabOrders]([DueDate]);
    CREATE INDEX [IX_LabOrders_PatientFolderId] ON [dbo].[LabOrders]([PatientFolderId]);
    CREATE INDEX [IX_LabOrders_DoctorId] ON [dbo].[LabOrders]([DoctorId]);
    CREATE INDEX [IX_LabOrders_LaboratoryId] ON [dbo].[LabOrders]([LaboratoryId]);
END

IF OBJECT_ID(N'dbo.LabOrders', N'U') IS NOT NULL AND COL_LENGTH(N'dbo.LabOrders', N'PaymentMethod') IS NULL
BEGIN
    ALTER TABLE [dbo].[LabOrders] ADD [PaymentMethod] nvarchar(30) NULL;
END

IF OBJECT_ID(N'dbo.LabOrderItems', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[LabOrderItems] (
        [Id] bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [LabOrderId] bigint NOT NULL,
        [ServiceCode] nvarchar(80) NOT NULL,
        [ServiceTitle] nvarchar(150) NOT NULL,
        [Category] nvarchar(40) NULL,
        [Material] nvarchar(100) NULL,
        [RestorationType] nvarchar(80) NULL,
        [Arch] nvarchar(20) NULL,
        [TeethJson] nvarchar(max) NULL,
        [BridgeComponentsJson] nvarchar(max) NULL,
        [ShadeGuide] nvarchar(40) NULL,
        [Shade] nvarchar(30) NULL,
        [StumpShade] nvarchar(30) NULL,
        [Margin] nvarchar(40) NULL,
        [Occlusion] nvarchar(40) NULL,
        [Thickness] nvarchar(20) NULL,
        [SurfaceFinish] nvarchar(40) NULL,
        [PonticDesign] nvarchar(40) NULL,
        [ContactType] nvarchar(40) NULL,
        [ImplantSystem] nvarchar(80) NULL,
        [ImplantConnection] nvarchar(40) NULL,
        [ImplantRetention] nvarchar(40) NULL,
        [AbutmentType] nvarchar(40) NULL,
        [ImplantPlatform] nvarchar(40) NULL,
        [UnitPrice] decimal(18,2) NOT NULL CONSTRAINT [DF_LabOrderItems_UnitPrice] DEFAULT (0),
        [Quantity] int NOT NULL CONSTRAINT [DF_LabOrderItems_Qty] DEFAULT (1),
        [TotalPrice] decimal(18,2) NOT NULL CONSTRAINT [DF_LabOrderItems_Total] DEFAULT (0),
        [PricingMethod] nvarchar(20) NOT NULL CONSTRAINT [DF_LabOrderItems_Pricing] DEFAULT (N'per_tooth'),
        [Notes] nvarchar(600) NULL,
        [SortOrder] int NOT NULL CONSTRAINT [DF_LabOrderItems_Sort] DEFAULT (0),
        CONSTRAINT [FK_LabOrderItems_LabOrders] FOREIGN KEY ([LabOrderId]) REFERENCES [dbo].[LabOrders]([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_LabOrderItems_LabOrderId] ON [dbo].[LabOrderItems]([LabOrderId]);
END";
        await ctx.Database.ExecuteSqlRawAsync(sql);
    }
}
