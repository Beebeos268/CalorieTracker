using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Calorietracker.Migrations
{
    /// <inheritdoc />
    public partial class AddSoLuongKhauPhanToFoodEntry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SoLuongKhauPhan",
                table: "FoodEntries",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SoLuongKhauPhan",
                table: "FoodEntries");
        }
    }
}
