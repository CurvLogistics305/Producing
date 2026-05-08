using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProducingAPI.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class ADDED_LEGACYPO_ORDERS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LegacyPO",
                table: "Orders",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LegacyPO",
                table: "Orders");
        }
    }
}
