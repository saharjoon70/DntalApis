using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.API.Extensions;

public static class EquipmentSchemaInitializer
{
    public static async Task EnsureEquipmentTablesAsync(DentalContext ctx)
    {
        const string sql = @"
IF OBJECT_ID(N'dbo.ClinicEquipments', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ClinicEquipments] (
        [Id] bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Code] nvarchar(40) NOT NULL,
        [Name] nvarchar(180) NOT NULL,
        [Category] nvarchar(60) NOT NULL CONSTRAINT [DF_ClinicEquipments_Category] DEFAULT (N'other'),
        [Brand] nvarchar(100) NULL,
        [Model] nvarchar(100) NULL,
        [SerialNumber] nvarchar(100) NULL,
        [Status] nvarchar(30) NOT NULL CONSTRAINT [DF_ClinicEquipments_Status] DEFAULT (N'active'),
        [Location] nvarchar(120) NULL,
        [WarrantyUntil] nvarchar(20) NULL,
        [PurchaseDate] nvarchar(20) NULL,
        [PurchasePrice] decimal(18,2) NOT NULL CONSTRAINT [DF_ClinicEquipments_PurchasePrice] DEFAULT (0),
        [SupplierName] nvarchar(160) NULL,
        [InvoiceNumber] nvarchar(60) NULL,
        [Notes] nvarchar(800) NULL,
        [IsActive] bit NOT NULL CONSTRAINT [DF_ClinicEquipments_IsActive] DEFAULT (1),
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL
    );
    CREATE UNIQUE INDEX [IX_ClinicEquipments_Code] ON [dbo].[ClinicEquipments]([Code]);
    CREATE INDEX [IX_ClinicEquipments_Status] ON [dbo].[ClinicEquipments]([Status]);
END

IF OBJECT_ID(N'dbo.EquipmentMovements', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[EquipmentMovements] (
        [Id] bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [RecordNumber] nvarchar(40) NOT NULL,
        [EquipmentId] bigint NOT NULL,
        [EquipmentName] nvarchar(180) NOT NULL,
        [Type] nvarchar(20) NOT NULL CONSTRAINT [DF_EquipmentMovements_Type] DEFAULT (N'repair'),
        [Status] nvarchar(30) NOT NULL CONSTRAINT [DF_EquipmentMovements_Status] DEFAULT (N'sent'),
        [PartyName] nvarchar(160) NOT NULL,
        [PartyPhone] nvarchar(40) NULL,
        [HandedOverTo] nvarchar(160) NULL,
        [HandedOverBy] nvarchar(160) NULL,
        [HandoverDate] nvarchar(20) NOT NULL,
        [ExpectedReturnDate] nvarchar(20) NULL,
        [ActualReturnDate] nvarchar(20) NULL,
        [InvoiceNumber] nvarchar(60) NULL,
        [TotalAmount] decimal(18,2) NOT NULL CONSTRAINT [DF_EquipmentMovements_Total] DEFAULT (0),
        [DepositAmount] decimal(18,2) NOT NULL CONSTRAINT [DF_EquipmentMovements_Deposit] DEFAULT (0),
        [FinalPaidAmount] decimal(18,2) NOT NULL CONSTRAINT [DF_EquipmentMovements_FinalPaid] DEFAULT (0),
        [PaidAmount] decimal(18,2) NOT NULL CONSTRAINT [DF_EquipmentMovements_Paid] DEFAULT (0),
        [RemainingAmount] decimal(18,2) NOT NULL CONSTRAINT [DF_EquipmentMovements_Remaining] DEFAULT (0),
        [PaymentDirection] nvarchar(10) NOT NULL CONSTRAINT [DF_EquipmentMovements_Direction] DEFAULT (N'pay'),
        [PaymentMethod] nvarchar(30) NULL,
        [PaymentStatus] nvarchar(20) NOT NULL CONSTRAINT [DF_EquipmentMovements_PayStatus] DEFAULT (N'pending_quote'),
        [IssueDescription] nvarchar(1000) NULL,
        [Notes] nvarchar(800) NULL,
        [CreatedByUserId] nvarchar(450) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [FK_EquipmentMovements_Equipments] FOREIGN KEY ([EquipmentId]) REFERENCES [dbo].[ClinicEquipments]([Id]) ON DELETE CASCADE
    );
    CREATE UNIQUE INDEX [IX_EquipmentMovements_RecordNumber] ON [dbo].[EquipmentMovements]([RecordNumber]);
    CREATE INDEX [IX_EquipmentMovements_EquipmentId] ON [dbo].[EquipmentMovements]([EquipmentId]);
    CREATE INDEX [IX_EquipmentMovements_Type] ON [dbo].[EquipmentMovements]([Type]);
    CREATE INDEX [IX_EquipmentMovements_Status] ON [dbo].[EquipmentMovements]([Status]);
END
";
        await ctx.Database.ExecuteSqlRawAsync(sql);
    }
}
