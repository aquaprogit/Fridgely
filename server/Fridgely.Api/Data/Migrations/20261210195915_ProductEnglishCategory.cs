using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fridgely.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class ProductEnglishCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EnglishCategory",
                table: "Products",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EnglishCategory",
                table: "Products");
        }
    }
}
