using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProducingAPI.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class CHANGED_USERS_CommissionRate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CommissionRate",
                table: "Users",
                type: "decimal(5,4)",
                precision: 5,
                scale: 4,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CommissionRate",
                table: "Users");
        }
    }
}
