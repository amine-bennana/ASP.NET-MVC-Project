using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CafeRestaurant.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateMySql : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ContactMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Subject = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Message = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactMessages", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MenuItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MenuItems_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "DisplayOrder", "Name" },
                values: new object[,]
                {
                    { 1, 1, "Drinks" },
                    { 2, 2, "Food" },
                    { 3, 3, "Desserts" }
                });

            migrationBuilder.InsertData(
                table: "MenuItems",
                columns: new[] { "Id", "CategoryId", "Description", "ImageUrl", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 1, "Rich espresso with steamed milk and foam", "/images/cappuccino.jpg", "Cappuccino", 3.99m },
                    { 2, 2, "Buttery, flaky pastry", "/images/croissant.jpg", "Croissant", 2.99m },
                    { 3, 1, "Espresso with a lot of steamed milk", "/images/latte.jpg", "Latte", 4.29m },
                    { 4, 2, "Sourdough bread with avocado, cherry tomatoes, and feta", "/images/avocado-toast.jpg", "Avocado Toast", 8.99m },
                    { 5, 1, "Chilled coffee with milk and sweetener", "/images/iced-coffee.jpg", "Iced Coffee", 3.49m },
                    { 6, 3, "Freshly baked with dark chocolate chips", "/images/cookie.jpg", "Chocolate Chip Cookie", 2.49m },
                    { 7, 3, "Classic Italian dessert with coffee-soaked ladyfingers and mascarpone", "/images/tiramisu.jpg", "Tiramisu", 5.99m },
                    { 8, 3, "Warm chocolate cake with a molten center, served with vanilla ice cream", "/images/lava-cake.jpg", "Chocolate Lava Cake", 6.99m },
                    { 9, 3, "Creamy New York-style cheesecake with berry compote", "/images/cheesecake.jpg", "Cheesecake", 5.49m },
                    { 10, 3, "Rich custard base topped with a layer of hardened caramelized sugar", "/images/creme-brulee.jpg", "Crème Brûlée", 6.49m },
                    { 11, 2, "English muffin topped with Canadian bacon, poached eggs, and hollandaise sauce", "/images/eggs-benedict.jpg", "Eggs Benedict", 12.99m },
                    { 12, 2, "Sourdough bread with smashed avocado, feta, cherry tomatoes, and balsamic glaze", "/images/avocado-toast.jpg", "Avocado & Feta Toast", 9.99m },
                    { 13, 2, "Scrambled eggs, black beans, cheese, and salsa wrapped in a flour tortilla", "/images/breakfast-burrito.jpg", "Breakfast Burrito", 10.49m },
                    { 14, 2, "Fluffy buttermilk pancakes with maple syrup and butter", "/images/pancakes.jpg", "Pancake Stack", 8.99m },
                    { 15, 2, "Greek yogurt with granola, fresh berries, and honey", "/images/yogurt-parfait.jpg", "Greek Yogurt Parfait", 7.49m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_CategoryId",
                table: "MenuItems",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContactMessages");

            migrationBuilder.DropTable(
                name: "MenuItems");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
