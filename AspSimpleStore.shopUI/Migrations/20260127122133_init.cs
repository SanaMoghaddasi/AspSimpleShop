using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspSimpleStore.shopUI.Migrations
{
    public partial class init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "Description", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "Mobile", "perfect phone", "Realme Neo8", 30000000 },
                    { 2, "Mobile", "not bad phone", "Honor Magic8 Pro Air", 60000000 },
                    { 3, "Mobile", "no rival", "ZTE nubia RedMagic 11 Air", 0 },
                    { 4, "Laptop", "foldable", "HP Chromebook 14a", 399000000 },
                    { 5, "Laptop", "custom cursor", "HP Elite c640 14\" FHD", 88000000 },
                    { 6, "Laptop", "combination of windows and android", "Lenovo Chrome 14M9610", 70000000 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
