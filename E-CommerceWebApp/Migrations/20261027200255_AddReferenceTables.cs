using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace E_CommerceWebApp.Migrations
{
    /// <inheritdoc />
    public partial class AddReferenceTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PrefectureId",
                table: "Products",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Size",
                table: "Products",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Color",
                table: "Categories",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "ume");

            migrationBuilder.CreateTable(
                name: "Allergens",
                columns: table => new
                {
                    AllergenID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Allergens", x => x.AllergenID);
                });

            migrationBuilder.CreateTable(
                name: "Diets",
                columns: table => new
                {
                    DietID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Diets", x => x.DietID);
                });

            migrationBuilder.CreateTable(
                name: "Prefectures",
                columns: table => new
                {
                    PrefectureID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Kanji = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Region = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prefectures", x => x.PrefectureID);
                });

            migrationBuilder.CreateTable(
                name: "ProductAllergens",
                columns: table => new
                {
                    AllergensAllergenID = table.Column<int>(type: "int", nullable: false),
                    ProductsProductID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductAllergens", x => new { x.AllergensAllergenID, x.ProductsProductID });
                    table.ForeignKey(
                        name: "FK_ProductAllergens_Allergens_AllergensAllergenID",
                        column: x => x.AllergensAllergenID,
                        principalTable: "Allergens",
                        principalColumn: "AllergenID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductAllergens_Products_ProductsProductID",
                        column: x => x.ProductsProductID,
                        principalTable: "Products",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductDiets",
                columns: table => new
                {
                    DietsDietID = table.Column<int>(type: "int", nullable: false),
                    ProductsProductID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductDiets", x => new { x.DietsDietID, x.ProductsProductID });
                    table.ForeignKey(
                        name: "FK_ProductDiets_Diets_DietsDietID",
                        column: x => x.DietsDietID,
                        principalTable: "Diets",
                        principalColumn: "DietID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductDiets_Products_ProductsProductID",
                        column: x => x.ProductsProductID,
                        principalTable: "Products",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Allergens",
                columns: new[] { "AllergenID", "Name" },
                values: new object[,]
                {
                    { 1, "Wheat" },
                    { 2, "Milk" },
                    { 3, "Eggs" },
                    { 4, "Soy" },
                    { 5, "Peanuts" },
                    { 6, "Tree nuts" },
                    { 7, "Sesame" },
                    { 8, "Fish" },
                    { 9, "Crustacean shellfish" },
                    { 10, "Mollusk shellfish" },
                    { 11, "Alcohol" }
                });

            migrationBuilder.InsertData(
                table: "Diets",
                columns: new[] { "DietID", "Name" },
                values: new object[,]
                {
                    { 1, "Vegetarian" },
                    { 2, "Vegan" },
                    { 3, "Gluten-Free" }
                });

            migrationBuilder.InsertData(
                table: "Prefectures",
                columns: new[] { "PrefectureID", "Kanji", "Name", "Region" },
                values: new object[,]
                {
                    { 1, "北海道", "Hokkaido", "Hokkaido" },
                    { 2, "青森", "Aomori", "Tohoku" },
                    { 3, "岩手", "Iwate", "Tohoku" },
                    { 4, "宮城", "Miyagi", "Tohoku" },
                    { 5, "秋田", "Akita", "Tohoku" },
                    { 6, "山形", "Yamagata", "Tohoku" },
                    { 7, "福島", "Fukushima", "Tohoku" },
                    { 8, "茨城", "Ibaraki", "Kanto" },
                    { 9, "栃木", "Tochigi", "Kanto" },
                    { 10, "群馬", "Gunma", "Kanto" },
                    { 11, "埼玉", "Saitama", "Kanto" },
                    { 12, "千葉", "Chiba", "Kanto" },
                    { 13, "東京", "Tokyo", "Kanto" },
                    { 14, "神奈川", "Kanagawa", "Kanto" },
                    { 15, "新潟", "Niigata", "Chubu" },
                    { 16, "富山", "Toyama", "Chubu" },
                    { 17, "石川", "Ishikawa", "Chubu" },
                    { 18, "福井", "Fukui", "Chubu" },
                    { 19, "山梨", "Yamanashi", "Chubu" },
                    { 20, "長野", "Nagano", "Chubu" },
                    { 21, "岐阜", "Gifu", "Chubu" },
                    { 22, "静岡", "Shizuoka", "Chubu" },
                    { 23, "愛知", "Aichi", "Chubu" },
                    { 24, "三重", "Mie", "Kansai" },
                    { 25, "滋賀", "Shiga", "Kansai" },
                    { 26, "京都", "Kyoto", "Kansai" },
                    { 27, "大阪", "Osaka", "Kansai" },
                    { 28, "兵庫", "Hyogo", "Kansai" },
                    { 29, "奈良", "Nara", "Kansai" },
                    { 30, "和歌山", "Wakayama", "Kansai" },
                    { 31, "鳥取", "Tottori", "Chugoku" },
                    { 32, "島根", "Shimane", "Chugoku" },
                    { 33, "岡山", "Okayama", "Chugoku" },
                    { 34, "広島", "Hiroshima", "Chugoku" },
                    { 35, "山口", "Yamaguchi", "Chugoku" },
                    { 36, "徳島", "Tokushima", "Shikoku" },
                    { 37, "香川", "Kagawa", "Shikoku" },
                    { 38, "愛媛", "Ehime", "Shikoku" },
                    { 39, "高知", "Kochi", "Shikoku" },
                    { 40, "福岡", "Fukuoka", "Kyushu" },
                    { 41, "佐賀", "Saga", "Kyushu" },
                    { 42, "長崎", "Nagasaki", "Kyushu" },
                    { 43, "熊本", "Kumamoto", "Kyushu" },
                    { 44, "大分", "Oita", "Kyushu" },
                    { 45, "宮崎", "Miyazaki", "Kyushu" },
                    { 46, "鹿児島", "Kagoshima", "Kyushu" },
                    { 47, "沖縄", "Okinawa", "Kyushu" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_PrefectureId",
                table: "Products",
                column: "PrefectureId");

            migrationBuilder.CreateIndex(
                name: "IX_Allergens_Name",
                table: "Allergens",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Diets_Name",
                table: "Diets",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prefectures_Name",
                table: "Prefectures",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductAllergens_ProductsProductID",
                table: "ProductAllergens",
                column: "ProductsProductID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductDiets_ProductsProductID",
                table: "ProductDiets",
                column: "ProductsProductID");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Prefectures_PrefectureId",
                table: "Products",
                column: "PrefectureId",
                principalTable: "Prefectures",
                principalColumn: "PrefectureID",
                onDelete: ReferentialAction.SetNull);

            // the existing aisles keep the hues they had in code (ViewModel/Hues.cs)
            migrationBuilder.Sql("""
                UPDATE Categories SET Color = 'beni'   WHERE CategoryName = N'Chips & Savory Snacks';
                UPDATE Categories SET Color = 'sakura' WHERE CategoryName = N'Sweets & Chocolates';
                UPDATE Categories SET Color = 'matcha' WHERE CategoryName = N'Tea & Coffee';
                UPDATE Categories SET Color = 'shiso'  WHERE CategoryName = N'Gummies & Candies';
                UPDATE Categories SET Color = 'kinako' WHERE CategoryName = N'Cookies & Biscuits';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Prefectures_PrefectureId",
                table: "Products");

            migrationBuilder.DropTable(
                name: "Prefectures");

            migrationBuilder.DropTable(
                name: "ProductAllergens");

            migrationBuilder.DropTable(
                name: "ProductDiets");

            migrationBuilder.DropTable(
                name: "Allergens");

            migrationBuilder.DropTable(
                name: "Diets");

            migrationBuilder.DropIndex(
                name: "IX_Products_PrefectureId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PrefectureId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Size",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Color",
                table: "Categories");
        }
    }
}
