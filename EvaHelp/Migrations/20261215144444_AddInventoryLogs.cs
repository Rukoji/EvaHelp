using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EvaHelp.Migrations;

/// <inheritdoc />
public partial class _20261215144444_AddInventoryLogs : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "InventoryLogs",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FoodItemId = table.Column<int>(type: "int", nullable: false),
                ItemName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Changes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PerformedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                TimestampUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InventoryLogs", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "InventoryLogs");
    }
}
