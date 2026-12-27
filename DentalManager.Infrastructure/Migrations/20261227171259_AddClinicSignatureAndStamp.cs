using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DentalManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddClinicSignatureAndStamp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SignatureContentType",
                table: "Clinics",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "SignatureImage",
                table: "Clinics",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StampContentType",
                table: "Clinics",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "StampImage",
                table: "Clinics",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Clinics",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "SignatureContentType", "SignatureImage", "StampContentType", "StampImage" },
                values: new object[] { null, null, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SignatureContentType",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "SignatureImage",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "StampContentType",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "StampImage",
                table: "Clinics");
        }
    }
}
