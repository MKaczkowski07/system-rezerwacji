using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SystemRezerwacji.Migrations
{
    /// <inheritdoc />
    public partial class RenameImageUrlColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MainImageUrl",
                table: "AccommodationUnits",
                newName: "ImageUrl");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "AccommodationUnits",
                newName: "MainImageUrl");
        }
    }
}
