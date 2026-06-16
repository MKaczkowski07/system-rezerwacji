using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SystemRezerwacji.Migrations
{
    /// <inheritdoc />
    public partial class AddInteriorImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "InteriorImage1Url",
                table: "AccommodationUnits",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "InteriorImage2Url",
                table: "AccommodationUnits",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InteriorImage1Url",
                table: "AccommodationUnits");

            migrationBuilder.DropColumn(
                name: "InteriorImage2Url",
                table: "AccommodationUnits");
        }
    }
}
