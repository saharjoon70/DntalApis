using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DentalManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddClinicCurrency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Currency",
                table: "Clinics",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "IRT");

            migrationBuilder.UpdateData(
                table: "Clinics",
                keyColumn: "Id",
                keyValue: 1,
                column: "Currency",
                value: "IRT");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Currency",
                table: "Clinics");
        }
    }
}
