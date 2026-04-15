using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RutaSeguraRD.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAccidentCoordinates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                table: "AccidentReports",
                type: "REAL",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                table: "AccidentReports",
                type: "REAL",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "AccidentReports");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "AccidentReports");
        }
    }
}
