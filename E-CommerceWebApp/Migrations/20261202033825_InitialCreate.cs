using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace E_CommerceWebApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "ecommerce");

            migrationBuilder.CreateTable(
                name: "Allergens",
                schema: "ecommerce",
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
                name: "AspNetRoles",
                schema: "ecommerce",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                schema: "ecommerce",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GenderIsMale = table.Column<bool>(type: "bit", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                schema: "ecommerce",
                columns: table => new
                {
                    CategoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "ume")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryID);
                });

            migrationBuilder.CreateTable(
                name: "Diets",
                schema: "ecommerce",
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
                schema: "ecommerce",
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
                name: "AspNetRoleClaims",
                schema: "ecommerce",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "ecommerce",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                schema: "ecommerce",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "ecommerce",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                schema: "ecommerce",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "ecommerce",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                schema: "ecommerce",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "ecommerce",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "ecommerce",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                schema: "ecommerce",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "ecommerce",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Carts",
                schema: "ecommerce",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TimeCreated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Carts_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "ecommerce",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                schema: "ecommerce",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TimeCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OrderStatus = table.Column<int>(type: "int", nullable: false),
                    TimeConfirmed = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "ecommerce",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                schema: "ecommerce",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CartID = table.Column<int>(type: "int", nullable: false),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<int>(type: "int", nullable: false),
                    SinglePrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CartItems_Carts_CartID",
                        column: x => x.CartID,
                        principalSchema: "ecommerce",
                        principalTable: "Carts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                schema: "ecommerce",
                columns: table => new
                {
                    OrderItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<int>(type: "int", nullable: false),
                    SinglePrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.OrderItemId);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalSchema: "ecommerce",
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductAllergens",
                schema: "ecommerce",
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
                        principalSchema: "ecommerce",
                        principalTable: "Allergens",
                        principalColumn: "AllergenID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductDiets",
                schema: "ecommerce",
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
                        principalSchema: "ecommerce",
                        principalTable: "Diets",
                        principalColumn: "DietID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductImage",
                schema: "ecommerce",
                columns: table => new
                {
                    ProductImageID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImageData = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProductID = table.Column<int>(type: "int", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductImage", x => x.ProductImageID);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                schema: "ecommerce",
                columns: table => new
                {
                    ProductID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductImageID = table.Column<int>(type: "int", nullable: true),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    UnitsInStock = table.Column<int>(type: "int", nullable: false),
                    Size = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    PrefectureId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductID);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "ecommerce",
                        principalTable: "Categories",
                        principalColumn: "CategoryID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Products_Prefectures_PrefectureId",
                        column: x => x.PrefectureId,
                        principalSchema: "ecommerce",
                        principalTable: "Prefectures",
                        principalColumn: "PrefectureID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Products_ProductImage_ProductImageID",
                        column: x => x.ProductImageID,
                        principalSchema: "ecommerce",
                        principalTable: "ProductImage",
                        principalColumn: "ProductImageID");
                });

            migrationBuilder.InsertData(
                schema: "ecommerce",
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
                schema: "ecommerce",
                table: "Diets",
                columns: new[] { "DietID", "Name" },
                values: new object[,]
                {
                    { 1, "Vegetarian" },
                    { 2, "Vegan" },
                    { 3, "Gluten-Free" }
                });

            migrationBuilder.InsertData(
                schema: "ecommerce",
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
                name: "IX_Allergens_Name",
                schema: "ecommerce",
                table: "Allergens",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                schema: "ecommerce",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                schema: "ecommerce",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                schema: "ecommerce",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                schema: "ecommerce",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                schema: "ecommerce",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                schema: "ecommerce",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                schema: "ecommerce",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_CartID",
                schema: "ecommerce",
                table: "CartItems",
                column: "CartID");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductID",
                schema: "ecommerce",
                table: "CartItems",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_UserId",
                schema: "ecommerce",
                table: "Carts",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Diets_Name",
                schema: "ecommerce",
                table: "Diets",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                schema: "ecommerce",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductID",
                schema: "ecommerce",
                table: "OrderItems",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                schema: "ecommerce",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Prefectures_Name",
                schema: "ecommerce",
                table: "Prefectures",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductAllergens_ProductsProductID",
                schema: "ecommerce",
                table: "ProductAllergens",
                column: "ProductsProductID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductDiets_ProductsProductID",
                schema: "ecommerce",
                table: "ProductDiets",
                column: "ProductsProductID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductImage_ProductID",
                schema: "ecommerce",
                table: "ProductImage",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                schema: "ecommerce",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_PrefectureId",
                schema: "ecommerce",
                table: "Products",
                column: "PrefectureId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ProductImageID",
                schema: "ecommerce",
                table: "Products",
                column: "ProductImageID");

            migrationBuilder.AddForeignKey(
                name: "FK_CartItems_Products_ProductID",
                schema: "ecommerce",
                table: "CartItems",
                column: "ProductID",
                principalSchema: "ecommerce",
                principalTable: "Products",
                principalColumn: "ProductID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Products_ProductID",
                schema: "ecommerce",
                table: "OrderItems",
                column: "ProductID",
                principalSchema: "ecommerce",
                principalTable: "Products",
                principalColumn: "ProductID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductAllergens_Products_ProductsProductID",
                schema: "ecommerce",
                table: "ProductAllergens",
                column: "ProductsProductID",
                principalSchema: "ecommerce",
                principalTable: "Products",
                principalColumn: "ProductID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductDiets_Products_ProductsProductID",
                schema: "ecommerce",
                table: "ProductDiets",
                column: "ProductsProductID",
                principalSchema: "ecommerce",
                principalTable: "Products",
                principalColumn: "ProductID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductImage_Products_ProductID",
                schema: "ecommerce",
                table: "ProductImage",
                column: "ProductID",
                principalSchema: "ecommerce",
                principalTable: "Products",
                principalColumn: "ProductID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductImage_Products_ProductID",
                schema: "ecommerce",
                table: "ProductImage");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims",
                schema: "ecommerce");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims",
                schema: "ecommerce");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins",
                schema: "ecommerce");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles",
                schema: "ecommerce");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens",
                schema: "ecommerce");

            migrationBuilder.DropTable(
                name: "CartItems",
                schema: "ecommerce");

            migrationBuilder.DropTable(
                name: "OrderItems",
                schema: "ecommerce");

            migrationBuilder.DropTable(
                name: "ProductAllergens",
                schema: "ecommerce");

            migrationBuilder.DropTable(
                name: "ProductDiets",
                schema: "ecommerce");

            migrationBuilder.DropTable(
                name: "AspNetRoles",
                schema: "ecommerce");

            migrationBuilder.DropTable(
                name: "Carts",
                schema: "ecommerce");

            migrationBuilder.DropTable(
                name: "Orders",
                schema: "ecommerce");

            migrationBuilder.DropTable(
                name: "Allergens",
                schema: "ecommerce");

            migrationBuilder.DropTable(
                name: "Diets",
                schema: "ecommerce");

            migrationBuilder.DropTable(
                name: "AspNetUsers",
                schema: "ecommerce");

            migrationBuilder.DropTable(
                name: "Products",
                schema: "ecommerce");

            migrationBuilder.DropTable(
                name: "Categories",
                schema: "ecommerce");

            migrationBuilder.DropTable(
                name: "Prefectures",
                schema: "ecommerce");

            migrationBuilder.DropTable(
                name: "ProductImage",
                schema: "ecommerce");
        }
    }
}
