using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProducingAPI.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class ADDED_ORDER_AUDIT : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OrderAuditLogs",
                columns: table => new
                {
                    OrderAuditLogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    EventType = table.Column<int>(type: "int", nullable: false),
                    EntityLabel = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EntityId = table.Column<int>(type: "int", nullable: true),
                    FieldName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    OldValue = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    NewValue = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderAuditLogs", x => x.OrderAuditLogId);
                    table.ForeignKey(
                        name: "FK_OrderAuditLogs_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderAuditLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderPhytoCertificates",
                columns: table => new
                {
                    OrderPhytoCertificateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    InspectionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InspectionTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransportMethod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LoadingPort = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountryOfDest = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PortOfEntry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InspectionCo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CommentsAndCustomDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Origin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fda = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExportCarrier = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FlightNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IrsNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PortOfEntryCustoms = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Customs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderPhytoCertificates", x => x.OrderPhytoCertificateId);
                    table.ForeignKey(
                        name: "FK_OrderPhytoCertificates_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderPhytoCertificates_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderPhytoCertificates_Users_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderAuditLogs_OrderId",
                table: "OrderAuditLogs",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderAuditLogs_UserId",
                table: "OrderAuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderPhytoCertificates_CreatedById",
                table: "OrderPhytoCertificates",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_OrderPhytoCertificates_OrderId",
                table: "OrderPhytoCertificates",
                column: "OrderId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderPhytoCertificates_UpdatedById",
                table: "OrderPhytoCertificates",
                column: "UpdatedById");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderAuditLogs");

            migrationBuilder.DropTable(
                name: "OrderPhytoCertificates");
        }
    }
}
