using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EvaHelp.Migrations;

/// <inheritdoc />
public partial class _20261214142709_AddFoodItemsTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "FoodItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ItemName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                Unit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                StorageLocation = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FoodItems", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "FoodItems");
    }
}
