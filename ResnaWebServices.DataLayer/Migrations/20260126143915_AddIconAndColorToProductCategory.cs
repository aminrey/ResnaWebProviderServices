using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResnaWebServices.RepositoryLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddIconAndColorToProductCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ColorClass",
                table: "WebProductCategories",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IconClass",
                table: "WebProductCategories",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ColorClass",
                table: "WebProductCategories");

            migrationBuilder.DropColumn(
                name: "IconClass",
                table: "WebProductCategories");
        }
    }
}
