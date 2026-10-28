using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_CommerceWebApp.Migrations
{
    /// <inheritdoc />
    public partial class DropProductDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // the raw "Product of X#Common Allergens:...#Vegetarian#1 Bag" text now lives in
            // Products.PrefectureId, Products.Size, ProductDiets and ProductAllergens (moved before this ran)
            migrationBuilder.DropColumn(
                name: "Details",
                table: "Products");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Details",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
