using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DentalManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class migpjjjhhgttfghj : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PatientPayments_ClinicPaymentAccounts_AccountId",
                table: "PatientPayments");

            migrationBuilder.DropIndex(
                name: "IX_PatientPayments_CreatedAt",
                table: "PatientPayments");

            migrationBuilder.DropIndex(
                name: "IX_PatientPayments_PatientFolderId",
                table: "PatientPayments");

            migrationBuilder.DropIndex(
                name: "IX_PatientPayments_SessionId",
                table: "PatientPayments");

            migrationBuilder.DropIndex(
                name: "IX_PatientCheques_Status",
                table: "PatientCheques");

            migrationBuilder.DropColumn(
                name: "AccountTitleSnapshot",
                table: "PatientPayments");

            migrationBuilder.DropColumn(
                name: "AllocationsJson",
                table: "PatientPayments");

            migrationBuilder.DropColumn(
                name: "DiscountReason",
                table: "PatientPayments");

            migrationBuilder.DropColumn(
                name: "Invoice",
                table: "PatientPayments");

            migrationBuilder.DropColumn(
                name: "SessionId",
                table: "PatientPayments");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "PatientInvoiceItems");

            migrationBuilder.DropColumn(
                name: "Bank",
                table: "PatientCheques");

            migrationBuilder.DropColumn(
                name: "Bank",
                table: "ClinicPaymentAccounts");

            migrationBuilder.RenameColumn(
                name: "Method",
                table: "PatientPayments",
                newName: "ReceiptNumber");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "PatientPayments",
                newName: "PaidAt");

            migrationBuilder.AlterColumn<string>(
                name: "RefundTo",
                table: "PatientPayments",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Note",
                table: "PatientPayments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.DropIndex(
                name: "IX_PatientPayments_AccountId",
                table: "PatientPayments");

            migrationBuilder.AlterColumn<int>(
                name: "AccountId",
                table: "PatientPayments",
                type: "int",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientPayments_AccountId",
                table: "PatientPayments",
                column: "AccountId");

            migrationBuilder.AddColumn<string>(
                name: "DiscountNote",
                table: "PatientPayments",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DiscountPresetId",
                table: "PatientPayments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "PaymentMethodId",
                table: "PatientPayments",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AlterColumn<byte>(
                name: "Status",
                table: "PatientInvoices",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<short>(
                name: "SessionNumber",
                table: "PatientInvoices",
                type: "smallint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<byte>(
                name: "ToothNo",
                table: "PatientInvoiceItems",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Treatment",
                table: "PatientInstallments",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<byte>(
                name: "Total",
                table: "PatientInstallments",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<byte>(
                name: "Status",
                table: "PatientInstallments",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "PlanId",
                table: "PatientInstallments",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64);

            migrationBuilder.AlterColumn<byte>(
                name: "Number",
                table: "PatientInstallments",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<byte>(
                name: "Status",
                table: "PatientCheques",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Note",
                table: "PatientCheques",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AddColumn<short>(
                name: "BankId",
                table: "PatientCheques",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AlterColumn<byte>(
                name: "Type",
                table: "DiscountPresets",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldDefaultValue: "percent");

            migrationBuilder.AlterColumn<byte>(
                name: "SortOrder",
                table: "DiscountPresets",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Color",
                table: "DiscountPresets",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "#0ea5b7",
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30,
                oldDefaultValue: "#0ea5b7");

            migrationBuilder.AlterColumn<byte>(
                name: "Type",
                table: "ClinicPaymentAccounts",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Owner",
                table: "ClinicPaymentAccounts",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.DropPrimaryKey(
                name: "PK_ClinicPaymentAccounts",
                table: "ClinicPaymentAccounts");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "ClinicPaymentAccounts",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClinicPaymentAccounts",
                table: "ClinicPaymentAccounts",
                column: "Id");

            migrationBuilder.AddColumn<short>(
                name: "BankId",
                table: "ClinicPaymentAccounts",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.CreateTable(
                name: "Banks",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Color = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "#0ea5b7"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Banks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PatientPaymentAllocations",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientPaymentId = table.Column<long>(type: "bigint", nullable: false),
                    PatientInvoiceId = table.Column<long>(type: "bigint", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientPaymentAllocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientPaymentAllocations_PatientInvoices_PatientInvoiceId",
                        column: x => x.PatientInvoiceId,
                        principalTable: "PatientInvoices",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientPaymentAllocations_PatientPayments_PatientPaymentId",
                        column: x => x.PatientPaymentId,
                        principalTable: "PatientPayments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PaymentMethods",
                columns: table => new
                {
                    Id = table.Column<byte>(type: "tinyint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ReceiptPrefix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    RequiredAccountType = table.Column<byte>(type: "tinyint", nullable: true),
                    RequiresCheque = table.Column<bool>(type: "bit", nullable: false),
                    CreatesInstallments = table.Column<bool>(type: "bit", nullable: false),
                    IsRefund = table.Column<bool>(type: "bit", nullable: false),
                    IsDeposit = table.Column<bool>(type: "bit", nullable: false),
                    AllowInInvoicePayment = table.Column<bool>(type: "bit", nullable: false),
                    AllowInDeposit = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentMethods", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Banks",
                columns: new[] { "Id", "Code", "Color", "CreatedAt", "IsActive", "Name", "SortOrder", "UpdatedAt" },
                values: new object[,]
                {
                    { (short)1, "melli", "#0055a5", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "ملی", (byte)1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { (short)2, "mellat", "#c8102e", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "ملت", (byte)2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { (short)3, "saderat", "#1d4ed8", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "صادرات", (byte)3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { (short)4, "tejarat", "#2563eb", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "تجارت", (byte)4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { (short)5, "sepah", "#b45309", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "سپه", (byte)5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { (short)6, "keshavarzi", "#15803d", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "کشاورزی", (byte)6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { (short)7, "maskan", "#ea580c", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "مسکن", (byte)7, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { (short)8, "pasargad", "#ca8a04", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "پاسارگاد", (byte)8, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { (short)9, "parsian", "#9f1239", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "پارسیان", (byte)9, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { (short)10, "saman", "#0284c7", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "سامان", (byte)10, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { (short)11, "enbank", "#7c3aed", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "اقتصاد نوین", (byte)11, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { (short)12, "shahr", "#dc2626", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "شهر", (byte)12, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { (short)13, "resalat", "#0d9488", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "رسالت", (byte)13, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { (short)14, "refah", "#4338ca", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "رفاه", (byte)14, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { (byte)1, (byte)1 });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { (byte)2, (byte)1 });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { (byte)3, (byte)1 });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { (byte)4, (byte)1 });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { (byte)5, (byte)1 });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { (byte)6, (byte)1 });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { (byte)7, (byte)1 });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { (byte)8, (byte)1 });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { (byte)9, (byte)1 });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { (byte)10, (byte)1 });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { (byte)11, (byte)1 });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { (byte)12, (byte)1 });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { (byte)13, (byte)1 });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { (byte)14, (byte)1 });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { (byte)15, (byte)1 });

            migrationBuilder.InsertData(
                table: "PaymentMethods",
                columns: new[] { "Id", "AllowInDeposit", "AllowInInvoicePayment", "Code", "CreatedAt", "CreatesInstallments", "Icon", "IsActive", "IsDeposit", "IsRefund", "ReceiptPrefix", "RequiredAccountType", "RequiresCheque", "SortOrder", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { (byte)1, true, true, "cash", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "💵", true, false, false, "FAC", null, false, (byte)1, "نقد", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { (byte)2, true, true, "card", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "💳", true, false, false, "FAC", (byte)2, false, (byte)2, "کارتخوان", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { (byte)3, true, true, "transfer", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "🏦", true, false, false, "FAC", (byte)1, false, (byte)3, "کارت به کارت", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { (byte)4, false, true, "installment", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "📅", true, false, false, "INS", null, false, (byte)4, "اقساط", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { (byte)5, true, false, "cheque", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "📝", true, false, false, "CHQ", null, true, (byte)5, "چک", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { (byte)6, false, false, "deposit", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "💰", true, true, false, "DEP", null, false, (byte)6, "بیعانه", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { (byte)7, false, false, "refund", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "↩️", true, false, true, "RFD", null, false, (byte)7, "بازگشت وجه", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PatientPayments_DiscountPresetId",
                table: "PatientPayments",
                column: "DiscountPresetId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientPayments_PaidAt_PaymentMethodId",
                table: "PatientPayments",
                columns: new[] { "PaidAt", "PaymentMethodId" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientPayments_PatientFolderId_PaidAt",
                table: "PatientPayments",
                columns: new[] { "PatientFolderId", "PaidAt" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientPayments_PaymentMethodId",
                table: "PatientPayments",
                column: "PaymentMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientPayments_ReceiptNumber",
                table: "PatientPayments",
                column: "ReceiptNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientPayments_RelatedChequeId",
                table: "PatientPayments",
                column: "RelatedChequeId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientPayments_RelatedInstallmentId",
                table: "PatientPayments",
                column: "RelatedInstallmentId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInvoices_Status_CreatedAt",
                table: "PatientInvoices",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientInstallments_Status_CreatedAt",
                table: "PatientInstallments",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientCheques_BankId",
                table: "PatientCheques",
                column: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientCheques_Status_CreatedAt",
                table: "PatientCheques",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ClinicPaymentAccounts_BankId",
                table: "ClinicPaymentAccounts",
                column: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicPaymentAccounts_Type",
                table: "ClinicPaymentAccounts",
                column: "Type",
                unique: true,
                filter: "[IsDefault] = 1 AND [IsActive] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Banks_Code",
                table: "Banks",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Banks_IsActive_SortOrder",
                table: "Banks",
                columns: new[] { "IsActive", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_Banks_Name",
                table: "Banks",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientPaymentAllocations_PatientInvoiceId",
                table: "PatientPaymentAllocations",
                column: "PatientInvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientPaymentAllocations_PatientPaymentId_PatientInvoiceId",
                table: "PatientPaymentAllocations",
                columns: new[] { "PatientPaymentId", "PatientInvoiceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PaymentMethods_Code",
                table: "PaymentMethods",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PaymentMethods_IsActive_SortOrder",
                table: "PaymentMethods",
                columns: new[] { "IsActive", "SortOrder" });

            migrationBuilder.AddForeignKey(
                name: "FK_ClinicPaymentAccounts_Banks_BankId",
                table: "ClinicPaymentAccounts",
                column: "BankId",
                principalTable: "Banks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientCheques_Banks_BankId",
                table: "PatientCheques",
                column: "BankId",
                principalTable: "Banks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientPayments_ClinicPaymentAccounts_AccountId",
                table: "PatientPayments",
                column: "AccountId",
                principalTable: "ClinicPaymentAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientPayments_DiscountPresets_DiscountPresetId",
                table: "PatientPayments",
                column: "DiscountPresetId",
                principalTable: "DiscountPresets",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientPayments_PatientCheques_RelatedChequeId",
                table: "PatientPayments",
                column: "RelatedChequeId",
                principalTable: "PatientCheques",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PatientPayments_PatientInstallments_RelatedInstallmentId",
                table: "PatientPayments",
                column: "RelatedInstallmentId",
                principalTable: "PatientInstallments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PatientPayments_PaymentMethods_PaymentMethodId",
                table: "PatientPayments",
                column: "PaymentMethodId",
                principalTable: "PaymentMethods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClinicPaymentAccounts_Banks_BankId",
                table: "ClinicPaymentAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientCheques_Banks_BankId",
                table: "PatientCheques");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientPayments_ClinicPaymentAccounts_AccountId",
                table: "PatientPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientPayments_DiscountPresets_DiscountPresetId",
                table: "PatientPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientPayments_PatientCheques_RelatedChequeId",
                table: "PatientPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientPayments_PatientInstallments_RelatedInstallmentId",
                table: "PatientPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientPayments_PaymentMethods_PaymentMethodId",
                table: "PatientPayments");

            migrationBuilder.DropTable(
                name: "Banks");

            migrationBuilder.DropTable(
                name: "PatientPaymentAllocations");

            migrationBuilder.DropTable(
                name: "PaymentMethods");

            migrationBuilder.DropIndex(
                name: "IX_PatientPayments_DiscountPresetId",
                table: "PatientPayments");

            migrationBuilder.DropIndex(
                name: "IX_PatientPayments_PaidAt_PaymentMethodId",
                table: "PatientPayments");

            migrationBuilder.DropIndex(
                name: "IX_PatientPayments_PatientFolderId_PaidAt",
                table: "PatientPayments");

            migrationBuilder.DropIndex(
                name: "IX_PatientPayments_PaymentMethodId",
                table: "PatientPayments");

            migrationBuilder.DropIndex(
                name: "IX_PatientPayments_ReceiptNumber",
                table: "PatientPayments");

            migrationBuilder.DropIndex(
                name: "IX_PatientPayments_RelatedChequeId",
                table: "PatientPayments");

            migrationBuilder.DropIndex(
                name: "IX_PatientPayments_RelatedInstallmentId",
                table: "PatientPayments");

            migrationBuilder.DropIndex(
                name: "IX_PatientInvoices_Status_CreatedAt",
                table: "PatientInvoices");

            migrationBuilder.DropIndex(
                name: "IX_PatientInstallments_Status_CreatedAt",
                table: "PatientInstallments");

            migrationBuilder.DropIndex(
                name: "IX_PatientCheques_BankId",
                table: "PatientCheques");

            migrationBuilder.DropIndex(
                name: "IX_PatientCheques_Status_CreatedAt",
                table: "PatientCheques");

            migrationBuilder.DropIndex(
                name: "IX_ClinicPaymentAccounts_BankId",
                table: "ClinicPaymentAccounts");

            migrationBuilder.DropIndex(
                name: "IX_ClinicPaymentAccounts_Type",
                table: "ClinicPaymentAccounts");

            migrationBuilder.DropColumn(
                name: "DiscountNote",
                table: "PatientPayments");

            migrationBuilder.DropColumn(
                name: "DiscountPresetId",
                table: "PatientPayments");

            migrationBuilder.DropColumn(
                name: "PaymentMethodId",
                table: "PatientPayments");

            migrationBuilder.DropColumn(
                name: "BankId",
                table: "PatientCheques");

            migrationBuilder.DropColumn(
                name: "BankId",
                table: "ClinicPaymentAccounts");

            migrationBuilder.RenameColumn(
                name: "ReceiptNumber",
                table: "PatientPayments",
                newName: "Method");

            migrationBuilder.RenameColumn(
                name: "PaidAt",
                table: "PatientPayments",
                newName: "CreatedAt");

            migrationBuilder.AlterColumn<string>(
                name: "RefundTo",
                table: "PatientPayments",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Note",
                table: "PatientPayments",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.DropIndex(
                name: "IX_PatientPayments_AccountId",
                table: "PatientPayments");

            migrationBuilder.AlterColumn<long>(
                name: "AccountId",
                table: "PatientPayments",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientPayments_AccountId",
                table: "PatientPayments",
                column: "AccountId");

            migrationBuilder.AddColumn<string>(
                name: "AccountTitleSnapshot",
                table: "PatientPayments",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AllocationsJson",
                table: "PatientPayments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiscountReason",
                table: "PatientPayments",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Invoice",
                table: "PatientPayments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SessionId",
                table: "PatientPayments",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "PatientInvoices",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AlterColumn<int>(
                name: "SessionNumber",
                table: "PatientInvoices",
                type: "int",
                nullable: false,
                oldClrType: typeof(short),
                oldType: "smallint");

            migrationBuilder.AlterColumn<int>(
                name: "ToothNo",
                table: "PatientInvoiceItems",
                type: "int",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "PatientInvoiceItems",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Treatment",
                table: "PatientInstallments",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<int>(
                name: "Total",
                table: "PatientInstallments",
                type: "int",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "PatientInstallments",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AlterColumn<string>(
                name: "PlanId",
                table: "PatientInstallments",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<int>(
                name: "Number",
                table: "PatientInstallments",
                type: "int",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "PatientCheques",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AlterColumn<string>(
                name: "Note",
                table: "PatientCheques",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Bank",
                table: "PatientCheques",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "DiscountPresets",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "percent",
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AlterColumn<int>(
                name: "SortOrder",
                table: "DiscountPresets",
                type: "int",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AlterColumn<string>(
                name: "Color",
                table: "DiscountPresets",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "#0ea5b7",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldDefaultValue: "#0ea5b7");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "ClinicPaymentAccounts",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AlterColumn<string>(
                name: "Owner",
                table: "ClinicPaymentAccounts",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120);

            migrationBuilder.DropPrimaryKey(
                name: "PK_ClinicPaymentAccounts",
                table: "ClinicPaymentAccounts");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "ClinicPaymentAccounts",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClinicPaymentAccounts",
                table: "ClinicPaymentAccounts",
                column: "Id");

            migrationBuilder.AddColumn<string>(
                name: "Bank",
                table: "ClinicPaymentAccounts",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { 1, "percent" });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { 2, "percent" });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { 3, "percent" });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { 4, "percent" });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { 5, "percent" });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { 6, "percent" });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { 7, "percent" });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { 8, "percent" });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { 9, "percent" });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { 10, "percent" });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { 11, "percent" });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { 12, "percent" });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { 13, "percent" });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { 14, "percent" });

            migrationBuilder.UpdateData(
                table: "DiscountPresets",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "SortOrder", "Type" },
                values: new object[] { 15, "percent" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientPayments_CreatedAt",
                table: "PatientPayments",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_PatientPayments_PatientFolderId",
                table: "PatientPayments",
                column: "PatientFolderId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientPayments_SessionId",
                table: "PatientPayments",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientCheques_Status",
                table: "PatientCheques",
                column: "Status");

            migrationBuilder.AddForeignKey(
                name: "FK_PatientPayments_ClinicPaymentAccounts_AccountId",
                table: "PatientPayments",
                column: "AccountId",
                principalTable: "ClinicPaymentAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}