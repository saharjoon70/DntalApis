using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DentalManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class migconsent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SignatureContentType",
                table: "Doctors",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "SignatureImage",
                table: "Doctors",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StampContentType",
                table: "Doctors",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "StampImage",
                table: "Doctors",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PatientConsents",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientFolderId = table.Column<long>(type: "bigint", nullable: false),
                    DoctorId = table.Column<long>(type: "bigint", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    TemplateKeysJson = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ToothNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DoctorName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DateLabel = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TimeLabel = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    SignerRole = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    SignerName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    SignerNationalCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    SignerRelation = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    IsIlliterate = table.Column<bool>(type: "bit", nullable: false),
                    WitnessName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    WitnessRelation = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    MedicalSnapshot = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Method = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SignatureUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ScanUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BinderNote = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientConsents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientConsents_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PatientConsents_PatientFolders_PatientFolderId",
                        column: x => x.PatientFolderId,
                        principalTable: "PatientFolders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PatientConsents_DoctorId",
                table: "PatientConsents",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientConsents_PatientFolderId_CreatedAt",
                table: "PatientConsents",
                columns: new[] { "PatientFolderId", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PatientConsents");

            migrationBuilder.DropColumn(
                name: "SignatureContentType",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "SignatureImage",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "StampContentType",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "StampImage",
                table: "Doctors");
        }
    }
}
