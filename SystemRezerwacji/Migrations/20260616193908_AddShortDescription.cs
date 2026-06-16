using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SystemRezerwacji.Migrations
{
    /// <inheritdoc />
    public partial class AddShortDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ShortDescription",
                table: "AccommodationUnits",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShortDescription",
                table: "AccommodationUnits");
        }
    }
}
