using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fridgely.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class ItemUsesAndNutrition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "DetailsFetchedAt",
                table: "Products",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NutriScore",
                table: "Products",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Nutrition",
                table: "Products",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PackageAmount",
                table: "Products",
                type: "numeric(10,3)",
                precision: 10,
                scale: 3,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PackageUnit",
                table: "Products",
                type: "character varying(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "InventoryItems",
                type: "numeric(7,3)",
                precision: 7,
                scale: 3,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<string>(
                name: "RemovalReason",
                table: "InventoryItems",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ItemUses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(7,3)", precision: 7, scale: 3, nullable: false),
                    FinishedItem = table.Column<bool>(type: "boolean", nullable: false),
                    UsedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UndoneAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemUses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemUses_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemUses_InventoryItems_ItemId",
                        column: x => x.ItemId,
                        principalTable: "InventoryItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItemUses_ItemId",
                table: "ItemUses",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemUses_UserId",
                table: "ItemUses",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItemUses");

            migrationBuilder.DropColumn(
                name: "DetailsFetchedAt",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "NutriScore",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Nutrition",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PackageAmount",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PackageUnit",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "RemovalReason",
                table: "InventoryItems");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "InventoryItems",
                type: "integer",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(7,3)",
                oldPrecision: 7,
                oldScale: 3);
        }
    }
}
