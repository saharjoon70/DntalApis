using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DentalManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mig456 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InsuranceType",
                table: "PatientFolders");

            migrationBuilder.AddColumn<int>(
                name: "InsuranceContractId",
                table: "PatientFolders",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientFolders_InsuranceContractId",
                table: "PatientFolders",
                column: "InsuranceContractId");

            migrationBuilder.AddForeignKey(
                name: "FK_PatientFolders_InsuranceContracts_InsuranceContractId",
                table: "PatientFolders",
                column: "InsuranceContractId",
                principalTable: "InsuranceContracts",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PatientFolders_InsuranceContracts_InsuranceContractId",
                table: "PatientFolders");

            migrationBuilder.DropIndex(
                name: "IX_PatientFolders_InsuranceContractId",
                table: "PatientFolders");

            migrationBuilder.DropColumn(
                name: "InsuranceContractId",
                table: "PatientFolders");

            migrationBuilder.AddColumn<string>(
                name: "InsuranceType",
                table: "PatientFolders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }
    }
}
