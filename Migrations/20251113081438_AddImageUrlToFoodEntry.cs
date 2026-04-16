using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Calorietracker.Migrations
{
    /// <inheritdoc />
    public partial class AddImageUrlToFoodEntry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "FoodEntries",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "FoodEntries");
        }
    }
}
