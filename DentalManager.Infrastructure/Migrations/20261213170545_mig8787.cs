using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DentalManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mig8787 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClinicPaymentAccounts",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Number = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Bank = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Owner = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClinicPaymentAccounts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PatientCheques",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientFolderId = table.Column<long>(type: "bigint", nullable: false),
                    Number = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Bank = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DueDate = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientCheques", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientCheques_PatientFolders_PatientFolderId",
                        column: x => x.PatientFolderId,
                        principalTable: "PatientFolders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PatientInstallments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientFolderId = table.Column<long>(type: "bigint", nullable: false),
                    PlanId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Treatment = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Number = table.Column<int>(type: "int", nullable: false),
                    Total = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DueDate = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PaidPaymentId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientInstallments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientInstallments_PatientFolders_PatientFolderId",
                        column: x => x.PatientFolderId,
                        principalTable: "PatientFolders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PatientPayments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientFolderId = table.Column<long>(type: "bigint", nullable: false),
                    Date = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Time = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Method = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Treatment = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Invoice = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Discount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    DiscountReason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AccountId = table.Column<long>(type: "bigint", nullable: true),
                    AccountTitleSnapshot = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RefundTo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    RelatedChequeId = table.Column<long>(type: "bigint", nullable: true),
                    RelatedInstallmentId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientPayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientPayments_ClinicPaymentAccounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "ClinicPaymentAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PatientPayments_PatientFolders_PatientFolderId",
                        column: x => x.PatientFolderId,
                        principalTable: "PatientFolders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClinicPaymentAccounts_Type_IsActive",
                table: "ClinicPaymentAccounts",
                columns: new[] { "Type", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientCheques_PatientFolderId",
                table: "PatientCheques",
                column: "PatientFolderId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientCheques_Status",
                table: "PatientCheques",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInstallments_PatientFolderId",
                table: "PatientInstallments",
                column: "PatientFolderId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInstallments_PlanId",
                table: "PatientInstallments",
                column: "PlanId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientPayments_AccountId",
                table: "PatientPayments",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientPayments_CreatedAt",
                table: "PatientPayments",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_PatientPayments_PatientFolderId",
                table: "PatientPayments",
                column: "PatientFolderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PatientCheques");

            migrationBuilder.DropTable(
                name: "PatientInstallments");

            migrationBuilder.DropTable(
                name: "PatientPayments");

            migrationBuilder.DropTable(
                name: "ClinicPaymentAccounts");
        }
    }
}
