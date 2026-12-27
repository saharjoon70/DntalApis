using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DentalManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class migsetting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClinicSubscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfficeId = table.Column<int>(type: "int", nullable: false),
                    PlanTier = table.Column<byte>(type: "tinyint", nullable: false),
                    PlanName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DeploymentMode = table.Column<byte>(type: "tinyint", nullable: false),
                    BillingModel = table.Column<byte>(type: "tinyint", nullable: false),
                    LicenseKey = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    HardwareId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SignatureHash = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GracePeriodDays = table.Column<int>(type: "int", nullable: false, defaultValue: 7),
                    MaxDoctors = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    MaxBranches = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    StorageLimitMb = table.Column<long>(type: "bigint", nullable: false, defaultValue: 3072L),
                    UsedStorageMb = table.Column<long>(type: "bigint", nullable: false, defaultValue: 0L),
                    HasSmsReminder = table.Column<bool>(type: "bit", nullable: false),
                    HasDoctorCommission = table.Column<bool>(type: "bit", nullable: false),
                    HasInventoryAndReports = table.Column<bool>(type: "bit", nullable: false),
                    HasMultiBranchPanel = table.Column<bool>(type: "bit", nullable: false),
                    AutoRenew = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    LastVerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VerificationIntervalDays = table.Column<int>(type: "int", nullable: false, defaultValue: 14),
                    LastRecordedActivityAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsSuspended = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClinicSubscriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClinicSubscriptions_Clinics_OfficeId",
                        column: x => x.OfficeId,
                        principalTable: "Clinics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClinicSubscriptions_LicenseKey",
                table: "ClinicSubscriptions",
                column: "LicenseKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClinicSubscriptions_OfficeId",
                table: "ClinicSubscriptions",
                column: "OfficeId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClinicSubscriptions");
        }
    }
}
