using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AKStudios.ProductsService.Migrations
{
    /// <inheritdoc />
    public partial class AddCardImageAndRenameFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FullUrl",
                table: "ProductImages",
                newName: "Full");

            migrationBuilder.RenameColumn(
                name: "FitUrl",
                table: "ProductImages",
                newName: "Fit");

            migrationBuilder.AddColumn<string>(
                name: "CardImage",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CardImage",
                table: "Products");

            migrationBuilder.RenameColumn(
                name: "Full",
                table: "ProductImages",
                newName: "FullUrl");

            migrationBuilder.RenameColumn(
                name: "Fit",
                table: "ProductImages",
                newName: "FitUrl");
        }
    }
}
