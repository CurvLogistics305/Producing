using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProducingAPI.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class RESTORE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccountDetails",
                columns: table => new
                {
                    AccountDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    McNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DotNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    IsShareable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountDetails", x => x.AccountDetailId);
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    AppointmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConfirmationNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TimeZone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasTime = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.AppointmentId);
                });

            migrationBuilder.CreateTable(
                name: "Attributes",
                columns: table => new
                {
                    AttributeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Value = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attributes", x => x.AttributeId);
                });

            migrationBuilder.CreateTable(
                name: "CarrierAuthorities",
                columns: table => new
                {
                    AuthorityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CommonAuthority = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ContractAuthority = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarrierAuthorities", x => x.AuthorityId);
                });

            migrationBuilder.CreateTable(
                name: "CarrierStatuses",
                columns: table => new
                {
                    CarrierStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusName = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarrierStatuses", x => x.CarrierStatusId);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "ChatRooms",
                columns: table => new
                {
                    ChatRoomId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoomName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsGroup = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatRooms", x => x.ChatRoomId);
                });

            migrationBuilder.CreateTable(
                name: "CommissionUsers",
                columns: table => new
                {
                    CommissionUserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommissionUsers", x => x.CommissionUserId);
                });

            migrationBuilder.CreateTable(
                name: "Costs",
                columns: table => new
                {
                    CostId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SubTotal = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Billable = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Costs", x => x.CostId);
                });

            migrationBuilder.CreateTable(
                name: "Counters",
                columns: table => new
                {
                    CounterId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrentValue = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Counters", x => x.CounterId);
                });

            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    CountryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneCode = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.CountryId);
                });

            migrationBuilder.CreateTable(
                name: "Currencies",
                columns: table => new
                {
                    CurrencyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Currencies", x => x.CurrencyId);
                });

            migrationBuilder.CreateTable(
                name: "CustomerCreditStatuses",
                columns: table => new
                {
                    CustomerCreditStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerCreditStatuses", x => x.CustomerCreditStatusId);
                });

            migrationBuilder.CreateTable(
                name: "CustomerRoles",
                columns: table => new
                {
                    CustomerRoleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerRoles", x => x.CustomerRoleId);
                });

            migrationBuilder.CreateTable(
                name: "CustomerStatuses",
                columns: table => new
                {
                    CustomerStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusName = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerStatuses", x => x.CustomerStatusId);
                });

            migrationBuilder.CreateTable(
                name: "Dimensions",
                columns: table => new
                {
                    DimensionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Length = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Width = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Height = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dimensions", x => x.DimensionId);
                });

            migrationBuilder.CreateTable(
                name: "Directions",
                columns: table => new
                {
                    DirectionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Directions", x => x.DirectionId);
                });

            migrationBuilder.CreateTable(
                name: "DocTypes",
                columns: table => new
                {
                    DocTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocTypes", x => x.DocTypeId);
                });

            migrationBuilder.CreateTable(
                name: "ExpectedDwellTimes",
                columns: table => new
                {
                    ExpectedDwellTimeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Value = table.Column<int>(type: "int", nullable: false),
                    Units = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpectedDwellTimes", x => x.ExpectedDwellTimeId);
                });

            migrationBuilder.CreateTable(
                name: "FactorStatuses",
                columns: table => new
                {
                    FactorStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FactorStatuses", x => x.FactorStatusId);
                });

            migrationBuilder.CreateTable(
                name: "Fields",
                columns: table => new
                {
                    FieldId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Scope = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Shareable = table.Column<bool>(type: "bit", nullable: false),
                    Filterable = table.Column<bool>(type: "bit", nullable: false),
                    IsMultiUse = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fields", x => x.FieldId);
                });

            migrationBuilder.CreateTable(
                name: "FragmentDistances",
                columns: table => new
                {
                    FragmentDistanceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Value = table.Column<int>(type: "int", nullable: false),
                    Units = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FragmentDistances", x => x.FragmentDistanceId);
                });

            migrationBuilder.CreateTable(
                name: "FreightClasses",
                columns: table => new
                {
                    FreightClassId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FreightClasses", x => x.FreightClassId);
                });

            migrationBuilder.CreateTable(
                name: "GPS",
                columns: table => new
                {
                    GpsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Lon = table.Column<double>(type: "float", nullable: false),
                    Lat = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GPS", x => x.GpsId);
                });

            migrationBuilder.CreateTable(
                name: "HoldCodes",
                columns: table => new
                {
                    HoldCodeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoldCodes", x => x.HoldCodeId);
                });

            migrationBuilder.CreateTable(
                name: "Invations",
                columns: table => new
                {
                    InvitationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SentTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invations", x => x.InvitationId);
                });

            migrationBuilder.CreateTable(
                name: "Lanes",
                columns: table => new
                {
                    LaneId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Start = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    End = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lanes", x => x.LaneId);
                });

            migrationBuilder.CreateTable(
                name: "LastFreeDays",
                columns: table => new
                {
                    LastFreeDayId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TimeZone = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    HasTime = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LastFreeDays", x => x.LastFreeDayId);
                });

            migrationBuilder.CreateTable(
                name: "LayoverTimes",
                columns: table => new
                {
                    LayoverTimeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Value = table.Column<int>(type: "int", nullable: false),
                    Units = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LayoverTimes", x => x.LayoverTimeId);
                });

            migrationBuilder.CreateTable(
                name: "Licenses",
                columns: table => new
                {
                    LicenseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Number = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Country = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    State = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Licenses", x => x.LicenseId);
                });

            migrationBuilder.CreateTable(
                name: "Margins",
                columns: table => new
                {
                    MarginId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TotalReceivableAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPayableAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Margins", x => x.MarginId);
                });

            migrationBuilder.CreateTable(
                name: "MonetaryValues",
                columns: table => new
                {
                    MonetaryValueId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Value = table.Column<double>(type: "float", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonetaryValues", x => x.MonetaryValueId);
                });

            migrationBuilder.CreateTable(
                name: "MovementStatuses",
                columns: table => new
                {
                    MovementStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovementStatuses", x => x.MovementStatusId);
                });

            migrationBuilder.CreateTable(
                name: "OrderStatuses",
                columns: table => new
                {
                    OrderStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderStatuses", x => x.OrderStatusId);
                });

            migrationBuilder.CreateTable(
                name: "OrderTypes",
                columns: table => new
                {
                    OrderTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderTypes", x => x.OrderTypeId);
                });

            migrationBuilder.CreateTable(
                name: "OwnerRequests",
                columns: table => new
                {
                    OwnerRequestId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OwnerRequests", x => x.OwnerRequestId);
                });

            migrationBuilder.CreateTable(
                name: "PackageValues",
                columns: table => new
                {
                    PackageValueId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Amount = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageValues", x => x.PackageValueId);
                });

            migrationBuilder.CreateTable(
                name: "PackageVolumes",
                columns: table => new
                {
                    PackageVolumeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<double>(type: "float", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageVolumes", x => x.PackageVolumeId);
                });

            migrationBuilder.CreateTable(
                name: "PaymentStatuses",
                columns: table => new
                {
                    PaymentStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentStatuses", x => x.PaymentStatusId);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    PermissionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.PermissionId);
                });

            migrationBuilder.CreateTable(
                name: "ProductStatuses",
                columns: table => new
                {
                    ProductStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductStatuses", x => x.ProductStatusId);
                });

            migrationBuilder.CreateTable(
                name: "QtyUnits",
                columns: table => new
                {
                    QtyUnitId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QtyUnits", x => x.QtyUnitId);
                });

            migrationBuilder.CreateTable(
                name: "RateRanges",
                columns: table => new
                {
                    RateRangeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Min = table.Column<int>(type: "int", nullable: false),
                    Max = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RateRanges", x => x.RateRangeId);
                });

            migrationBuilder.CreateTable(
                name: "Reasons",
                columns: table => new
                {
                    ReasonId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EdiCode = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reasons", x => x.ReasonId);
                });

            migrationBuilder.CreateTable(
                name: "ReceiverQuotes",
                columns: table => new
                {
                    ReceiverQuoteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceiverQuotes", x => x.ReceiverQuoteId);
                });

            migrationBuilder.CreateTable(
                name: "Rejections",
                columns: table => new
                {
                    RejectionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rejections", x => x.RejectionId);
                });

            migrationBuilder.CreateTable(
                name: "RouteSteps",
                columns: table => new
                {
                    RouteStepId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountGeoWayPoints = table.Column<int>(type: "int", nullable: false),
                    VisitedGeoWayPoints = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    StepsPolyline = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RouteSteps", x => x.RouteStepId);
                });

            migrationBuilder.CreateTable(
                name: "RoutingStatus",
                columns: table => new
                {
                    RoutingStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoutingStatus", x => x.RoutingStatusId);
                });

            migrationBuilder.CreateTable(
                name: "ShelfLives",
                columns: table => new
                {
                    ShelfLifeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Value = table.Column<int>(type: "int", nullable: false),
                    ShelfLifeType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShelfLives", x => x.ShelfLifeId);
                });

            migrationBuilder.CreateTable(
                name: "ShipmentEndDates",
                columns: table => new
                {
                    ShipmentEndDateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Flex = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TimeZone = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShipmentEndDates", x => x.ShipmentEndDateId);
                });

            migrationBuilder.CreateTable(
                name: "ShipmentLocationTrackings",
                columns: table => new
                {
                    ShipmentLocationTrackingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProviderName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    TrackingIdentifierType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TrackingIdentifierValue = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Speed = table.Column<int>(type: "int", nullable: false),
                    SpeedUOM = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Odometer = table.Column<int>(type: "int", nullable: false),
                    OdometerUOM = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Temperature = table.Column<int>(type: "int", nullable: false),
                    TemperatureUOM = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    PingDateTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShipmentLocationTrackings", x => x.ShipmentLocationTrackingId);
                });

            migrationBuilder.CreateTable(
                name: "SpecialConditions",
                columns: table => new
                {
                    SpecialConditionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsHazmat = table.Column<bool>(type: "bit", nullable: false),
                    IsOdorSensitive = table.Column<bool>(type: "bit", nullable: false),
                    IsPerishable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpecialConditions", x => x.SpecialConditionId);
                });

            migrationBuilder.CreateTable(
                name: "SteamShipLines",
                columns: table => new
                {
                    SteamShipLineId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Scac = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SteamShipLines", x => x.SteamShipLineId);
                });

            migrationBuilder.CreateTable(
                name: "StopLevelFragmentDistances",
                columns: table => new
                {
                    StopLevelFragmentDistanceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Value = table.Column<int>(type: "int", nullable: false),
                    Units = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StopLevelFragmentDistances", x => x.StopLevelFragmentDistanceId);
                });

            migrationBuilder.CreateTable(
                name: "TemperatureStatuses",
                columns: table => new
                {
                    TemperatureStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TemperatureStatuses", x => x.TemperatureStatusId);
                });

            migrationBuilder.CreateTable(
                name: "Thresholds",
                columns: table => new
                {
                    ThresholdId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Thresholds", x => x.ThresholdId);
                });

            migrationBuilder.CreateTable(
                name: "TotalSegmentValues",
                columns: table => new
                {
                    TotalSegmentValueId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sync = table.Column<bool>(type: "bit", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Value = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TotalSegmentValues", x => x.TotalSegmentValueId);
                });

            migrationBuilder.CreateTable(
                name: "Traceabilities",
                columns: table => new
                {
                    TraceabilityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BaseIdName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AltBaseIdName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SecondaryIdName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AltSecondaryIdName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TertiaryIdName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AltTertiaryIdName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Traceabilities", x => x.TraceabilityId);
                });

            migrationBuilder.CreateTable(
                name: "Units",
                columns: table => new
                {
                    UnitId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Units", x => x.UnitId);
                });

            migrationBuilder.CreateTable(
                name: "UserConnections",
                columns: table => new
                {
                    ConnectionId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserConnections", x => x.ConnectionId);
                });

            migrationBuilder.CreateTable(
                name: "Withdrawals",
                columns: table => new
                {
                    WithdrawalId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Withdrawals", x => x.WithdrawalId);
                });

            migrationBuilder.CreateTable(
                name: "Accounts",
                columns: table => new
                {
                    AccountId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AccountDetailId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accounts", x => x.AccountId);
                    table.ForeignKey(
                        name: "FK_Accounts_AccountDetails_AccountDetailId",
                        column: x => x.AccountDetailId,
                        principalTable: "AccountDetails",
                        principalColumn: "AccountDetailId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OriginalAppointmentDates",
                columns: table => new
                {
                    OriginalAppointmentDateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchedulingType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AppointmentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OriginalAppointmentDates", x => x.OriginalAppointmentDateId);
                    table.ForeignKey(
                        name: "FK_OriginalAppointmentDates_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "AppointmentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PlannedDates",
                columns: table => new
                {
                    PlannedDateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchedulingType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AppointmentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlannedDates", x => x.PlannedDateId);
                    table.ForeignKey(
                        name: "FK_PlannedDates_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "AppointmentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Values",
                columns: table => new
                {
                    ValueId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CurrencyId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Values", x => x.ValueId);
                    table.ForeignKey(
                        name: "FK_Values_Currencies_CurrencyId",
                        column: x => x.CurrencyId,
                        principalTable: "Currencies",
                        principalColumn: "CurrencyId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LastEtaDetails",
                columns: table => new
                {
                    LastEtaDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GpsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LastEtaDetails", x => x.LastEtaDetailId);
                    table.ForeignKey(
                        name: "FK_LastEtaDetails_GPS_GpsId",
                        column: x => x.GpsId,
                        principalTable: "GPS",
                        principalColumn: "GpsId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VINs",
                columns: table => new
                {
                    VINId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VinNumber = table.Column<string>(type: "nvarchar(17)", maxLength: 17, nullable: false),
                    Make = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    MonetaryValueId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VINs", x => x.VINId);
                    table.ForeignKey(
                        name: "FK_VINs_MonetaryValues_MonetaryValueId",
                        column: x => x.MonetaryValueId,
                        principalTable: "MonetaryValues",
                        principalColumn: "MonetaryValueId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RateRangesTypes",
                columns: table => new
                {
                    RateRangeTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RateRangeValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RateRangeId = table.Column<int>(type: "int", nullable: false),
                    RateRangeId2 = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RateRangesTypes", x => x.RateRangeTypeId);
                    table.ForeignKey(
                        name: "FK_RateRangesTypes_RateRanges_RateRangeId",
                        column: x => x.RateRangeId,
                        principalTable: "RateRanges",
                        principalColumn: "RateRangeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CostLineItems",
                columns: table => new
                {
                    CostLineItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RateQualifier = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Billable = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CostId = table.Column<int>(type: "int", nullable: false),
                    OwnerRequestId = table.Column<int>(type: "int", nullable: true),
                    ReceiverQuoteId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CostLineItems", x => x.CostLineItemId);
                    table.ForeignKey(
                        name: "FK_CostLineItems_Costs_CostId",
                        column: x => x.CostId,
                        principalTable: "Costs",
                        principalColumn: "CostId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CostLineItems_OwnerRequests_OwnerRequestId",
                        column: x => x.OwnerRequestId,
                        principalTable: "OwnerRequests",
                        principalColumn: "OwnerRequestId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CostLineItems_ReceiverQuotes_ReceiverQuoteId",
                        column: x => x.ReceiverQuoteId,
                        principalTable: "ReceiverQuotes",
                        principalColumn: "ReceiverQuoteId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RejectionReasons",
                columns: table => new
                {
                    RejectionReasonId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    RejectionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RejectionReasons", x => x.RejectionReasonId);
                    table.ForeignKey(
                        name: "FK_RejectionReasons_Rejections_RejectionId",
                        column: x => x.RejectionId,
                        principalTable: "Rejections",
                        principalColumn: "RejectionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Temperatures",
                columns: table => new
                {
                    TemperatureId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemperatureName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Temp = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Max = table.Column<double>(type: "float", nullable: false),
                    Min = table.Column<double>(type: "float", nullable: false),
                    TemperatureStatusId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Temperatures", x => x.TemperatureId);
                    table.ForeignKey(
                        name: "FK_Temperatures_TemperatureStatuses_TemperatureStatusId",
                        column: x => x.TemperatureStatusId,
                        principalTable: "TemperatureStatuses",
                        principalColumn: "TemperatureStatusId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LateThresholds",
                columns: table => new
                {
                    LateThresholdId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApproachingThresholdId = table.Column<int>(type: "int", nullable: false),
                    RunningThresholdId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LateThresholds", x => x.LateThresholdId);
                    table.ForeignKey(
                        name: "FK_LateThresholds_Thresholds_ApproachingThresholdId",
                        column: x => x.ApproachingThresholdId,
                        principalTable: "Thresholds",
                        principalColumn: "ThresholdId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LateThresholds_Thresholds_RunningThresholdId",
                        column: x => x.RunningThresholdId,
                        principalTable: "Thresholds",
                        principalColumn: "ThresholdId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Volumes",
                columns: table => new
                {
                    VolumeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Value = table.Column<int>(type: "int", nullable: false),
                    UnitId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Volumes", x => x.VolumeId);
                    table.ForeignKey(
                        name: "FK_Volumes_Units_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Units",
                        principalColumn: "UnitId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WithdrawalReason",
                columns: table => new
                {
                    WithdrawalReasonId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    WithdrawalId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WithdrawalReason", x => x.WithdrawalReasonId);
                    table.ForeignKey(
                        name: "FK_WithdrawalReason_Withdrawals_WithdrawalId",
                        column: x => x.WithdrawalId,
                        principalTable: "Withdrawals",
                        principalColumn: "WithdrawalId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Measurements",
                columns: table => new
                {
                    MeasurementId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VINId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<double>(type: "float", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Measurements", x => x.MeasurementId);
                    table.ForeignKey(
                        name: "FK_Measurements_VINs_VINId",
                        column: x => x.VINId,
                        principalTable: "VINs",
                        principalColumn: "VINId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleInfos",
                columns: table => new
                {
                    VehicleInfoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Make = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Model = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Size = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Class = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Color = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Weight = table.Column<int>(type: "int", nullable: false),
                    VINId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleInfos", x => x.VehicleInfoId);
                    table.ForeignKey(
                        name: "FK_VehicleInfos_VINs_VINId",
                        column: x => x.VINId,
                        principalTable: "VINs",
                        principalColumn: "VINId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Packages",
                columns: table => new
                {
                    PackageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Height = table.Column<double>(type: "float", nullable: false),
                    Width = table.Column<double>(type: "float", nullable: false),
                    Length = table.Column<double>(type: "float", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PackageUnit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    Ti = table.Column<int>(type: "int", nullable: false),
                    High = table.Column<int>(type: "int", nullable: false),
                    IsBaseUnit = table.Column<bool>(type: "bit", nullable: false),
                    IsStackable = table.Column<bool>(type: "bit", nullable: false),
                    MaxStackCount = table.Column<int>(type: "int", nullable: false),
                    Nmfc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NmfcSub = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FreightClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PackageValueId = table.Column<int>(type: "int", nullable: false),
                    TemperatureId = table.Column<int>(type: "int", nullable: false),
                    PackageVolumeId = table.Column<int>(type: "int", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Packages", x => x.PackageId);
                    table.ForeignKey(
                        name: "FK_Packages_PackageValues_PackageValueId",
                        column: x => x.PackageValueId,
                        principalTable: "PackageValues",
                        principalColumn: "PackageValueId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Packages_PackageVolumes_PackageVolumeId",
                        column: x => x.PackageVolumeId,
                        principalTable: "PackageVolumes",
                        principalColumn: "PackageVolumeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Packages_Temperatures_TemperatureId",
                        column: x => x.TemperatureId,
                        principalTable: "Temperatures",
                        principalColumn: "TemperatureId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Addresses",
                columns: table => new
                {
                    AddressId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Line1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Line2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Zip = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Lon = table.Column<double>(type: "float", nullable: true),
                    Lat = table.Column<double>(type: "float", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    ContactInfoId = table.Column<int>(type: "int", nullable: true),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    CarrierId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FactorId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Addresses", x => x.AddressId);
                    table.ForeignKey(
                        name: "FK_Addresses_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "CountryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Origins",
                columns: table => new
                {
                    OriginId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TimeZone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AddressId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Origins", x => x.OriginId);
                    table.ForeignKey(
                        name: "FK_Origins_Addresses_AddressId",
                        column: x => x.AddressId,
                        principalTable: "Addresses",
                        principalColumn: "AddressId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Trackings",
                columns: table => new
                {
                    TrackingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Source = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Frequency = table.Column<int>(type: "int", nullable: false),
                    IsTracking = table.Column<bool>(type: "bit", nullable: false),
                    IsTrackable = table.Column<bool>(type: "bit", nullable: false),
                    DeltaDistance = table.Column<double>(type: "float", nullable: false),
                    DeltaTime = table.Column<double>(type: "float", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeviceCreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AddressId = table.Column<int>(type: "int", nullable: false),
                    RouteStepId = table.Column<int>(type: "int", nullable: false),
                    LastEtaDetailId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trackings", x => x.TrackingId);
                    table.ForeignKey(
                        name: "FK_Trackings_Addresses_AddressId",
                        column: x => x.AddressId,
                        principalTable: "Addresses",
                        principalColumn: "AddressId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Trackings_LastEtaDetails_LastEtaDetailId",
                        column: x => x.LastEtaDetailId,
                        principalTable: "LastEtaDetails",
                        principalColumn: "LastEtaDetailId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Trackings_RouteSteps_RouteStepId",
                        column: x => x.RouteStepId,
                        principalTable: "RouteSteps",
                        principalColumn: "RouteStepId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AllowedCurrencies",
                columns: table => new
                {
                    AllowedCurrencyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DefaultCurrency = table.Column<bool>(type: "bit", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CarrierId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AllowedCurrencies", x => x.AllowedCurrencyId);
                });

            migrationBuilder.CreateTable(
                name: "AppFiles",
                columns: table => new
                {
                    FileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Size = table.Column<long>(type: "bigint", nullable: false),
                    UploadedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DocumentId = table.Column<int>(type: "int", nullable: true),
                    MessageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppFiles", x => x.FileId);
                });

            migrationBuilder.CreateTable(
                name: "AppointmentAttribute",
                columns: table => new
                {
                    AppointmentAttributeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EquipmentId = table.Column<int>(type: "int", nullable: false),
                    CarrierId = table.Column<int>(type: "int", nullable: false),
                    DirectionId = table.Column<int>(type: "int", nullable: false),
                    TypeInfo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ServiceType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TrailerType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppointmentAttribute", x => x.AppointmentAttributeId);
                    table.ForeignKey(
                        name: "FK_AppointmentAttribute_Directions_DirectionId",
                        column: x => x.DirectionId,
                        principalTable: "Directions",
                        principalColumn: "DirectionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AppointmentServices",
                columns: table => new
                {
                    AppointmentServiceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppointmentAttributeId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppointmentServices", x => x.AppointmentServiceId);
                    table.ForeignKey(
                        name: "FK_AppointmentServices_AppointmentAttribute_AppointmentAttributeId",
                        column: x => x.AppointmentAttributeId,
                        principalTable: "AppointmentAttribute",
                        principalColumn: "AppointmentAttributeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AppointmentRanges",
                columns: table => new
                {
                    AppointmentRangeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FromShipmentDateId = table.Column<int>(type: "int", nullable: false),
                    ToShipmentDateId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppointmentRanges", x => x.AppointmentRangeId);
                });

            migrationBuilder.CreateTable(
                name: "PlannedAppointmentDates",
                columns: table => new
                {
                    PlannedAppointmentDateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchedulingType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AppointmentRangeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlannedAppointmentDates", x => x.PlannedAppointmentDateId);
                    table.ForeignKey(
                        name: "FK_PlannedAppointmentDates_AppointmentRanges_AppointmentRangeId",
                        column: x => x.AppointmentRangeId,
                        principalTable: "AppointmentRanges",
                        principalColumn: "AppointmentRangeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Assets",
                columns: table => new
                {
                    AssetId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CustomId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VIN = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AssetNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ShipmentId = table.Column<int>(type: "int", nullable: false),
                    AssetTypeId = table.Column<int>(type: "int", nullable: false),
                    AssetType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LicenseId = table.Column<int>(type: "int", nullable: false),
                    EquipmentId = table.Column<int>(type: "int", nullable: false),
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    AvailabilityStatus = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MovementStatusId = table.Column<int>(type: "int", nullable: false),
                    Ownership = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VehicleInfoId = table.Column<int>(type: "int", nullable: false),
                    Provider = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TrackingId = table.Column<int>(type: "int", nullable: false),
                    Mode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MMSI = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IMO = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VesselName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MBL = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ContainerNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assets", x => x.AssetId);
                    table.ForeignKey(
                        name: "FK_Assets_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "AccountId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Assets_Licenses_LicenseId",
                        column: x => x.LicenseId,
                        principalTable: "Licenses",
                        principalColumn: "LicenseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Assets_MovementStatuses_MovementStatusId",
                        column: x => x.MovementStatusId,
                        principalTable: "MovementStatuses",
                        principalColumn: "MovementStatusId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Assets_Trackings_TrackingId",
                        column: x => x.TrackingId,
                        principalTable: "Trackings",
                        principalColumn: "TrackingId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Assets_VehicleInfos_VehicleInfoId",
                        column: x => x.VehicleInfoId,
                        principalTable: "VehicleInfos",
                        principalColumn: "VehicleInfoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Devices",
                columns: table => new
                {
                    DeviceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    AssetId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Devices", x => x.DeviceId);
                    table.ForeignKey(
                        name: "FK_Devices_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "AssetId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Billings",
                columns: table => new
                {
                    BillingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FaxNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ToName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreditLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ThirdParty = table.Column<bool>(type: "bit", nullable: false),
                    CareOf = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PaymentTermId = table.Column<int>(type: "int", nullable: false),
                    BillingAddressId = table.Column<int>(type: "int", nullable: false),
                    BillingEmailId = table.Column<int>(type: "int", nullable: false),
                    BillingPhoneId = table.Column<int>(type: "int", nullable: false),
                    Instructions = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CustomerPaysUnloading = table.Column<bool>(type: "bit", nullable: false),
                    BillingContactId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    AddressId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Billings", x => x.BillingId);
                    table.ForeignKey(
                        name: "FK_Billings_Addresses_AddressId",
                        column: x => x.AddressId,
                        principalTable: "Addresses",
                        principalColumn: "AddressId");
                    table.ForeignKey(
                        name: "FK_Billings_Addresses_BillingAddressId",
                        column: x => x.BillingAddressId,
                        principalTable: "Addresses",
                        principalColumn: "AddressId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BusinessClaims",
                columns: table => new
                {
                    ClaimId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClaimName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FaxNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ContactInfoId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessClaims", x => x.ClaimId);
                });

            migrationBuilder.CreateTable(
                name: "CarrierContacts",
                columns: table => new
                {
                    CarrierContactId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CarrierId = table.Column<int>(type: "int", nullable: false),
                    ContactInfoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarrierContacts", x => x.CarrierContactId);
                });

            migrationBuilder.CreateTable(
                name: "CarrierModes",
                columns: table => new
                {
                    ModeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModeCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    CarrierId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarrierModes", x => x.ModeId);
                });

            migrationBuilder.CreateTable(
                name: "Carriers",
                columns: table => new
                {
                    CarrierId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CarrierStatusId = table.Column<int>(type: "int", nullable: true),
                    FederalEIN = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Arb = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    McNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DotNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    VatNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimId = table.Column<int>(type: "int", nullable: true),
                    BillingId = table.Column<int>(type: "int", nullable: true),
                    ParentAccountId = table.Column<int>(type: "int", nullable: true),
                    AuthorityId = table.Column<int>(type: "int", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoutingSequenceId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carriers", x => x.CarrierId);
                    table.ForeignKey(
                        name: "FK_Carriers_Accounts_ParentAccountId",
                        column: x => x.ParentAccountId,
                        principalTable: "Accounts",
                        principalColumn: "AccountId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Carriers_Billings_BillingId",
                        column: x => x.BillingId,
                        principalTable: "Billings",
                        principalColumn: "BillingId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Carriers_BusinessClaims_ClaimId",
                        column: x => x.ClaimId,
                        principalTable: "BusinessClaims",
                        principalColumn: "ClaimId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Carriers_CarrierAuthorities_AuthorityId",
                        column: x => x.AuthorityId,
                        principalTable: "CarrierAuthorities",
                        principalColumn: "AuthorityId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Carriers_CarrierStatuses_CarrierStatusId",
                        column: x => x.CarrierStatusId,
                        principalTable: "CarrierStatuses",
                        principalColumn: "CarrierStatusId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CarrierServices",
                columns: table => new
                {
                    ServiceId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ServiceCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    CarrierId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarrierServices", x => x.ServiceId);
                    table.ForeignKey(
                        name: "FK_CarrierServices_Carriers_CarrierId",
                        column: x => x.CarrierId,
                        principalTable: "Carriers",
                        principalColumn: "CarrierId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Insurances",
                columns: table => new
                {
                    InsuranceId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    InsuranceType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Amount = table.Column<int>(type: "int", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Provider = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Producer = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PolicyNo = table.Column<int>(type: "int", nullable: false),
                    State = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RefCoverage = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    CarrierId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Insurances", x => x.InsuranceId);
                    table.ForeignKey(
                        name: "FK_Insurances_Carriers_CarrierId",
                        column: x => x.CarrierId,
                        principalTable: "Carriers",
                        principalColumn: "CarrierId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SCACs",
                columns: table => new
                {
                    ScacId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ScacCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CarrierId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SCACs", x => x.ScacId);
                    table.ForeignKey(
                        name: "FK_SCACs_Carriers_CarrierId",
                        column: x => x.CarrierId,
                        principalTable: "Carriers",
                        principalColumn: "CarrierId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChatRoomUsers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChatRoomId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatRoomUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatRoomUsers_ChatRooms_ChatRoomId",
                        column: x => x.ChatRoomId,
                        principalTable: "ChatRooms",
                        principalColumn: "ChatRoomId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    CommentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IsPrivate = table.Column<bool>(type: "bit", nullable: false),
                    Posted = table.Column<DateTime>(type: "datetime", nullable: false),
                    Edited = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.CommentId);
                });

            migrationBuilder.CreateTable(
                name: "Commissions",
                columns: table => new
                {
                    CommissionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CommissionUserId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CommissionValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Commissions", x => x.CommissionId);
                    table.ForeignKey(
                        name: "FK_Commissions_CommissionUsers_CommissionUserId",
                        column: x => x.CommissionUserId,
                        principalTable: "CommissionUsers",
                        principalColumn: "CommissionUserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContactInfos",
                columns: table => new
                {
                    ContactInfoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NickName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "date", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactInfos", x => x.ContactInfoId);
                });

            migrationBuilder.CreateTable(
                name: "ContactOwner",
                columns: table => new
                {
                    ContactOwnerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactInfoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactOwner", x => x.ContactOwnerId);
                    table.ForeignKey(
                        name: "FK_ContactOwner_ContactInfos_ContactInfoId",
                        column: x => x.ContactInfoId,
                        principalTable: "ContactInfos",
                        principalColumn: "ContactInfoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Drivers",
                columns: table => new
                {
                    DriverId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContactInfoId = table.Column<int>(type: "int", nullable: false),
                    SendInvite = table.Column<bool>(type: "bit", nullable: false),
                    TrackingMethod = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SegmentId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DriverAssignmentStatus = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DriverAssignmentId = table.Column<int>(type: "int", nullable: false),
                    InvitationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Drivers", x => x.DriverId);
                    table.ForeignKey(
                        name: "FK_Drivers_ContactInfos_ContactInfoId",
                        column: x => x.ContactInfoId,
                        principalTable: "ContactInfos",
                        principalColumn: "ContactInfoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Drivers_Invations_InvitationId",
                        column: x => x.InvitationId,
                        principalTable: "Invations",
                        principalColumn: "InvitationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OfferContacts",
                columns: table => new
                {
                    OfferContactId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ContactInfoId = table.Column<int>(type: "int", nullable: false),
                    AccountDetailId = table.Column<int>(type: "int", nullable: true),
                    CarrierId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferContacts", x => x.OfferContactId);
                    table.ForeignKey(
                        name: "FK_OfferContacts_AccountDetails_AccountDetailId",
                        column: x => x.AccountDetailId,
                        principalTable: "AccountDetails",
                        principalColumn: "AccountDetailId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OfferContacts_Carriers_CarrierId",
                        column: x => x.CarrierId,
                        principalTable: "Carriers",
                        principalColumn: "CarrierId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OfferContacts_ContactInfos_ContactInfoId",
                        column: x => x.ContactInfoId,
                        principalTable: "ContactInfos",
                        principalColumn: "ContactInfoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AvatarUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Roles = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactInfoId = table.Column<int>(type: "int", nullable: true),
                    EnableNotifications = table.Column<bool>(type: "bit", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DeactivatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AppointmentAttributeId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_Users_AppointmentAttribute_AppointmentAttributeId",
                        column: x => x.AppointmentAttributeId,
                        principalTable: "AppointmentAttribute",
                        principalColumn: "AppointmentAttributeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Users_ContactInfos_ContactInfoId",
                        column: x => x.ContactInfoId,
                        principalTable: "ContactInfos",
                        principalColumn: "ContactInfoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Users_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Users_Users_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Vendors",
                columns: table => new
                {
                    VendorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactInfoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vendors", x => x.VendorId);
                    table.ForeignKey(
                        name: "FK_Vendors_ContactInfos_ContactInfoId",
                        column: x => x.ContactInfoId,
                        principalTable: "ContactInfos",
                        principalColumn: "ContactInfoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaxId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Balance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CustomerStatusId = table.Column<int>(type: "int", nullable: false),
                    PaysUnloading = table.Column<bool>(type: "bit", nullable: false),
                    AutoInvoice = table.Column<bool>(type: "bit", nullable: false),
                    InvoiceWithoutDocument = table.Column<bool>(type: "bit", nullable: false),
                    ExtraInformation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ParentAccountId = table.Column<int>(type: "int", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                    table.ForeignKey(
                        name: "FK_Customers_Accounts_ParentAccountId",
                        column: x => x.ParentAccountId,
                        principalTable: "Accounts",
                        principalColumn: "AccountId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Customers_CustomerStatuses_CustomerStatusId",
                        column: x => x.CustomerStatusId,
                        principalTable: "CustomerStatuses",
                        principalColumn: "CustomerStatusId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Customers_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Customers_Users_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Documents",
                columns: table => new
                {
                    DocumentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocTypeId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documents", x => x.DocumentId);
                    table.ForeignKey(
                        name: "FK_Documents_DocTypes_DocTypeId",
                        column: x => x.DocTypeId,
                        principalTable: "DocTypes",
                        principalColumn: "DocTypeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Documents_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "DocumentTemplates",
                columns: table => new
                {
                    DocumentTemplateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TemplateCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    HtmlContent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CssContent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchemaJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentTemplates", x => x.DocumentTemplateId);
                    table.ForeignKey(
                        name: "FK_DocumentTemplates_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentTemplates_Users_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    MessageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChatRoomId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SenderId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MessageText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TimeStamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.MessageId);
                    table.ForeignKey(
                        name: "FK_Messages_ChatRooms_ChatRoomId",
                        column: x => x.ChatRoomId,
                        principalTable: "ChatRooms",
                        principalColumn: "ChatRoomId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Messages_Users_SenderId",
                        column: x => x.SenderId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notes",
                columns: table => new
                {
                    NoteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Content = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Posted = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Edited = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AppointmentAttributeId = table.Column<int>(type: "int", nullable: true),
                    AuthorId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notes", x => x.NoteId);
                    table.ForeignKey(
                        name: "FK_Notes_AppointmentAttribute_AppointmentAttributeId",
                        column: x => x.AppointmentAttributeId,
                        principalTable: "AppointmentAttribute",
                        principalColumn: "AppointmentAttributeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Notes_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reports",
                columns: table => new
                {
                    ReportId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DataSource = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DataSourceType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OutputType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reports", x => x.ReportId);
                    table.ForeignKey(
                        name: "FK_Reports_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reports_Users_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    TaskId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Completed = table.Column<bool>(type: "bit", nullable: false),
                    Overdue = table.Column<bool>(type: "bit", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssigneeId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.TaskId);
                    table.ForeignKey(
                        name: "FK_Tasks_Users_AssigneeId",
                        column: x => x.AssigneeId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tasks_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Transportations",
                columns: table => new
                {
                    TransportationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransportCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CarrierId = table.Column<int>(type: "int", nullable: true),
                    CarrierEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FreightUOM = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FreightCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    FreightPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    FreightBilling = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    VehicleNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrailerNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InvoiceNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccountingHold = table.Column<bool>(type: "bit", nullable: false),
                    HideCarrier = table.Column<bool>(type: "bit", nullable: false),
                    CarrierName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FreightMethod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecorderNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Temperature = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transportations", x => x.TransportationId);
                    table.ForeignKey(
                        name: "FK_Transportations_Carriers_CarrierId",
                        column: x => x.CarrierId,
                        principalTable: "Carriers",
                        principalColumn: "CarrierId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transportations_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transportations_Users_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CustomerContacts",
                columns: table => new
                {
                    CustomerContactId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    ContactInfoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerContacts", x => x.CustomerContactId);
                    table.ForeignKey(
                        name: "FK_CustomerContacts_ContactInfos_ContactInfoId",
                        column: x => x.ContactInfoId,
                        principalTable: "ContactInfos",
                        principalColumn: "ContactInfoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomerContacts_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CustomerCustomerRoles",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CustomerRoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerCustomerRoles", x => new { x.CustomerId, x.CustomerRoleId });
                    table.ForeignKey(
                        name: "FK_CustomerCustomerRoles_CustomerRoles_CustomerRoleId",
                        column: x => x.CustomerRoleId,
                        principalTable: "CustomerRoles",
                        principalColumn: "CustomerRoleId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CustomerCustomerRoles_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CustomerCreditApplications",
                columns: table => new
                {
                    CustomerCreditApplicationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerCreditStatusId = table.Column<int>(type: "int", nullable: true),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    DocumentId = table.Column<int>(type: "int", nullable: true),
                    ApplicationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BusinessAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FaxNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EIN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BusinessType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ParentCompany = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YearEstablished = table.Column<int>(type: "int", nullable: false),
                    TypeOfBusiness = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstimatedMonthlyPurchases = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreditAmountRequested = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AccountsPayableContact = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InvoiceEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwnerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Partner1Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Partner2Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    President = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VicePresident = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Controller = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    APSupervisor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BankName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BankAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BankCity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BankState = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BankPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BankContactPerson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BankAccountNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AgreedToTerms = table.Column<bool>(type: "bit", nullable: false),
                    AuthorizedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AuthorizedTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AuthorizedSignature = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AchEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AchContactName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AchContactPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AchContactFax = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AchAccountType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AchBankName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AchBankAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AchRoutingNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AchAccountNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerCreditApplications", x => x.CustomerCreditApplicationId);
                    table.ForeignKey(
                        name: "FK_CustomerCreditApplications_CustomerCreditStatuses_CustomerCreditStatusId",
                        column: x => x.CustomerCreditStatusId,
                        principalTable: "CustomerCreditStatuses",
                        principalColumn: "CustomerCreditStatusId");
                    table.ForeignKey(
                        name: "FK_CustomerCreditApplications_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomerCreditApplications_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "Documents",
                        principalColumn: "DocumentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomerCreditApplications_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomerCreditApplications_Users_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DocumentInstances",
                columns: table => new
                {
                    DocumentInstanceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentTemplateId = table.Column<int>(type: "int", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DataJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RenderedHtml = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OrderId = table.Column<int>(type: "int", nullable: true),
                    ShipmentId = table.Column<int>(type: "int", nullable: true),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    CustomerCreditApplicationId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, defaultValue: "Draft"),
                    Mode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    LastAccessedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentInstances", x => x.DocumentInstanceId);
                    table.ForeignKey(
                        name: "FK_DocumentInstances_AppFiles_FileId",
                        column: x => x.FileId,
                        principalTable: "AppFiles",
                        principalColumn: "FileId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentInstances_DocumentTemplates_DocumentTemplateId",
                        column: x => x.DocumentTemplateId,
                        principalTable: "DocumentTemplates",
                        principalColumn: "DocumentTemplateId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentInstances_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentInstances_Users_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentInstances_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReportExecutionLogs",
                columns: table => new
                {
                    ReportExecutionLogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportId = table.Column<int>(type: "int", nullable: false),
                    ExecutedById = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ExecutedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ParametersJson = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DurationMs = table.Column<long>(type: "bigint", nullable: false),
                    RowCount = table.Column<long>(type: "bigint", nullable: false),
                    Success = table.Column<bool>(type: "bit", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportExecutionLogs", x => x.ReportExecutionLogId);
                    table.ForeignKey(
                        name: "FK_ReportExecutionLogs_Reports_ReportId",
                        column: x => x.ReportId,
                        principalTable: "Reports",
                        principalColumn: "ReportId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReportExecutionLogs_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportExecutionLogs_Users_ExecutedById",
                        column: x => x.ExecutedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportExecutionLogs_Users_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReportFilters",
                columns: table => new
                {
                    ReportFilterId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Label = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    DefaultValue = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DataSource = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportFilters", x => x.ReportFilterId);
                    table.ForeignKey(
                        name: "FK_ReportFilters_Reports_ReportId",
                        column: x => x.ReportId,
                        principalTable: "Reports",
                        principalColumn: "ReportId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReportPermissions",
                columns: table => new
                {
                    ReportPermissionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    RoleNamesCsv = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PermissionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsGranted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportPermissions", x => x.ReportPermissionId);
                    table.ForeignKey(
                        name: "FK_ReportPermissions_Reports_ReportId",
                        column: x => x.ReportId,
                        principalTable: "Reports",
                        principalColumn: "ReportId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReportPermissions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReportTemplates",
                columns: table => new
                {
                    ReportTemplateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportId = table.Column<int>(type: "int", nullable: false),
                    TemplateName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TemplateEngine = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportTemplates", x => x.ReportTemplateId);
                    table.ForeignKey(
                        name: "FK_ReportTemplates_AppFiles_FileId",
                        column: x => x.FileId,
                        principalTable: "AppFiles",
                        principalColumn: "FileId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportTemplates_Reports_ReportId",
                        column: x => x.ReportId,
                        principalTable: "Reports",
                        principalColumn: "ReportId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReportTemplates_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportTemplates_Users_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReportVersions",
                columns: table => new
                {
                    ReportVersionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportId = table.Column<int>(type: "int", nullable: false),
                    VersionNumber = table.Column<int>(type: "int", nullable: false),
                    DefinitionSnapshotJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportVersions", x => x.ReportVersionId);
                    table.ForeignKey(
                        name: "FK_ReportVersions_Reports_ReportId",
                        column: x => x.ReportId,
                        principalTable: "Reports",
                        principalColumn: "ReportId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReportVersions_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportVersions_Users_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IncidentDocuments",
                columns: table => new
                {
                    IncidentDocumentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Desc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Incident = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReasonId = table.Column<int>(type: "int", nullable: false),
                    ResponsibleParty = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Severity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IncidentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IncidentPhase = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaskId = table.Column<int>(type: "int", nullable: true),
                    ReportedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AffectedEntity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsLockoutIncident = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidentDocuments", x => x.IncidentDocumentId);
                    table.ForeignKey(
                        name: "FK_IncidentDocuments_Reasons_ReasonId",
                        column: x => x.ReasonId,
                        principalTable: "Reasons",
                        principalColumn: "ReasonId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IncidentDocuments_Tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Tasks",
                        principalColumn: "TaskId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Links",
                columns: table => new
                {
                    LinkId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntityId = table.Column<int>(type: "int", nullable: false),
                    EntityType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShipmentId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Account = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaskId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Links", x => x.LinkId);
                    table.ForeignKey(
                        name: "FK_Links_Tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Tasks",
                        principalColumn: "TaskId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reminders",
                columns: table => new
                {
                    ReminderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Flex = table.Column<int>(type: "int", nullable: false),
                    ReminderType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HasTime = table.Column<bool>(type: "bit", nullable: false),
                    TaskId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reminders", x => x.ReminderId);
                    table.ForeignKey(
                        name: "FK_Reminders_Tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Tasks",
                        principalColumn: "TaskId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TaskFollowers",
                columns: table => new
                {
                    TaskId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskFollowers", x => new { x.TaskId, x.UserId });
                    table.ForeignKey(
                        name: "FK_TaskFollowers_Tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Tasks",
                        principalColumn: "TaskId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaskFollowers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Factors",
                columns: table => new
                {
                    FactorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FactorStatusId = table.Column<int>(type: "int", nullable: false),
                    ContactId = table.Column<int>(type: "int", nullable: false),
                    ParentAccountId = table.Column<int>(type: "int", nullable: false),
                    ContactOwnerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Factors", x => x.FactorId);
                    table.ForeignKey(
                        name: "FK_Factors_Accounts_ParentAccountId",
                        column: x => x.ParentAccountId,
                        principalTable: "Accounts",
                        principalColumn: "AccountId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Factors_ContactOwner_ContactOwnerId",
                        column: x => x.ContactOwnerId,
                        principalTable: "ContactOwner",
                        principalColumn: "ContactOwnerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Factors_CustomerContacts_ContactId",
                        column: x => x.ContactId,
                        principalTable: "CustomerContacts",
                        principalColumn: "CustomerContactId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Factors_FactorStatuses_FactorStatusId",
                        column: x => x.FactorStatusId,
                        principalTable: "FactorStatuses",
                        principalColumn: "FactorStatusId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CreditSupplierReferences",
                columns: table => new
                {
                    CreditSupplierReferenceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupplierName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SupplierAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CustomerCreditApplicationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreditSupplierReferences", x => x.CreditSupplierReferenceId);
                    table.ForeignKey(
                        name: "FK_CreditSupplierReferences_CustomerCreditApplications_CustomerCreditApplicationId",
                        column: x => x.CustomerCreditApplicationId,
                        principalTable: "CustomerCreditApplications",
                        principalColumn: "CustomerCreditApplicationId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Incidents",
                columns: table => new
                {
                    IncidentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IncidentDocumentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Incidents", x => x.IncidentId);
                    table.ForeignKey(
                        name: "FK_Incidents_IncidentDocuments_IncidentDocumentId",
                        column: x => x.IncidentDocumentId,
                        principalTable: "IncidentDocuments",
                        principalColumn: "IncidentDocumentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PaymentMethods",
                columns: table => new
                {
                    PaymentMethodId = table.Column<int>(type: "int", maxLength: 50, nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PayTo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    BankName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RoutingNumber = table.Column<int>(type: "int", nullable: false),
                    AccountNumber = table.Column<int>(type: "int", nullable: false),
                    Factor = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AccountType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AddressId = table.Column<int>(type: "int", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    CarrierId = table.Column<int>(type: "int", nullable: true),
                    FactorId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentMethods", x => x.PaymentMethodId);
                    table.ForeignKey(
                        name: "FK_PaymentMethods_Addresses_AddressId",
                        column: x => x.AddressId,
                        principalTable: "Addresses",
                        principalColumn: "AddressId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PaymentMethods_Carriers_CarrierId",
                        column: x => x.CarrierId,
                        principalTable: "Carriers",
                        principalColumn: "CarrierId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PaymentMethods_Factors_FactorId",
                        column: x => x.FactorId,
                        principalTable: "Factors",
                        principalColumn: "FactorId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Phones",
                columns: table => new
                {
                    PhoneId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Number = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Extension = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    ContactInfoId = table.Column<int>(type: "int", nullable: true),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    CarrierId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FactorId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Phones", x => x.PhoneId);
                    table.ForeignKey(
                        name: "FK_Phones_Carriers_CarrierId",
                        column: x => x.CarrierId,
                        principalTable: "Carriers",
                        principalColumn: "CarrierId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Phones_ContactInfos_ContactInfoId",
                        column: x => x.ContactInfoId,
                        principalTable: "ContactInfos",
                        principalColumn: "ContactInfoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Phones_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "CountryId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Phones_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Phones_Factors_FactorId",
                        column: x => x.FactorId,
                        principalTable: "Factors",
                        principalColumn: "FactorId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PaymentTerms",
                columns: table => new
                {
                    PaymentTermId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Terms = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PaymentTermType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Default = table.Column<bool>(type: "bit", nullable: false),
                    PaymentMethodId = table.Column<int>(type: "int", nullable: false),
                    DaysToPay = table.Column<int>(type: "int", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    CarrierId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentTerms", x => x.PaymentTermId);
                    table.ForeignKey(
                        name: "FK_PaymentTerms_Carriers_CarrierId",
                        column: x => x.CarrierId,
                        principalTable: "Carriers",
                        principalColumn: "CarrierId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PaymentTerms_PaymentMethods_PaymentMethodId",
                        column: x => x.PaymentMethodId,
                        principalTable: "PaymentMethods",
                        principalColumn: "PaymentMethodId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Contributors",
                columns: table => new
                {
                    ContributorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ShipmentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contributors", x => x.ContributorId);
                });

            migrationBuilder.CreateTable(
                name: "CustomerGroups",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    GroupId = table.Column<int>(type: "int", nullable: false),
                    AssignedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerGroups", x => new { x.CustomerId, x.GroupId });
                    table.ForeignKey(
                        name: "FK_CustomerGroups_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Deductions",
                columns: table => new
                {
                    DeductionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Amount = table.Column<double>(type: "float", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Deductions", x => x.DeductionId);
                });

            migrationBuilder.CreateTable(
                name: "Deliveries",
                columns: table => new
                {
                    DeliveryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationId = table.Column<int>(type: "int", nullable: true),
                    PlannedDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualArrival = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Deliveries", x => x.DeliveryId);
                });

            migrationBuilder.CreateTable(
                name: "DeliveryDates",
                columns: table => new
                {
                    DeliveryDateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TimeZone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HasTime = table.Column<bool>(type: "bit", nullable: false),
                    DeliveryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryDates", x => x.DeliveryDateId);
                    table.ForeignKey(
                        name: "FK_DeliveryDates_Deliveries_DeliveryId",
                        column: x => x.DeliveryId,
                        principalTable: "Deliveries",
                        principalColumn: "DeliveryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeliveryLocations",
                columns: table => new
                {
                    DeliveryLocationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GlobalShipLocationId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryLocations", x => x.DeliveryLocationId);
                });

            migrationBuilder.CreateTable(
                name: "Destinations",
                columns: table => new
                {
                    DestinationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TimeZone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LastFreeDayId = table.Column<int>(type: "int", nullable: false),
                    ShipmentDateId = table.Column<int>(type: "int", nullable: false),
                    AddressId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Destinations", x => x.DestinationId);
                    table.ForeignKey(
                        name: "FK_Destinations_Addresses_AddressId",
                        column: x => x.AddressId,
                        principalTable: "Addresses",
                        principalColumn: "AddressId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Destinations_LastFreeDays_LastFreeDayId",
                        column: x => x.LastFreeDayId,
                        principalTable: "LastFreeDays",
                        principalColumn: "LastFreeDayId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IntegrationMetadatas",
                columns: table => new
                {
                    IntegrationMetadataId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CurrentLocation = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    YardLocation = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ContainerTerminal = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DestinationId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IntegrationMetadatas", x => x.IntegrationMetadataId);
                    table.ForeignKey(
                        name: "FK_IntegrationMetadatas_Destinations_DestinationId",
                        column: x => x.DestinationId,
                        principalTable: "Destinations",
                        principalColumn: "DestinationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Emails",
                columns: table => new
                {
                    EmailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    ContactInfoId = table.Column<int>(type: "int", nullable: true),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    CarrierId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AccountDetailId = table.Column<int>(type: "int", nullable: true),
                    FactorId = table.Column<int>(type: "int", nullable: true),
                    RoutingSequenceId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emails", x => x.EmailId);
                    table.ForeignKey(
                        name: "FK_Emails_AccountDetails_AccountDetailId",
                        column: x => x.AccountDetailId,
                        principalTable: "AccountDetails",
                        principalColumn: "AccountDetailId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Emails_Carriers_CarrierId",
                        column: x => x.CarrierId,
                        principalTable: "Carriers",
                        principalColumn: "CarrierId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Emails_ContactInfos_ContactInfoId",
                        column: x => x.ContactInfoId,
                        principalTable: "ContactInfos",
                        principalColumn: "ContactInfoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Emails_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Emails_Factors_FactorId",
                        column: x => x.FactorId,
                        principalTable: "Factors",
                        principalColumn: "FactorId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EquipmentAttributes",
                columns: table => new
                {
                    EquipmentAttributeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    WeightId = table.Column<int>(type: "int", nullable: false),
                    TemperatureId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentAttributes", x => x.EquipmentAttributeId);
                    table.ForeignKey(
                        name: "FK_EquipmentAttributes_Temperatures_TemperatureId",
                        column: x => x.TemperatureId,
                        principalTable: "Temperatures",
                        principalColumn: "TemperatureId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Equipments",
                columns: table => new
                {
                    EquipmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EquipmentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    Size = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EquipmentAttributeId = table.Column<int>(type: "int", nullable: false),
                    CarrierId = table.Column<int>(type: "int", nullable: true),
                    OfferId = table.Column<int>(type: "int", nullable: true),
                    OrderId = table.Column<int>(type: "int", nullable: true),
                    ShipmentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipments", x => x.EquipmentId);
                    table.ForeignKey(
                        name: "FK_Equipments_Carriers_CarrierId",
                        column: x => x.CarrierId,
                        principalTable: "Carriers",
                        principalColumn: "CarrierId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Equipments_EquipmentAttributes_EquipmentAttributeId",
                        column: x => x.EquipmentAttributeId,
                        principalTable: "EquipmentAttributes",
                        principalColumn: "EquipmentAttributeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Fees",
                columns: table => new
                {
                    FeeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fees", x => x.FeeId);
                });

            migrationBuilder.CreateTable(
                name: "FlexAttributes",
                columns: table => new
                {
                    FlexAttributeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Value = table.Column<bool>(type: "bit", nullable: false),
                    FieldId = table.Column<int>(type: "int", nullable: false),
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FlexAttributes", x => x.FlexAttributeId);
                    table.ForeignKey(
                        name: "FK_FlexAttributes_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "AccountId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FlexAttributes_Fields_FieldId",
                        column: x => x.FieldId,
                        principalTable: "Fields",
                        principalColumn: "FieldId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GlobalRoutes",
                columns: table => new
                {
                    GlobalRouteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GlobalLocationId = table.Column<int>(type: "int", nullable: false),
                    AppointmentNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SchedulingType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    StopType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TimeZone = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Locode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SegmentId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SegmentSequence = table.Column<int>(type: "int", nullable: false),
                    Sequence = table.Column<int>(type: "int", nullable: false),
                    State = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AppointmentId = table.Column<int>(type: "int", nullable: false),
                    ShipmentAttributeId = table.Column<int>(type: "int", nullable: false),
                    IsShipmentDwellTimeEdited = table.Column<bool>(type: "bit", nullable: false),
                    ExpectedDwellTimeId = table.Column<int>(type: "int", nullable: false),
                    LayoverTimeId = table.Column<int>(type: "int", nullable: false),
                    PlannedDateId = table.Column<int>(type: "int", nullable: false),
                    OriginalAppointmentDateId = table.Column<int>(type: "int", nullable: false),
                    PlannedAppointmentDateId = table.Column<int>(type: "int", nullable: false),
                    TransportationId = table.Column<int>(type: "int", nullable: false),
                    FragmentDistanceId = table.Column<int>(type: "int", nullable: false),
                    StopLevelFragmentDistanceId = table.Column<int>(type: "int", nullable: false),
                    ShipmentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GlobalRoutes", x => x.GlobalRouteId);
                    table.ForeignKey(
                        name: "FK_GlobalRoutes_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "AppointmentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GlobalRoutes_ExpectedDwellTimes_ExpectedDwellTimeId",
                        column: x => x.ExpectedDwellTimeId,
                        principalTable: "ExpectedDwellTimes",
                        principalColumn: "ExpectedDwellTimeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GlobalRoutes_FragmentDistances_FragmentDistanceId",
                        column: x => x.FragmentDistanceId,
                        principalTable: "FragmentDistances",
                        principalColumn: "FragmentDistanceId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GlobalRoutes_LayoverTimes_LayoverTimeId",
                        column: x => x.LayoverTimeId,
                        principalTable: "LayoverTimes",
                        principalColumn: "LayoverTimeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GlobalRoutes_OriginalAppointmentDates_OriginalAppointmentDateId",
                        column: x => x.OriginalAppointmentDateId,
                        principalTable: "OriginalAppointmentDates",
                        principalColumn: "OriginalAppointmentDateId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GlobalRoutes_PlannedAppointmentDates_PlannedAppointmentDateId",
                        column: x => x.PlannedAppointmentDateId,
                        principalTable: "PlannedAppointmentDates",
                        principalColumn: "PlannedAppointmentDateId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GlobalRoutes_PlannedDates_PlannedDateId",
                        column: x => x.PlannedDateId,
                        principalTable: "PlannedDates",
                        principalColumn: "PlannedDateId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GlobalRoutes_StopLevelFragmentDistances_StopLevelFragmentDistanceId",
                        column: x => x.StopLevelFragmentDistanceId,
                        principalTable: "StopLevelFragmentDistances",
                        principalColumn: "StopLevelFragmentDistanceId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GlobalRoutes_Transportations_TransportationId",
                        column: x => x.TransportationId,
                        principalTable: "Transportations",
                        principalColumn: "TransportationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Groups",
                columns: table => new
                {
                    GroupId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    ShipmentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groups", x => x.GroupId);
                });

            migrationBuilder.CreateTable(
                name: "HoldCodeVariants",
                columns: table => new
                {
                    HoldCodeVariantId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    HoldCodeId = table.Column<int>(type: "int", nullable: false),
                    InventoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoldCodeVariants", x => x.HoldCodeVariantId);
                    table.ForeignKey(
                        name: "FK_HoldCodeVariants_HoldCodes_HoldCodeId",
                        column: x => x.HoldCodeId,
                        principalTable: "HoldCodes",
                        principalColumn: "HoldCodeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Quantities",
                columns: table => new
                {
                    QuantityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HoldCodeVariantId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quantities", x => x.QuantityId);
                    table.ForeignKey(
                        name: "FK_Quantities_HoldCodeVariants_HoldCodeVariantId",
                        column: x => x.HoldCodeVariantId,
                        principalTable: "HoldCodeVariants",
                        principalColumn: "HoldCodeVariantId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Weights",
                columns: table => new
                {
                    WeightId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WeightType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Net = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Gross = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Amount = table.Column<double>(type: "float", nullable: false),
                    HoldCodeVariantId = table.Column<int>(type: "int", nullable: true),
                    PackageId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Weights", x => x.WeightId);
                    table.ForeignKey(
                        name: "FK_Weights_HoldCodeVariants_HoldCodeVariantId",
                        column: x => x.HoldCodeVariantId,
                        principalTable: "HoldCodeVariants",
                        principalColumn: "HoldCodeVariantId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Weights_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "PackageId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductStatusId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: true),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    WeightId = table.Column<int>(type: "int", nullable: false),
                    CatchWeightType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsOrganicCertified = table.Column<bool>(type: "bit", nullable: false),
                    OrganicCertificationVerified = table.Column<bool>(type: "bit", nullable: false),
                    Conventional = table.Column<bool>(type: "bit", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "CountryId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Products_ProductStatuses_ProductStatusId",
                        column: x => x.ProductStatusId,
                        principalTable: "ProductStatuses",
                        principalColumn: "ProductStatusId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_Users_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_Weights_WeightId",
                        column: x => x.WeightId,
                        principalTable: "Weights",
                        principalColumn: "WeightId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductAttributes",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    AttributeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductAttributes", x => new { x.ProductId, x.AttributeId });
                    table.ForeignKey(
                        name: "FK_ProductAttributes_Attributes_AttributeId",
                        column: x => x.AttributeId,
                        principalTable: "Attributes",
                        principalColumn: "AttributeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductAttributes_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductDeliveryLocations",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    DeliveryLocationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductDeliveryLocations", x => new { x.ProductId, x.DeliveryLocationId });
                    table.ForeignKey(
                        name: "FK_ProductDeliveryLocations_DeliveryLocations_DeliveryLocationId",
                        column: x => x.DeliveryLocationId,
                        principalTable: "DeliveryLocations",
                        principalColumn: "DeliveryLocationId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductDeliveryLocations_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductDetails",
                columns: table => new
                {
                    ProductDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DetailType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    StringValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LookUpValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    PackageId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductDetails", x => x.ProductDetailId);
                    table.ForeignKey(
                        name: "FK_ProductDetails_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "PackageId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductDocuments",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    DocumentId = table.Column<int>(type: "int", nullable: false),
                    ProductDocumentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductDocuments", x => new { x.ProductId, x.DocumentId });
                    table.ForeignKey(
                        name: "FK_ProductDocuments_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "Documents",
                        principalColumn: "DocumentId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductDocuments_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductNotes",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    NoteId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductNotes", x => new { x.ProductId, x.NoteId });
                    table.ForeignKey(
                        name: "FK_ProductNotes_Notes_NoteId",
                        column: x => x.NoteId,
                        principalTable: "Notes",
                        principalColumn: "NoteId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductNotes_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductPackages",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    PackageId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductPackages", x => new { x.ProductId, x.PackageId });
                    table.ForeignKey(
                        name: "FK_ProductPackages_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "PackageId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductPackages_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Holds",
                columns: table => new
                {
                    HoldId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SourceId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AmountDue = table.Column<double>(type: "float", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CreatedAtId = table.Column<int>(type: "int", nullable: false),
                    ResolvedAtId = table.Column<int>(type: "int", nullable: false),
                    ModeInfoId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Holds", x => x.HoldId);
                });

            migrationBuilder.CreateTable(
                name: "IntegrationMetadataShipmentDates",
                columns: table => new
                {
                    IntegrationMetadataId = table.Column<int>(type: "int", nullable: false),
                    ShipmentDateId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IntegrationMetadataShipmentDates", x => new { x.IntegrationMetadataId, x.ShipmentDateId });
                    table.ForeignKey(
                        name: "FK_IntegrationMetadataShipmentDates_IntegrationMetadatas_IntegrationMetadataId",
                        column: x => x.IntegrationMetadataId,
                        principalTable: "IntegrationMetadatas",
                        principalColumn: "IntegrationMetadataId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Inventories",
                columns: table => new
                {
                    InventoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    LotNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsDepleted = table.Column<bool>(type: "bit", nullable: false),
                    LotCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LotLocation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    QualityCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inventories", x => x.InventoryId);
                    table.ForeignKey(
                        name: "FK_Inventories_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Inventories_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InventoryDates",
                columns: table => new
                {
                    InventoryDateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    InventoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryDates", x => x.InventoryDateId);
                    table.ForeignKey(
                        name: "FK_InventoryDates_Inventories_InventoryId",
                        column: x => x.InventoryId,
                        principalTable: "Inventories",
                        principalColumn: "InventoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Variants",
                columns: table => new
                {
                    VariantId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    QtyType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    InventoryId = table.Column<int>(type: "int", nullable: false),
                    WeightId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Variants", x => x.VariantId);
                    table.ForeignKey(
                        name: "FK_Variants_Inventories_InventoryId",
                        column: x => x.InventoryId,
                        principalTable: "Inventories",
                        principalColumn: "InventoryId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Variants_Weights_WeightId",
                        column: x => x.WeightId,
                        principalTable: "Weights",
                        principalColumn: "WeightId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Invoices",
                columns: table => new
                {
                    InvoiceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    InvoiceNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DeductionAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    SalesCostWeight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GrossNetPallet = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MarginProfitCartons = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InvoiceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsFullyPaid = table.Column<bool>(type: "bit", nullable: false),
                    DocumentId = table.Column<int>(type: "int", nullable: false),
                    OrderId2 = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoices", x => x.InvoiceId);
                    table.ForeignKey(
                        name: "FK_Invoices_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "Documents",
                        principalColumn: "DocumentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Loads",
                columns: table => new
                {
                    LoadId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoadReference = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LoadInfo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LoadGroup = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    ShipmentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Loads", x => x.LoadId);
                    table.ForeignKey(
                        name: "FK_Loads_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LocationInfos",
                columns: table => new
                {
                    LocationInfoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    AppointmentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationInfos", x => x.LocationInfoId);
                    table.ForeignKey(
                        name: "FK_LocationInfos_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "AppointmentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Locations",
                columns: table => new
                {
                    LocationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContactInfoId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LocationType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HoursOfOperation = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ShippingHours = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ReceivingHours = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CrossDock = table.Column<bool>(type: "bit", nullable: false),
                    ColdStorage = table.Column<bool>(type: "bit", nullable: false),
                    Warehouse = table.Column<bool>(type: "bit", nullable: false),
                    UseApptAsDwellTime = table.Column<bool>(type: "bit", nullable: false),
                    LoCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SpecialInstructions = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Directions = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SchedulingInfo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LtlShipmentService = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Lon = table.Column<decimal>(type: "decimal(11,8)", nullable: false),
                    Lat = table.Column<decimal>(type: "decimal(11,8)", nullable: false),
                    NextEta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NextEtaCalVal = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NextArrivalTime = table.Column<int>(type: "int", nullable: false),
                    NextMiles = table.Column<int>(type: "int", nullable: false),
                    OfferId = table.Column<int>(type: "int", nullable: true),
                    ShipmentStatusId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.LocationId);
                    table.ForeignKey(
                        name: "FK_Locations_ContactInfos_ContactInfoId",
                        column: x => x.ContactInfoId,
                        principalTable: "ContactInfos",
                        principalColumn: "ContactInfoId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Locations_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Locations_Users_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PickUpLocations",
                columns: table => new
                {
                    PickUpLocationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GlobalShipLocationId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PickUpLocations", x => x.PickUpLocationId);
                    table.ForeignKey(
                        name: "FK_PickUpLocations_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "LocationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PickUps",
                columns: table => new
                {
                    PickUpId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationId = table.Column<int>(type: "int", nullable: true),
                    PlannedDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualArrival = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PickUps", x => x.PickUpId);
                    table.ForeignKey(
                        name: "FK_PickUps_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "LocationId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "RoutingGuides",
                columns: table => new
                {
                    RoutingGuideId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AuthorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    OriginId = table.Column<int>(type: "int", nullable: false),
                    DestinationId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ContractCount = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EquipmentId = table.Column<int>(type: "int", nullable: false),
                    Mode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ServiceType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Size = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsHazmat = table.Column<bool>(type: "bit", nullable: false),
                    RoutingStatusId = table.Column<int>(type: "int", nullable: false),
                    RateRangeId = table.Column<int>(type: "int", nullable: false),
                    LowCostPrecedence = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoutingGuides", x => x.RoutingGuideId);
                    table.ForeignKey(
                        name: "FK_RoutingGuides_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoutingGuides_Equipments_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "Equipments",
                        principalColumn: "EquipmentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoutingGuides_Locations_DestinationId",
                        column: x => x.DestinationId,
                        principalTable: "Locations",
                        principalColumn: "LocationId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoutingGuides_Locations_OriginId",
                        column: x => x.OriginId,
                        principalTable: "Locations",
                        principalColumn: "LocationId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoutingGuides_RateRanges_RateRangeId",
                        column: x => x.RateRangeId,
                        principalTable: "RateRanges",
                        principalColumn: "RateRangeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoutingGuides_RoutingStatus_RoutingStatusId",
                        column: x => x.RoutingStatusId,
                        principalTable: "RoutingStatus",
                        principalColumn: "RoutingStatusId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoutingGuides_Users_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RunningLates",
                columns: table => new
                {
                    RunningLateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LateType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LateDuration = table.Column<int>(type: "int", nullable: false),
                    LateDurationString = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NextLocationId = table.Column<int>(type: "int", nullable: false),
                    NextLocationType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NextLocationEta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NextLocationTimeZone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NextLocationName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NextLocationEtaDate = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NextLocationAppointmentDate = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NextLocationAppointment = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LateThresholdId = table.Column<int>(type: "int", nullable: false),
                    IsApproachingLate = table.Column<bool>(type: "bit", nullable: false),
                    StatusKey = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LastUpdatedOn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RunningLates", x => x.RunningLateId);
                    table.ForeignKey(
                        name: "FK_RunningLates_LateThresholds_LateThresholdId",
                        column: x => x.LateThresholdId,
                        principalTable: "LateThresholds",
                        principalColumn: "LateThresholdId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RunningLates_Locations_NextLocationId",
                        column: x => x.NextLocationId,
                        principalTable: "Locations",
                        principalColumn: "LocationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductPickUpLocations",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    PickUpLocationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductPickUpLocations", x => new { x.ProductId, x.PickUpLocationId });
                    table.ForeignKey(
                        name: "FK_ProductPickUpLocations_PickUpLocations_PickUpLocationId",
                        column: x => x.PickUpLocationId,
                        principalTable: "PickUpLocations",
                        principalColumn: "PickUpLocationId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductPickUpLocations_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PickUpDates",
                columns: table => new
                {
                    PickUpDateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TimeZone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HasTime = table.Column<bool>(type: "bit", nullable: false),
                    PickUpId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PickUpDates", x => x.PickUpDateId);
                    table.ForeignKey(
                        name: "FK_PickUpDates_PickUps_PickUpId",
                        column: x => x.PickUpId,
                        principalTable: "PickUps",
                        principalColumn: "PickUpId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RoutingSequences",
                columns: table => new
                {
                    RoutingSequenceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoutingSequenceType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Sequence = table.Column<int>(type: "int", nullable: false),
                    Rate = table.Column<int>(type: "int", nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    RoutingGuideId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoutingSequences", x => x.RoutingSequenceId);
                    table.ForeignKey(
                        name: "FK_RoutingSequences_RoutingGuides_RoutingGuideId",
                        column: x => x.RoutingGuideId,
                        principalTable: "RoutingGuides",
                        principalColumn: "RoutingGuideId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserGroups",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GroupId = table.Column<int>(type: "int", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false),
                    RoutingGuideId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserGroups", x => new { x.UserId, x.GroupId });
                    table.ForeignKey(
                        name: "FK_UserGroups_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "GroupId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserGroups_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "PermissionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserGroups_RoutingGuides_RoutingGuideId",
                        column: x => x.RoutingGuideId,
                        principalTable: "RoutingGuides",
                        principalColumn: "RoutingGuideId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserGroups_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShipmentStatuses",
                columns: table => new
                {
                    ShipmentStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NextLocationType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GlobalLocationId = table.Column<int>(type: "int", nullable: false),
                    RunningLateId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShipmentStatuses", x => x.ShipmentStatusId);
                    table.ForeignKey(
                        name: "FK_ShipmentStatuses_RunningLates_RunningLateId",
                        column: x => x.RunningLateId,
                        principalTable: "RunningLates",
                        principalColumn: "RunningLateId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Offers",
                columns: table => new
                {
                    OfferId = table.Column<int>(type: "int", maxLength: 50, nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OfferType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RespondedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NumberOfVisits = table.Column<int>(type: "int", nullable: false),
                    Uncounterable = table.Column<bool>(type: "bit", nullable: false),
                    Hod = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AccountDetailId = table.Column<int>(type: "int", nullable: false),
                    OriginId = table.Column<int>(type: "int", nullable: false),
                    DestinationId = table.Column<int>(type: "int", nullable: false),
                    PickUpDateId = table.Column<int>(type: "int", nullable: false),
                    DeliveryDateId = table.Column<int>(type: "int", nullable: false),
                    TransportationId = table.Column<int>(type: "int", nullable: false),
                    CurrencyId = table.Column<int>(type: "int", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WithdrawalId = table.Column<int>(type: "int", nullable: false),
                    RejectionId = table.Column<int>(type: "int", nullable: false),
                    CommentId = table.Column<int>(type: "int", nullable: false),
                    RequestSourceType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SourceRoutingGuideId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RoutingGuideCustomId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RoutingGuideName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Offers", x => x.OfferId);
                    table.ForeignKey(
                        name: "FK_Offers_AccountDetails_AccountDetailId",
                        column: x => x.AccountDetailId,
                        principalTable: "AccountDetails",
                        principalColumn: "AccountDetailId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Offers_Comments_CommentId",
                        column: x => x.CommentId,
                        principalTable: "Comments",
                        principalColumn: "CommentId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Offers_Currencies_CurrencyId",
                        column: x => x.CurrencyId,
                        principalTable: "Currencies",
                        principalColumn: "CurrencyId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Offers_DeliveryDates_DeliveryDateId",
                        column: x => x.DeliveryDateId,
                        principalTable: "DeliveryDates",
                        principalColumn: "DeliveryDateId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Offers_Destinations_DestinationId",
                        column: x => x.DestinationId,
                        principalTable: "Destinations",
                        principalColumn: "DestinationId");
                    table.ForeignKey(
                        name: "FK_Offers_Origins_OriginId",
                        column: x => x.OriginId,
                        principalTable: "Origins",
                        principalColumn: "OriginId");
                    table.ForeignKey(
                        name: "FK_Offers_PickUpDates_PickUpDateId",
                        column: x => x.PickUpDateId,
                        principalTable: "PickUpDates",
                        principalColumn: "PickUpDateId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Offers_Rejections_RejectionId",
                        column: x => x.RejectionId,
                        principalTable: "Rejections",
                        principalColumn: "RejectionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Offers_Transportations_TransportationId",
                        column: x => x.TransportationId,
                        principalTable: "Transportations",
                        principalColumn: "TransportationId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Offers_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Offers_Withdrawals_WithdrawalId",
                        column: x => x.WithdrawalId,
                        principalTable: "Withdrawals",
                        principalColumn: "WithdrawalId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShipmentStartDates",
                columns: table => new
                {
                    ShipmentStartDateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TimeZone = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ShipmentStatusId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShipmentStartDates", x => x.ShipmentStartDateId);
                    table.ForeignKey(
                        name: "FK_ShipmentStartDates_ShipmentStatuses_ShipmentStatusId",
                        column: x => x.ShipmentStatusId,
                        principalTable: "ShipmentStatuses",
                        principalColumn: "ShipmentStatusId");
                });

            migrationBuilder.CreateTable(
                name: "OfferServices",
                columns: table => new
                {
                    ServiceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OfferId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferServices", x => x.ServiceId);
                    table.ForeignKey(
                        name: "FK_OfferServices_Offers_OfferId",
                        column: x => x.OfferId,
                        principalTable: "Offers",
                        principalColumn: "OfferId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PONumber = table.Column<int>(type: "int", nullable: true),
                    ShipDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PlannedShipDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualShipDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PlannedDeliveryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualDeliveryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerPONumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShipperPONumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CustomId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrderStatusId = table.Column<int>(type: "int", nullable: false),
                    PaymentTerms = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phase = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LineItemNumberCounter = table.Column<int>(type: "int", nullable: false),
                    BuyerCustomerId = table.Column<int>(type: "int", nullable: false),
                    BalanceDeducted = table.Column<bool>(type: "bit", nullable: true),
                    GrowerCustomerId = table.Column<int>(type: "int", nullable: true),
                    CustomerGlobalRouteId = table.Column<int>(type: "int", nullable: true),
                    CarrierId = table.Column<int>(type: "int", nullable: true),
                    TransportationId = table.Column<int>(type: "int", nullable: true),
                    CarrierGlobalRouteId = table.Column<int>(type: "int", nullable: true),
                    InvoiceDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CopyToCarrierOrder = table.Column<bool>(type: "bit", nullable: false),
                    OriginId = table.Column<int>(type: "int", nullable: true),
                    DestinationId = table.Column<int>(type: "int", nullable: true),
                    ShipmentCount = table.Column<int>(type: "int", nullable: false),
                    PickUpId = table.Column<int>(type: "int", nullable: true),
                    DeliveryId = table.Column<int>(type: "int", nullable: true),
                    TotalMiles = table.Column<int>(type: "int", nullable: false),
                    AppointmentAttributeId = table.Column<int>(type: "int", nullable: true),
                    LaneId = table.Column<int>(type: "int", nullable: true),
                    OfferId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_AppointmentAttribute_AppointmentAttributeId",
                        column: x => x.AppointmentAttributeId,
                        principalTable: "AppointmentAttribute",
                        principalColumn: "AppointmentAttributeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Carriers_CarrierId",
                        column: x => x.CarrierId,
                        principalTable: "Carriers",
                        principalColumn: "CarrierId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_BuyerCustomerId",
                        column: x => x.BuyerCustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_GrowerCustomerId",
                        column: x => x.GrowerCustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Deliveries_DeliveryId",
                        column: x => x.DeliveryId,
                        principalTable: "Deliveries",
                        principalColumn: "DeliveryId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_GlobalRoutes_CarrierGlobalRouteId",
                        column: x => x.CarrierGlobalRouteId,
                        principalTable: "GlobalRoutes",
                        principalColumn: "GlobalRouteId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_GlobalRoutes_CustomerGlobalRouteId",
                        column: x => x.CustomerGlobalRouteId,
                        principalTable: "GlobalRoutes",
                        principalColumn: "GlobalRouteId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Lanes_LaneId",
                        column: x => x.LaneId,
                        principalTable: "Lanes",
                        principalColumn: "LaneId");
                    table.ForeignKey(
                        name: "FK_Orders_LocationInfos_DestinationId",
                        column: x => x.DestinationId,
                        principalTable: "LocationInfos",
                        principalColumn: "LocationInfoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_LocationInfos_OriginId",
                        column: x => x.OriginId,
                        principalTable: "LocationInfos",
                        principalColumn: "LocationInfoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Offers_OfferId",
                        column: x => x.OfferId,
                        principalTable: "Offers",
                        principalColumn: "OfferId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Orders_OrderStatuses_OrderStatusId",
                        column: x => x.OrderStatusId,
                        principalTable: "OrderStatuses",
                        principalColumn: "OrderStatusId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_PickUps_PickUpId",
                        column: x => x.PickUpId,
                        principalTable: "PickUps",
                        principalColumn: "PickUpId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Transportations_TransportationId",
                        column: x => x.TransportationId,
                        principalTable: "Transportations",
                        principalColumn: "TransportationId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Quotes",
                columns: table => new
                {
                    QuoteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedBy = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OwnerRequestId = table.Column<int>(type: "int", nullable: false),
                    ReceiverQuoteId = table.Column<int>(type: "int", nullable: false),
                    OfferId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quotes", x => x.QuoteId);
                    table.ForeignKey(
                        name: "FK_Quotes_Offers_OfferId",
                        column: x => x.OfferId,
                        principalTable: "Offers",
                        principalColumn: "OfferId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Quotes_OwnerRequests_OwnerRequestId",
                        column: x => x.OwnerRequestId,
                        principalTable: "OwnerRequests",
                        principalColumn: "OwnerRequestId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Quotes_ReceiverQuotes_ReceiverQuoteId",
                        column: x => x.ReceiverQuoteId,
                        principalTable: "ReceiverQuotes",
                        principalColumn: "ReceiverQuoteId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Quotes_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tags",
                columns: table => new
                {
                    TagId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TagName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    TagDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false),
                    OfferId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.TagId);
                    table.ForeignKey(
                        name: "FK_Tags_Offers_OfferId",
                        column: x => x.OfferId,
                        principalTable: "Offers",
                        principalColumn: "OfferId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShipmentAttributes",
                columns: table => new
                {
                    ShipmentAttributeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArrivalShipmentDateId = table.Column<int>(type: "int", nullable: false),
                    DepartedShipmentDateId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShipmentAttributes", x => x.ShipmentAttributeId);
                    table.ForeignKey(
                        name: "FK_ShipmentAttributes_ShipmentStartDates_ArrivalShipmentDateId",
                        column: x => x.ArrivalShipmentDateId,
                        principalTable: "ShipmentStartDates",
                        principalColumn: "ShipmentStartDateId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ShipmentAttributes_ShipmentStartDates_DepartedShipmentDateId",
                        column: x => x.DepartedShipmentDateId,
                        principalTable: "ShipmentStartDates",
                        principalColumn: "ShipmentStartDateId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LtlShipmentServices",
                columns: table => new
                {
                    LtlShipmentServiceWrapperId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LtlShipmentService = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Operation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrderId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LtlShipmentServices", x => x.LtlShipmentServiceWrapperId);
                    table.ForeignKey(
                        name: "FK_LtlShipmentServices_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderCosts",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    CostId = table.Column<int>(type: "int", nullable: false),
                    OrderCostId = table.Column<int>(type: "int", nullable: false),
                    AppliedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderCosts", x => new { x.OrderId, x.CostId });
                    table.ForeignKey(
                        name: "FK_OrderCosts_Costs_CostId",
                        column: x => x.CostId,
                        principalTable: "Costs",
                        principalColumn: "CostId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderCosts_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderDocuments",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    DocumentId = table.Column<int>(type: "int", nullable: false),
                    OrderDocumentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDocuments", x => new { x.OrderId, x.DocumentId });
                    table.ForeignKey(
                        name: "FK_OrderDocuments_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "Documents",
                        principalColumn: "DocumentId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDocuments_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderProducts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    UOM = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Pallets = table.Column<double>(type: "float", nullable: true),
                    RequiresOrganicCertification = table.Column<bool>(type: "bit", nullable: true),
                    OrganicCertificationVerified = table.Column<bool>(type: "bit", nullable: true),
                    Conventional = table.Column<bool>(type: "bit", nullable: true),
                    OrderedQuantity = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    QuantityUnit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Temperature = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    TemperatureType = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Cost = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    ShipperVendorCustomerId = table.Column<int>(type: "int", nullable: false),
                    PickupNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Label = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderProducts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderProducts_Customers_ShipperVendorCustomerId",
                        column: x => x.ShipperVendorCustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderProducts_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderProducts_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderStatusHistories",
                columns: table => new
                {
                    OrderStatusHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    OrderStatusId = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderStatusHistories", x => x.OrderStatusHistoryId);
                    table.ForeignKey(
                        name: "FK_OrderStatusHistories_OrderStatuses_OrderStatusId",
                        column: x => x.OrderStatusId,
                        principalTable: "OrderStatuses",
                        principalColumn: "OrderStatusId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderStatusHistories_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderStatusHistories_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderStatusHistories_Users_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    PaymentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentStatusId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalFee = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InvoiceId = table.Column<int>(type: "int", nullable: false),
                    PaymentMethodId = table.Column<int>(type: "int", nullable: false),
                    PaymentTermId = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OrderId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.PaymentId);
                    table.ForeignKey(
                        name: "FK_Payments_Invoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Invoices",
                        principalColumn: "InvoiceId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payments_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Payments_PaymentMethods_PaymentMethodId",
                        column: x => x.PaymentMethodId,
                        principalTable: "PaymentMethods",
                        principalColumn: "PaymentMethodId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payments_PaymentStatuses_PaymentStatusId",
                        column: x => x.PaymentStatusId,
                        principalTable: "PaymentStatuses",
                        principalColumn: "PaymentStatusId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payments_PaymentTerms_PaymentTermId",
                        column: x => x.PaymentTermId,
                        principalTable: "PaymentTerms",
                        principalColumn: "PaymentTermId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Shipments",
                columns: table => new
                {
                    ShipmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ShipmentStatusId = table.Column<int>(type: "int", nullable: false),
                    ShipmentStartDateId = table.Column<int>(type: "int", nullable: false),
                    ShipmentEndDateId = table.Column<int>(type: "int", nullable: false),
                    LtlShipment = table.Column<bool>(type: "bit", nullable: false),
                    Phase = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Details = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    MarginId = table.Column<int>(type: "int", nullable: false),
                    Origin = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Destination = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TransportationId = table.Column<int>(type: "int", nullable: false),
                    TrackingId = table.Column<int>(type: "int", nullable: false),
                    LaneId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shipments", x => x.ShipmentId);
                    table.ForeignKey(
                        name: "FK_Shipments_Lanes_LaneId",
                        column: x => x.LaneId,
                        principalTable: "Lanes",
                        principalColumn: "LaneId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Shipments_Margins_MarginId",
                        column: x => x.MarginId,
                        principalTable: "Margins",
                        principalColumn: "MarginId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Shipments_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Shipments_ShipmentStartDates_ShipmentEndDateId",
                        column: x => x.ShipmentEndDateId,
                        principalTable: "ShipmentStartDates",
                        principalColumn: "ShipmentStartDateId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Shipments_ShipmentStartDates_ShipmentStartDateId",
                        column: x => x.ShipmentStartDateId,
                        principalTable: "ShipmentStartDates",
                        principalColumn: "ShipmentStartDateId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Shipments_ShipmentStatuses_ShipmentStatusId",
                        column: x => x.ShipmentStatusId,
                        principalTable: "ShipmentStatuses",
                        principalColumn: "ShipmentStatusId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Shipments_Trackings_TrackingId",
                        column: x => x.TrackingId,
                        principalTable: "Trackings",
                        principalColumn: "TrackingId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Shipments_Transportations_TransportationId",
                        column: x => x.TransportationId,
                        principalTable: "Transportations",
                        principalColumn: "TransportationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Routes",
                columns: table => new
                {
                    RouteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GlobalLocationId = table.Column<int>(type: "int", nullable: false),
                    StopType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AddressId = table.Column<int>(type: "int", nullable: false),
                    Sequence = table.Column<int>(type: "int", nullable: false),
                    State = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AppointmentNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AppointmentId = table.Column<int>(type: "int", nullable: false),
                    OriginalAppointmentId = table.Column<int>(type: "int", nullable: false),
                    ShipmentAttributeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Routes", x => x.RouteId);
                    table.ForeignKey(
                        name: "FK_Routes_Addresses_AddressId",
                        column: x => x.AddressId,
                        principalTable: "Addresses",
                        principalColumn: "AddressId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Routes_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "AppointmentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Routes_Appointments_OriginalAppointmentId",
                        column: x => x.OriginalAppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "AppointmentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Routes_ShipmentAttributes_ShipmentAttributeId",
                        column: x => x.ShipmentAttributeId,
                        principalTable: "ShipmentAttributes",
                        principalColumn: "ShipmentAttributeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ModeInfos",
                columns: table => new
                {
                    ModeInfoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SegmentId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ContainerNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BookingNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Mode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ServiceType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MasterBillOfLading = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TotalLinearFeet = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SteampShipLineId = table.Column<int>(type: "int", nullable: false),
                    IntegrationMetadataId = table.Column<int>(type: "int", nullable: false),
                    PaymentTermId = table.Column<int>(type: "int", nullable: false),
                    TotalSegmentValueId = table.Column<int>(type: "int", nullable: false),
                    ShipmentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModeInfos", x => x.ModeInfoId);
                    table.ForeignKey(
                        name: "FK_ModeInfos_IntegrationMetadatas_IntegrationMetadataId",
                        column: x => x.IntegrationMetadataId,
                        principalTable: "IntegrationMetadatas",
                        principalColumn: "IntegrationMetadataId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ModeInfos_PaymentTerms_PaymentTermId",
                        column: x => x.PaymentTermId,
                        principalTable: "PaymentTerms",
                        principalColumn: "PaymentTermId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ModeInfos_Shipments_ShipmentId",
                        column: x => x.ShipmentId,
                        principalTable: "Shipments",
                        principalColumn: "ShipmentId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ModeInfos_SteamShipLines_SteampShipLineId",
                        column: x => x.SteampShipLineId,
                        principalTable: "SteamShipLines",
                        principalColumn: "SteamShipLineId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ModeInfos_TotalSegmentValues_TotalSegmentValueId",
                        column: x => x.TotalSegmentValueId,
                        principalTable: "TotalSegmentValues",
                        principalColumn: "TotalSegmentValueId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderShipments",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ShipmentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderShipments", x => new { x.OrderId, x.ShipmentId });
                    table.ForeignKey(
                        name: "FK_OrderShipments_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderShipments_Shipments_ShipmentId",
                        column: x => x.ShipmentId,
                        principalTable: "Shipments",
                        principalColumn: "ShipmentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderRoutes",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    RouteId = table.Column<int>(type: "int", nullable: false),
                    OrderRouteId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderRoutes", x => new { x.OrderId, x.RouteId });
                    table.ForeignKey(
                        name: "FK_OrderRoutes_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderRoutes_Routes_RouteId",
                        column: x => x.RouteId,
                        principalTable: "Routes",
                        principalColumn: "RouteId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_AccountDetailId",
                table: "Accounts",
                column: "AccountDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_Addresses_CarrierId",
                table: "Addresses",
                column: "CarrierId");

            migrationBuilder.CreateIndex(
                name: "IX_Addresses_ContactInfoId",
                table: "Addresses",
                column: "ContactInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_Addresses_CountryId",
                table: "Addresses",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Addresses_CustomerId",
                table: "Addresses",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Addresses_FactorId",
                table: "Addresses",
                column: "FactorId");

            migrationBuilder.CreateIndex(
                name: "IX_AllowedCurrencies_CarrierId",
                table: "AllowedCurrencies",
                column: "CarrierId");

            migrationBuilder.CreateIndex(
                name: "IX_AllowedCurrencies_CustomerId",
                table: "AllowedCurrencies",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_AllowedCurrencies_Key",
                table: "AllowedCurrencies",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AllowedCurrencies_Value",
                table: "AllowedCurrencies",
                column: "Value",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AppFiles_DocumentId",
                table: "AppFiles",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_AppFiles_MessageId",
                table: "AppFiles",
                column: "MessageId");

            migrationBuilder.CreateIndex(
                name: "IX_AppFiles_UserId",
                table: "AppFiles",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentAttribute_CarrierId",
                table: "AppointmentAttribute",
                column: "CarrierId");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentAttribute_DirectionId",
                table: "AppointmentAttribute",
                column: "DirectionId");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentAttribute_EquipmentId",
                table: "AppointmentAttribute",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentRanges_FromShipmentDateId",
                table: "AppointmentRanges",
                column: "FromShipmentDateId");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentRanges_ToShipmentDateId",
                table: "AppointmentRanges",
                column: "ToShipmentDateId");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentServices_AppointmentAttributeId",
                table: "AppointmentServices",
                column: "AppointmentAttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_AccountId",
                table: "Assets",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_EquipmentId",
                table: "Assets",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_LicenseId",
                table: "Assets",
                column: "LicenseId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_MovementStatusId",
                table: "Assets",
                column: "MovementStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_ShipmentId",
                table: "Assets",
                column: "ShipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_TrackingId",
                table: "Assets",
                column: "TrackingId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_VehicleInfoId",
                table: "Assets",
                column: "VehicleInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_Billings_AddressId",
                table: "Billings",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_Billings_BillingAddressId",
                table: "Billings",
                column: "BillingAddressId");

            migrationBuilder.CreateIndex(
                name: "IX_Billings_BillingContactId",
                table: "Billings",
                column: "BillingContactId");

            migrationBuilder.CreateIndex(
                name: "IX_Billings_BillingEmailId",
                table: "Billings",
                column: "BillingEmailId");

            migrationBuilder.CreateIndex(
                name: "IX_Billings_BillingPhoneId",
                table: "Billings",
                column: "BillingPhoneId");

            migrationBuilder.CreateIndex(
                name: "IX_Billings_CustomerId",
                table: "Billings",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Billings_PaymentTermId",
                table: "Billings",
                column: "PaymentTermId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessClaims_ContactInfoId",
                table: "BusinessClaims",
                column: "ContactInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_CarrierContacts_CarrierId",
                table: "CarrierContacts",
                column: "CarrierId");

            migrationBuilder.CreateIndex(
                name: "IX_CarrierContacts_ContactInfoId",
                table: "CarrierContacts",
                column: "ContactInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_CarrierModes_CarrierId",
                table: "CarrierModes",
                column: "CarrierId");

            migrationBuilder.CreateIndex(
                name: "IX_Carriers_AuthorityId",
                table: "Carriers",
                column: "AuthorityId");

            migrationBuilder.CreateIndex(
                name: "IX_Carriers_BillingId",
                table: "Carriers",
                column: "BillingId");

            migrationBuilder.CreateIndex(
                name: "IX_Carriers_CarrierStatusId",
                table: "Carriers",
                column: "CarrierStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Carriers_ClaimId",
                table: "Carriers",
                column: "ClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_Carriers_CreatedById",
                table: "Carriers",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Carriers_ParentAccountId",
                table: "Carriers",
                column: "ParentAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Carriers_RoutingSequenceId",
                table: "Carriers",
                column: "RoutingSequenceId");

            migrationBuilder.CreateIndex(
                name: "IX_Carriers_UpdatedById",
                table: "Carriers",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CarrierServices_CarrierId",
                table: "CarrierServices",
                column: "CarrierId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatRoomUsers_ChatRoomId",
                table: "ChatRoomUsers",
                column: "ChatRoomId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatRoomUsers_UserId",
                table: "ChatRoomUsers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_UserId",
                table: "Comments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Commissions_CommissionUserId",
                table: "Commissions",
                column: "CommissionUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Commissions_CustomerId",
                table: "Commissions",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactInfos_CreatedById",
                table: "ContactInfos",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ContactInfos_UpdatedById",
                table: "ContactInfos",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ContactOwner_ContactInfoId",
                table: "ContactOwner",
                column: "ContactInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_Contributors_ShipmentId",
                table: "Contributors",
                column: "ShipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_CostLineItems_CostId",
                table: "CostLineItems",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_CostLineItems_OwnerRequestId",
                table: "CostLineItems",
                column: "OwnerRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_CostLineItems_ReceiverQuoteId",
                table: "CostLineItems",
                column: "ReceiverQuoteId");

            migrationBuilder.CreateIndex(
                name: "IX_CreditSupplierReferences_CustomerCreditApplicationId",
                table: "CreditSupplierReferences",
                column: "CustomerCreditApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerContacts_ContactInfoId",
                table: "CustomerContacts",
                column: "ContactInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerContacts_CustomerId",
                table: "CustomerContacts",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerCreditApplications_CreatedById",
                table: "CustomerCreditApplications",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerCreditApplications_CustomerCreditStatusId",
                table: "CustomerCreditApplications",
                column: "CustomerCreditStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerCreditApplications_CustomerId",
                table: "CustomerCreditApplications",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerCreditApplications_DocumentId",
                table: "CustomerCreditApplications",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerCreditApplications_UpdatedById",
                table: "CustomerCreditApplications",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerCustomerRoles_CustomerRoleId",
                table: "CustomerCustomerRoles",
                column: "CustomerRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerGroups_GroupId",
                table: "CustomerGroups",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_CreatedById",
                table: "Customers",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_CustomerStatusId",
                table: "Customers",
                column: "CustomerStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_ParentAccountId",
                table: "Customers",
                column: "ParentAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_UpdatedById",
                table: "Customers",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Deductions_OrderId",
                table: "Deductions",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Deliveries_LocationId",
                table: "Deliveries",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryDates_DeliveryId",
                table: "DeliveryDates",
                column: "DeliveryId");

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryLocations_LocationId",
                table: "DeliveryLocations",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Destinations_AddressId",
                table: "Destinations",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_Destinations_LastFreeDayId",
                table: "Destinations",
                column: "LastFreeDayId");

            migrationBuilder.CreateIndex(
                name: "IX_Destinations_ShipmentDateId",
                table: "Destinations",
                column: "ShipmentDateId");

            migrationBuilder.CreateIndex(
                name: "IX_Devices_AssetId",
                table: "Devices",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentInstances_CreatedById",
                table: "DocumentInstances",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentInstances_DocumentTemplateId",
                table: "DocumentInstances",
                column: "DocumentTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentInstances_FileId",
                table: "DocumentInstances",
                column: "FileId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentInstances_UpdatedById",
                table: "DocumentInstances",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentInstances_UserId",
                table: "DocumentInstances",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_DocTypeId",
                table: "Documents",
                column: "DocTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_UserId",
                table: "Documents",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentTemplates_CreatedById",
                table: "DocumentTemplates",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentTemplates_UpdatedById",
                table: "DocumentTemplates",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Drivers_ContactInfoId",
                table: "Drivers",
                column: "ContactInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_Drivers_InvitationId",
                table: "Drivers",
                column: "InvitationId");

            migrationBuilder.CreateIndex(
                name: "IX_Emails_AccountDetailId",
                table: "Emails",
                column: "AccountDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_Emails_CarrierId",
                table: "Emails",
                column: "CarrierId");

            migrationBuilder.CreateIndex(
                name: "IX_Emails_ContactInfoId",
                table: "Emails",
                column: "ContactInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_Emails_CustomerId",
                table: "Emails",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Emails_FactorId",
                table: "Emails",
                column: "FactorId");

            migrationBuilder.CreateIndex(
                name: "IX_Emails_RoutingSequenceId",
                table: "Emails",
                column: "RoutingSequenceId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentAttributes_TemperatureId",
                table: "EquipmentAttributes",
                column: "TemperatureId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentAttributes_WeightId",
                table: "EquipmentAttributes",
                column: "WeightId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_CarrierId",
                table: "Equipments",
                column: "CarrierId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_EquipmentAttributeId",
                table: "Equipments",
                column: "EquipmentAttributeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_OfferId",
                table: "Equipments",
                column: "OfferId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_OrderId",
                table: "Equipments",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_ShipmentId",
                table: "Equipments",
                column: "ShipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Factors_ContactId",
                table: "Factors",
                column: "ContactId");

            migrationBuilder.CreateIndex(
                name: "IX_Factors_ContactOwnerId",
                table: "Factors",
                column: "ContactOwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Factors_FactorStatusId",
                table: "Factors",
                column: "FactorStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Factors_ParentAccountId",
                table: "Factors",
                column: "ParentAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Fees_PaymentId",
                table: "Fees",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_FlexAttributes_AccountId",
                table: "FlexAttributes",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_FlexAttributes_FieldId",
                table: "FlexAttributes",
                column: "FieldId");

            migrationBuilder.CreateIndex(
                name: "IX_FlexAttributes_OrderId",
                table: "FlexAttributes",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalRoutes_AppointmentId",
                table: "GlobalRoutes",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalRoutes_ExpectedDwellTimeId",
                table: "GlobalRoutes",
                column: "ExpectedDwellTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalRoutes_FragmentDistanceId",
                table: "GlobalRoutes",
                column: "FragmentDistanceId");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalRoutes_LayoverTimeId",
                table: "GlobalRoutes",
                column: "LayoverTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalRoutes_OriginalAppointmentDateId",
                table: "GlobalRoutes",
                column: "OriginalAppointmentDateId");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalRoutes_PlannedAppointmentDateId",
                table: "GlobalRoutes",
                column: "PlannedAppointmentDateId");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalRoutes_PlannedDateId",
                table: "GlobalRoutes",
                column: "PlannedDateId");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalRoutes_ShipmentAttributeId",
                table: "GlobalRoutes",
                column: "ShipmentAttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalRoutes_ShipmentId",
                table: "GlobalRoutes",
                column: "ShipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalRoutes_StopLevelFragmentDistanceId",
                table: "GlobalRoutes",
                column: "StopLevelFragmentDistanceId");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalRoutes_TransportationId",
                table: "GlobalRoutes",
                column: "TransportationId");

            migrationBuilder.CreateIndex(
                name: "IX_Groups_ShipmentId",
                table: "Groups",
                column: "ShipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_HoldCodeVariants_HoldCodeId",
                table: "HoldCodeVariants",
                column: "HoldCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_HoldCodeVariants_InventoryId",
                table: "HoldCodeVariants",
                column: "InventoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Holds_CreatedAtId",
                table: "Holds",
                column: "CreatedAtId");

            migrationBuilder.CreateIndex(
                name: "IX_Holds_ModeInfoId",
                table: "Holds",
                column: "ModeInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_Holds_ResolvedAtId",
                table: "Holds",
                column: "ResolvedAtId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentDocuments_ReasonId",
                table: "IncidentDocuments",
                column: "ReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentDocuments_TaskId",
                table: "IncidentDocuments",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_IncidentDocumentId",
                table: "Incidents",
                column: "IncidentDocumentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Insurances_CarrierId",
                table: "Insurances",
                column: "CarrierId");

            migrationBuilder.CreateIndex(
                name: "IX_IntegrationMetadatas_DestinationId",
                table: "IntegrationMetadatas",
                column: "DestinationId");

            migrationBuilder.CreateIndex(
                name: "IX_IntegrationMetadataShipmentDates_ShipmentDateId",
                table: "IntegrationMetadataShipmentDates",
                column: "ShipmentDateId");

            migrationBuilder.CreateIndex(
                name: "IX_Inventories_CustomerId",
                table: "Inventories",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Inventories_LocationId",
                table: "Inventories",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Inventories_ProductId",
                table: "Inventories",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryDates_InventoryId",
                table: "InventoryDates",
                column: "InventoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_DocumentId",
                table: "Invoices",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_OrderId",
                table: "Invoices",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_LastEtaDetails_GpsId",
                table: "LastEtaDetails",
                column: "GpsId");

            migrationBuilder.CreateIndex(
                name: "IX_LateThresholds_ApproachingThresholdId",
                table: "LateThresholds",
                column: "ApproachingThresholdId");

            migrationBuilder.CreateIndex(
                name: "IX_LateThresholds_RunningThresholdId",
                table: "LateThresholds",
                column: "RunningThresholdId");

            migrationBuilder.CreateIndex(
                name: "IX_Links_TaskId",
                table: "Links",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_Loads_CustomerId",
                table: "Loads",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Loads_ShipmentId",
                table: "Loads",
                column: "ShipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationInfos_AppointmentId",
                table: "LocationInfos",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationInfos_LocationId",
                table: "LocationInfos",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_ContactInfoId",
                table: "Locations",
                column: "ContactInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_CreatedById",
                table: "Locations",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_OfferId",
                table: "Locations",
                column: "OfferId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_ShipmentStatusId",
                table: "Locations",
                column: "ShipmentStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_UpdatedById",
                table: "Locations",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_LtlShipmentServices_OrderId",
                table: "LtlShipmentServices",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Measurements_VINId",
                table: "Measurements",
                column: "VINId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ChatRoomId",
                table: "Messages",
                column: "ChatRoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_SenderId",
                table: "Messages",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_ModeInfos_IntegrationMetadataId",
                table: "ModeInfos",
                column: "IntegrationMetadataId");

            migrationBuilder.CreateIndex(
                name: "IX_ModeInfos_PaymentTermId",
                table: "ModeInfos",
                column: "PaymentTermId");

            migrationBuilder.CreateIndex(
                name: "IX_ModeInfos_ShipmentId",
                table: "ModeInfos",
                column: "ShipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ModeInfos_SteampShipLineId",
                table: "ModeInfos",
                column: "SteampShipLineId");

            migrationBuilder.CreateIndex(
                name: "IX_ModeInfos_TotalSegmentValueId",
                table: "ModeInfos",
                column: "TotalSegmentValueId");

            migrationBuilder.CreateIndex(
                name: "IX_Notes_AppointmentAttributeId",
                table: "Notes",
                column: "AppointmentAttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_Notes_UserId",
                table: "Notes",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OfferContacts_AccountDetailId",
                table: "OfferContacts",
                column: "AccountDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_OfferContacts_CarrierId",
                table: "OfferContacts",
                column: "CarrierId");

            migrationBuilder.CreateIndex(
                name: "IX_OfferContacts_ContactInfoId",
                table: "OfferContacts",
                column: "ContactInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_AccountDetailId",
                table: "Offers",
                column: "AccountDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_CommentId",
                table: "Offers",
                column: "CommentId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_CreatedBy",
                table: "Offers",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_CurrencyId",
                table: "Offers",
                column: "CurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_DeliveryDateId",
                table: "Offers",
                column: "DeliveryDateId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_DestinationId",
                table: "Offers",
                column: "DestinationId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_OriginId",
                table: "Offers",
                column: "OriginId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_PickUpDateId",
                table: "Offers",
                column: "PickUpDateId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_RejectionId",
                table: "Offers",
                column: "RejectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_TransportationId",
                table: "Offers",
                column: "TransportationId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_WithdrawalId",
                table: "Offers",
                column: "WithdrawalId");

            migrationBuilder.CreateIndex(
                name: "IX_OfferServices_OfferId",
                table: "OfferServices",
                column: "OfferId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderCosts_CostId",
                table: "OrderCosts",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDocuments_DocumentId",
                table: "OrderDocuments",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderProducts_OrderId",
                table: "OrderProducts",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderProducts_ProductId",
                table: "OrderProducts",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderProducts_ShipperVendorCustomerId",
                table: "OrderProducts",
                column: "ShipperVendorCustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderRoutes_RouteId",
                table: "OrderRoutes",
                column: "RouteId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_AppointmentAttributeId",
                table: "Orders",
                column: "AppointmentAttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_BuyerCustomerId",
                table: "Orders",
                column: "BuyerCustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CarrierGlobalRouteId",
                table: "Orders",
                column: "CarrierGlobalRouteId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CarrierId",
                table: "Orders",
                column: "CarrierId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CreatedById",
                table: "Orders",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerGlobalRouteId",
                table: "Orders",
                column: "CustomerGlobalRouteId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_DeliveryId",
                table: "Orders",
                column: "DeliveryId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_DestinationId",
                table: "Orders",
                column: "DestinationId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_GrowerCustomerId",
                table: "Orders",
                column: "GrowerCustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_LaneId",
                table: "Orders",
                column: "LaneId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OfferId",
                table: "Orders",
                column: "OfferId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderStatusId",
                table: "Orders",
                column: "OrderStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OriginId",
                table: "Orders",
                column: "OriginId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_PickUpId",
                table: "Orders",
                column: "PickUpId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_TransportationId",
                table: "Orders",
                column: "TransportationId",
                unique: true,
                filter: "[TransportationId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UpdatedById",
                table: "Orders",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_OrderShipments_ShipmentId",
                table: "OrderShipments",
                column: "ShipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderStatusHistories_CreatedById",
                table: "OrderStatusHistories",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_OrderStatusHistories_OrderId",
                table: "OrderStatusHistories",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderStatusHistories_OrderStatusId",
                table: "OrderStatusHistories",
                column: "OrderStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderStatusHistories_UpdatedById",
                table: "OrderStatusHistories",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_OriginalAppointmentDates_AppointmentId",
                table: "OriginalAppointmentDates",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Origins_AddressId",
                table: "Origins",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_Packages_PackageValueId",
                table: "Packages",
                column: "PackageValueId");

            migrationBuilder.CreateIndex(
                name: "IX_Packages_PackageVolumeId",
                table: "Packages",
                column: "PackageVolumeId");

            migrationBuilder.CreateIndex(
                name: "IX_Packages_TemperatureId",
                table: "Packages",
                column: "TemperatureId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentMethods_AddressId",
                table: "PaymentMethods",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentMethods_CarrierId",
                table: "PaymentMethods",
                column: "CarrierId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentMethods_FactorId",
                table: "PaymentMethods",
                column: "FactorId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_InvoiceId",
                table: "Payments",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_OrderId",
                table: "Payments",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_PaymentMethodId",
                table: "Payments",
                column: "PaymentMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_PaymentStatusId",
                table: "Payments",
                column: "PaymentStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_PaymentTermId",
                table: "Payments",
                column: "PaymentTermId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTerms_CarrierId",
                table: "PaymentTerms",
                column: "CarrierId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTerms_PaymentMethodId",
                table: "PaymentTerms",
                column: "PaymentMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_Phones_CarrierId",
                table: "Phones",
                column: "CarrierId");

            migrationBuilder.CreateIndex(
                name: "IX_Phones_ContactInfoId",
                table: "Phones",
                column: "ContactInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_Phones_CountryId",
                table: "Phones",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Phones_CustomerId",
                table: "Phones",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Phones_FactorId",
                table: "Phones",
                column: "FactorId");

            migrationBuilder.CreateIndex(
                name: "IX_PickUpDates_PickUpId",
                table: "PickUpDates",
                column: "PickUpId");

            migrationBuilder.CreateIndex(
                name: "IX_PickUpLocations_LocationId",
                table: "PickUpLocations",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_PickUps_LocationId",
                table: "PickUps",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_PlannedAppointmentDates_AppointmentRangeId",
                table: "PlannedAppointmentDates",
                column: "AppointmentRangeId");

            migrationBuilder.CreateIndex(
                name: "IX_PlannedDates_AppointmentId",
                table: "PlannedDates",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductAttributes_AttributeId",
                table: "ProductAttributes",
                column: "AttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductDeliveryLocations_DeliveryLocationId",
                table: "ProductDeliveryLocations",
                column: "DeliveryLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductDetails_PackageId",
                table: "ProductDetails",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductDetails_ProductId",
                table: "ProductDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductDocuments_DocumentId",
                table: "ProductDocuments",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductNotes_NoteId",
                table: "ProductNotes",
                column: "NoteId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductPackages_PackageId",
                table: "ProductPackages",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductPickUpLocations_PickUpLocationId",
                table: "ProductPickUpLocations",
                column: "PickUpLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CountryId",
                table: "Products",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CreatedById",
                table: "Products",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ProductStatusId",
                table: "Products",
                column: "ProductStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_UpdatedById",
                table: "Products",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Products_WeightId",
                table: "Products",
                column: "WeightId");

            migrationBuilder.CreateIndex(
                name: "IX_Quantities_HoldCodeVariantId",
                table: "Quantities",
                column: "HoldCodeVariantId");

            migrationBuilder.CreateIndex(
                name: "IX_Quotes_CreatedBy",
                table: "Quotes",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Quotes_OfferId",
                table: "Quotes",
                column: "OfferId");

            migrationBuilder.CreateIndex(
                name: "IX_Quotes_OwnerRequestId",
                table: "Quotes",
                column: "OwnerRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Quotes_ReceiverQuoteId",
                table: "Quotes",
                column: "ReceiverQuoteId");

            migrationBuilder.CreateIndex(
                name: "IX_RateRangesTypes_RateRangeId",
                table: "RateRangesTypes",
                column: "RateRangeId");

            migrationBuilder.CreateIndex(
                name: "IX_RejectionReasons_RejectionId",
                table: "RejectionReasons",
                column: "RejectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Reminders_TaskId",
                table: "Reminders",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportExecutionLogs_CreatedById",
                table: "ReportExecutionLogs",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ReportExecutionLogs_ExecutedById",
                table: "ReportExecutionLogs",
                column: "ExecutedById");

            migrationBuilder.CreateIndex(
                name: "IX_ReportExecutionLogs_ReportId",
                table: "ReportExecutionLogs",
                column: "ReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportExecutionLogs_UpdatedById",
                table: "ReportExecutionLogs",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ReportFilters_ReportId",
                table: "ReportFilters",
                column: "ReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportPermissions_ReportId",
                table: "ReportPermissions",
                column: "ReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportPermissions_UserId",
                table: "ReportPermissions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_CreatedById",
                table: "Reports",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_UpdatedById",
                table: "Reports",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ReportTemplates_CreatedById",
                table: "ReportTemplates",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ReportTemplates_FileId",
                table: "ReportTemplates",
                column: "FileId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportTemplates_ReportId",
                table: "ReportTemplates",
                column: "ReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportTemplates_UpdatedById",
                table: "ReportTemplates",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ReportVersions_CreatedById",
                table: "ReportVersions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ReportVersions_ReportId",
                table: "ReportVersions",
                column: "ReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportVersions_UpdatedById",
                table: "ReportVersions",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Routes_AddressId",
                table: "Routes",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_Routes_AppointmentId",
                table: "Routes",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Routes_OriginalAppointmentId",
                table: "Routes",
                column: "OriginalAppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Routes_ShipmentAttributeId",
                table: "Routes",
                column: "ShipmentAttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_RoutingGuides_AuthorId",
                table: "RoutingGuides",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_RoutingGuides_CustomerId",
                table: "RoutingGuides",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_RoutingGuides_DestinationId",
                table: "RoutingGuides",
                column: "DestinationId");

            migrationBuilder.CreateIndex(
                name: "IX_RoutingGuides_EquipmentId",
                table: "RoutingGuides",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_RoutingGuides_OriginId",
                table: "RoutingGuides",
                column: "OriginId");

            migrationBuilder.CreateIndex(
                name: "IX_RoutingGuides_RateRangeId",
                table: "RoutingGuides",
                column: "RateRangeId");

            migrationBuilder.CreateIndex(
                name: "IX_RoutingGuides_RoutingStatusId",
                table: "RoutingGuides",
                column: "RoutingStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_RoutingSequences_RoutingGuideId",
                table: "RoutingSequences",
                column: "RoutingGuideId");

            migrationBuilder.CreateIndex(
                name: "IX_RunningLates_LateThresholdId",
                table: "RunningLates",
                column: "LateThresholdId");

            migrationBuilder.CreateIndex(
                name: "IX_RunningLates_NextLocationId",
                table: "RunningLates",
                column: "NextLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_SCACs_CarrierId",
                table: "SCACs",
                column: "CarrierId");

            migrationBuilder.CreateIndex(
                name: "IX_ShipmentAttributes_ArrivalShipmentDateId",
                table: "ShipmentAttributes",
                column: "ArrivalShipmentDateId");

            migrationBuilder.CreateIndex(
                name: "IX_ShipmentAttributes_DepartedShipmentDateId",
                table: "ShipmentAttributes",
                column: "DepartedShipmentDateId");

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_LaneId",
                table: "Shipments",
                column: "LaneId");

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_MarginId",
                table: "Shipments",
                column: "MarginId");

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_OrderId",
                table: "Shipments",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_ShipmentEndDateId",
                table: "Shipments",
                column: "ShipmentEndDateId");

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_ShipmentStartDateId",
                table: "Shipments",
                column: "ShipmentStartDateId");

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_ShipmentStatusId",
                table: "Shipments",
                column: "ShipmentStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_TrackingId",
                table: "Shipments",
                column: "TrackingId");

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_TransportationId",
                table: "Shipments",
                column: "TransportationId");

            migrationBuilder.CreateIndex(
                name: "IX_ShipmentStartDates_ShipmentStatusId",
                table: "ShipmentStartDates",
                column: "ShipmentStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ShipmentStatuses_RunningLateId",
                table: "ShipmentStatuses",
                column: "RunningLateId");

            migrationBuilder.CreateIndex(
                name: "IX_Tags_OfferId",
                table: "Tags",
                column: "OfferId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskFollowers_UserId",
                table: "TaskFollowers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_AssigneeId",
                table: "Tasks",
                column: "AssigneeId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_CreatedById",
                table: "Tasks",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Temperatures_TemperatureStatusId",
                table: "Temperatures",
                column: "TemperatureStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Trackings_AddressId",
                table: "Trackings",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_Trackings_LastEtaDetailId",
                table: "Trackings",
                column: "LastEtaDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_Trackings_RouteStepId",
                table: "Trackings",
                column: "RouteStepId");

            migrationBuilder.CreateIndex(
                name: "IX_Transportations_CarrierId",
                table: "Transportations",
                column: "CarrierId");

            migrationBuilder.CreateIndex(
                name: "IX_Transportations_CreatedById",
                table: "Transportations",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Transportations_UpdatedById",
                table: "Transportations",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_UserGroups_GroupId",
                table: "UserGroups",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_UserGroups_PermissionId",
                table: "UserGroups",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_UserGroups_RoutingGuideId",
                table: "UserGroups",
                column: "RoutingGuideId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_AppointmentAttributeId",
                table: "Users",
                column: "AppointmentAttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_ContactInfoId",
                table: "Users",
                column: "ContactInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_CreatedById",
                table: "Users",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UpdatedById",
                table: "Users",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Values_CurrencyId",
                table: "Values",
                column: "CurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_Variants_InventoryId",
                table: "Variants",
                column: "InventoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Variants_WeightId",
                table: "Variants",
                column: "WeightId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleInfos_VINId",
                table: "VehicleInfos",
                column: "VINId");

            migrationBuilder.CreateIndex(
                name: "IX_Vendors_ContactInfoId",
                table: "Vendors",
                column: "ContactInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_VINs_MonetaryValueId",
                table: "VINs",
                column: "MonetaryValueId");

            migrationBuilder.CreateIndex(
                name: "IX_Volumes_UnitId",
                table: "Volumes",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Weights_HoldCodeVariantId",
                table: "Weights",
                column: "HoldCodeVariantId");

            migrationBuilder.CreateIndex(
                name: "IX_Weights_PackageId",
                table: "Weights",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_WithdrawalReason_WithdrawalId",
                table: "WithdrawalReason",
                column: "WithdrawalId");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Carriers_CarrierId",
                table: "Addresses",
                column: "CarrierId",
                principalTable: "Carriers",
                principalColumn: "CarrierId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_ContactInfos_ContactInfoId",
                table: "Addresses",
                column: "ContactInfoId",
                principalTable: "ContactInfos",
                principalColumn: "ContactInfoId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Customers_CustomerId",
                table: "Addresses",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Factors_FactorId",
                table: "Addresses",
                column: "FactorId",
                principalTable: "Factors",
                principalColumn: "FactorId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AllowedCurrencies_Carriers_CarrierId",
                table: "AllowedCurrencies",
                column: "CarrierId",
                principalTable: "Carriers",
                principalColumn: "CarrierId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AllowedCurrencies_Customers_CustomerId",
                table: "AllowedCurrencies",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppFiles_Documents_DocumentId",
                table: "AppFiles",
                column: "DocumentId",
                principalTable: "Documents",
                principalColumn: "DocumentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppFiles_Messages_MessageId",
                table: "AppFiles",
                column: "MessageId",
                principalTable: "Messages",
                principalColumn: "MessageId");

            migrationBuilder.AddForeignKey(
                name: "FK_AppFiles_Users_UserId",
                table: "AppFiles",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppointmentAttribute_Carriers_CarrierId",
                table: "AppointmentAttribute",
                column: "CarrierId",
                principalTable: "Carriers",
                principalColumn: "CarrierId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AppointmentAttribute_Equipments_EquipmentId",
                table: "AppointmentAttribute",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "EquipmentId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AppointmentRanges_ShipmentStartDates_FromShipmentDateId",
                table: "AppointmentRanges",
                column: "FromShipmentDateId",
                principalTable: "ShipmentStartDates",
                principalColumn: "ShipmentStartDateId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AppointmentRanges_ShipmentStartDates_ToShipmentDateId",
                table: "AppointmentRanges",
                column: "ToShipmentDateId",
                principalTable: "ShipmentStartDates",
                principalColumn: "ShipmentStartDateId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Equipments_EquipmentId",
                table: "Assets",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "EquipmentId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Shipments_ShipmentId",
                table: "Assets",
                column: "ShipmentId",
                principalTable: "Shipments",
                principalColumn: "ShipmentId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Billings_CustomerContacts_BillingContactId",
                table: "Billings",
                column: "BillingContactId",
                principalTable: "CustomerContacts",
                principalColumn: "CustomerContactId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Billings_Customers_CustomerId",
                table: "Billings",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Billings_Emails_BillingEmailId",
                table: "Billings",
                column: "BillingEmailId",
                principalTable: "Emails",
                principalColumn: "EmailId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Billings_PaymentTerms_PaymentTermId",
                table: "Billings",
                column: "PaymentTermId",
                principalTable: "PaymentTerms",
                principalColumn: "PaymentTermId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Billings_Phones_BillingPhoneId",
                table: "Billings",
                column: "BillingPhoneId",
                principalTable: "Phones",
                principalColumn: "PhoneId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BusinessClaims_ContactInfos_ContactInfoId",
                table: "BusinessClaims",
                column: "ContactInfoId",
                principalTable: "ContactInfos",
                principalColumn: "ContactInfoId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CarrierContacts_Carriers_CarrierId",
                table: "CarrierContacts",
                column: "CarrierId",
                principalTable: "Carriers",
                principalColumn: "CarrierId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CarrierContacts_ContactInfos_ContactInfoId",
                table: "CarrierContacts",
                column: "ContactInfoId",
                principalTable: "ContactInfos",
                principalColumn: "ContactInfoId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CarrierModes_Carriers_CarrierId",
                table: "CarrierModes",
                column: "CarrierId",
                principalTable: "Carriers",
                principalColumn: "CarrierId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Carriers_RoutingSequences_RoutingSequenceId",
                table: "Carriers",
                column: "RoutingSequenceId",
                principalTable: "RoutingSequences",
                principalColumn: "RoutingSequenceId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Carriers_Users_CreatedById",
                table: "Carriers",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Carriers_Users_UpdatedById",
                table: "Carriers",
                column: "UpdatedById",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChatRoomUsers_Users_UserId",
                table: "ChatRoomUsers",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Users_UserId",
                table: "Comments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Commissions_Customers_CustomerId",
                table: "Commissions",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContactInfos_Users_CreatedById",
                table: "ContactInfos",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContactInfos_Users_UpdatedById",
                table: "ContactInfos",
                column: "UpdatedById",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contributors_Shipments_ShipmentId",
                table: "Contributors",
                column: "ShipmentId",
                principalTable: "Shipments",
                principalColumn: "ShipmentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerGroups_Groups_GroupId",
                table: "CustomerGroups",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "GroupId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Deductions_Orders_OrderId",
                table: "Deductions",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "OrderId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Deliveries_Locations_LocationId",
                table: "Deliveries",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "LocationId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_DeliveryLocations_Locations_LocationId",
                table: "DeliveryLocations",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "LocationId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Destinations_ShipmentStartDates_ShipmentDateId",
                table: "Destinations",
                column: "ShipmentDateId",
                principalTable: "ShipmentStartDates",
                principalColumn: "ShipmentStartDateId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Emails_RoutingSequences_RoutingSequenceId",
                table: "Emails",
                column: "RoutingSequenceId",
                principalTable: "RoutingSequences",
                principalColumn: "RoutingSequenceId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentAttributes_Weights_WeightId",
                table: "EquipmentAttributes",
                column: "WeightId",
                principalTable: "Weights",
                principalColumn: "WeightId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_Offers_OfferId",
                table: "Equipments",
                column: "OfferId",
                principalTable: "Offers",
                principalColumn: "OfferId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_Orders_OrderId",
                table: "Equipments",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "OrderId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_Shipments_ShipmentId",
                table: "Equipments",
                column: "ShipmentId",
                principalTable: "Shipments",
                principalColumn: "ShipmentId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Fees_Payments_PaymentId",
                table: "Fees",
                column: "PaymentId",
                principalTable: "Payments",
                principalColumn: "PaymentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FlexAttributes_Orders_OrderId",
                table: "FlexAttributes",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "OrderId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GlobalRoutes_ShipmentAttributes_ShipmentAttributeId",
                table: "GlobalRoutes",
                column: "ShipmentAttributeId",
                principalTable: "ShipmentAttributes",
                principalColumn: "ShipmentAttributeId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GlobalRoutes_Shipments_ShipmentId",
                table: "GlobalRoutes",
                column: "ShipmentId",
                principalTable: "Shipments",
                principalColumn: "ShipmentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Groups_Shipments_ShipmentId",
                table: "Groups",
                column: "ShipmentId",
                principalTable: "Shipments",
                principalColumn: "ShipmentId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HoldCodeVariants_Inventories_InventoryId",
                table: "HoldCodeVariants",
                column: "InventoryId",
                principalTable: "Inventories",
                principalColumn: "InventoryId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Holds_ModeInfos_ModeInfoId",
                table: "Holds",
                column: "ModeInfoId",
                principalTable: "ModeInfos",
                principalColumn: "ModeInfoId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Holds_ShipmentStartDates_CreatedAtId",
                table: "Holds",
                column: "CreatedAtId",
                principalTable: "ShipmentStartDates",
                principalColumn: "ShipmentStartDateId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Holds_ShipmentStartDates_ResolvedAtId",
                table: "Holds",
                column: "ResolvedAtId",
                principalTable: "ShipmentStartDates",
                principalColumn: "ShipmentStartDateId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_IntegrationMetadataShipmentDates_ShipmentStartDates_ShipmentDateId",
                table: "IntegrationMetadataShipmentDates",
                column: "ShipmentDateId",
                principalTable: "ShipmentStartDates",
                principalColumn: "ShipmentStartDateId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Inventories_Locations_LocationId",
                table: "Inventories",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "LocationId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Orders_OrderId",
                table: "Invoices",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "OrderId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Loads_Shipments_ShipmentId",
                table: "Loads",
                column: "ShipmentId",
                principalTable: "Shipments",
                principalColumn: "ShipmentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LocationInfos_Locations_LocationId",
                table: "LocationInfos",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "LocationId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Offers_OfferId",
                table: "Locations",
                column: "OfferId",
                principalTable: "Offers",
                principalColumn: "OfferId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_ShipmentStatuses_ShipmentStatusId",
                table: "Locations",
                column: "ShipmentStatusId",
                principalTable: "ShipmentStatuses",
                principalColumn: "ShipmentStatusId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_AccountDetails_AccountDetailId",
                table: "Accounts");

            migrationBuilder.DropForeignKey(
                name: "FK_Emails_AccountDetails_AccountDetailId",
                table: "Emails");

            migrationBuilder.DropForeignKey(
                name: "FK_Offers_AccountDetails_AccountDetailId",
                table: "Offers");

            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Carriers_CarrierId",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_AppointmentAttribute_Carriers_CarrierId",
                table: "AppointmentAttribute");

            migrationBuilder.DropForeignKey(
                name: "FK_Emails_Carriers_CarrierId",
                table: "Emails");

            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_Carriers_CarrierId",
                table: "Equipments");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Carriers_CarrierId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentMethods_Carriers_CarrierId",
                table: "PaymentMethods");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentTerms_Carriers_CarrierId",
                table: "PaymentTerms");

            migrationBuilder.DropForeignKey(
                name: "FK_Phones_Carriers_CarrierId",
                table: "Phones");

            migrationBuilder.DropForeignKey(
                name: "FK_Transportations_Carriers_CarrierId",
                table: "Transportations");

            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_ContactInfos_ContactInfoId",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_ContactOwner_ContactInfos_ContactInfoId",
                table: "ContactOwner");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerContacts_ContactInfos_ContactInfoId",
                table: "CustomerContacts");

            migrationBuilder.DropForeignKey(
                name: "FK_Locations_ContactInfos_ContactInfoId",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_ContactInfos_ContactInfoId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Countries_CountryId",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Countries_CountryId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Customers_CustomerId",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerContacts_Customers_CustomerId",
                table: "CustomerContacts");

            migrationBuilder.DropForeignKey(
                name: "FK_Inventories_Customers_CustomerId",
                table: "Inventories");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Customers_BuyerCustomerId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Customers_GrowerCustomerId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Factors_FactorId",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Users_UserId",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Users_CreatedById",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Users_UpdatedById",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_Offers_Users_CreatedBy",
                table: "Offers");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Users_CreatedById",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Users_UpdatedById",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Users_CreatedById",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Users_UpdatedById",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Transportations_Users_CreatedById",
                table: "Transportations");

            migrationBuilder.DropForeignKey(
                name: "FK_Transportations_Users_UpdatedById",
                table: "Transportations");

            migrationBuilder.DropForeignKey(
                name: "FK_AppointmentAttribute_Directions_DirectionId",
                table: "AppointmentAttribute");

            migrationBuilder.DropForeignKey(
                name: "FK_AppointmentAttribute_Equipments_EquipmentId",
                table: "AppointmentAttribute");

            migrationBuilder.DropForeignKey(
                name: "FK_AppointmentRanges_ShipmentStartDates_FromShipmentDateId",
                table: "AppointmentRanges");

            migrationBuilder.DropForeignKey(
                name: "FK_AppointmentRanges_ShipmentStartDates_ToShipmentDateId",
                table: "AppointmentRanges");

            migrationBuilder.DropForeignKey(
                name: "FK_Destinations_ShipmentStartDates_ShipmentDateId",
                table: "Destinations");

            migrationBuilder.DropForeignKey(
                name: "FK_ShipmentAttributes_ShipmentStartDates_ArrivalShipmentDateId",
                table: "ShipmentAttributes");

            migrationBuilder.DropForeignKey(
                name: "FK_ShipmentAttributes_ShipmentStartDates_DepartedShipmentDateId",
                table: "ShipmentAttributes");

            migrationBuilder.DropForeignKey(
                name: "FK_Shipments_ShipmentStartDates_ShipmentEndDateId",
                table: "Shipments");

            migrationBuilder.DropForeignKey(
                name: "FK_Shipments_ShipmentStartDates_ShipmentStartDateId",
                table: "Shipments");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_AppointmentAttribute_AppointmentAttributeId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_GlobalRoutes_Shipments_ShipmentId",
                table: "GlobalRoutes");

            migrationBuilder.DropForeignKey(
                name: "FK_Destinations_Addresses_AddressId",
                table: "Destinations");

            migrationBuilder.DropForeignKey(
                name: "FK_Origins_Addresses_AddressId",
                table: "Origins");

            migrationBuilder.DropForeignKey(
                name: "FK_Deliveries_Locations_LocationId",
                table: "Deliveries");

            migrationBuilder.DropForeignKey(
                name: "FK_Inventories_Locations_LocationId",
                table: "Inventories");

            migrationBuilder.DropForeignKey(
                name: "FK_PickUps_Locations_LocationId",
                table: "PickUps");

            migrationBuilder.DropForeignKey(
                name: "FK_RunningLates_Locations_NextLocationId",
                table: "RunningLates");

            migrationBuilder.DropForeignKey(
                name: "FK_Packages_Temperatures_TemperatureId",
                table: "Packages");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Weights_WeightId",
                table: "Products");

            migrationBuilder.DropTable(
                name: "AllowedCurrencies");

            migrationBuilder.DropTable(
                name: "AppointmentServices");

            migrationBuilder.DropTable(
                name: "CarrierContacts");

            migrationBuilder.DropTable(
                name: "CarrierModes");

            migrationBuilder.DropTable(
                name: "CarrierServices");

            migrationBuilder.DropTable(
                name: "ChatRoomUsers");

            migrationBuilder.DropTable(
                name: "Commissions");

            migrationBuilder.DropTable(
                name: "Contributors");

            migrationBuilder.DropTable(
                name: "CostLineItems");

            migrationBuilder.DropTable(
                name: "Counters");

            migrationBuilder.DropTable(
                name: "CreditSupplierReferences");

            migrationBuilder.DropTable(
                name: "CustomerCustomerRoles");

            migrationBuilder.DropTable(
                name: "CustomerGroups");

            migrationBuilder.DropTable(
                name: "Deductions");

            migrationBuilder.DropTable(
                name: "Devices");

            migrationBuilder.DropTable(
                name: "Dimensions");

            migrationBuilder.DropTable(
                name: "DocumentInstances");

            migrationBuilder.DropTable(
                name: "Drivers");

            migrationBuilder.DropTable(
                name: "Fees");

            migrationBuilder.DropTable(
                name: "FlexAttributes");

            migrationBuilder.DropTable(
                name: "FreightClasses");

            migrationBuilder.DropTable(
                name: "Holds");

            migrationBuilder.DropTable(
                name: "Incidents");

            migrationBuilder.DropTable(
                name: "Insurances");

            migrationBuilder.DropTable(
                name: "IntegrationMetadataShipmentDates");

            migrationBuilder.DropTable(
                name: "InventoryDates");

            migrationBuilder.DropTable(
                name: "Links");

            migrationBuilder.DropTable(
                name: "Loads");

            migrationBuilder.DropTable(
                name: "LtlShipmentServices");

            migrationBuilder.DropTable(
                name: "Measurements");

            migrationBuilder.DropTable(
                name: "OfferContacts");

            migrationBuilder.DropTable(
                name: "OfferServices");

            migrationBuilder.DropTable(
                name: "OrderCosts");

            migrationBuilder.DropTable(
                name: "OrderDocuments");

            migrationBuilder.DropTable(
                name: "OrderProducts");

            migrationBuilder.DropTable(
                name: "OrderRoutes");

            migrationBuilder.DropTable(
                name: "OrderShipments");

            migrationBuilder.DropTable(
                name: "OrderStatusHistories");

            migrationBuilder.DropTable(
                name: "OrderTypes");

            migrationBuilder.DropTable(
                name: "ProductAttributes");

            migrationBuilder.DropTable(
                name: "ProductDeliveryLocations");

            migrationBuilder.DropTable(
                name: "ProductDetails");

            migrationBuilder.DropTable(
                name: "ProductDocuments");

            migrationBuilder.DropTable(
                name: "ProductNotes");

            migrationBuilder.DropTable(
                name: "ProductPackages");

            migrationBuilder.DropTable(
                name: "ProductPickUpLocations");

            migrationBuilder.DropTable(
                name: "QtyUnits");

            migrationBuilder.DropTable(
                name: "Quantities");

            migrationBuilder.DropTable(
                name: "Quotes");

            migrationBuilder.DropTable(
                name: "RateRangesTypes");

            migrationBuilder.DropTable(
                name: "RejectionReasons");

            migrationBuilder.DropTable(
                name: "Reminders");

            migrationBuilder.DropTable(
                name: "ReportExecutionLogs");

            migrationBuilder.DropTable(
                name: "ReportFilters");

            migrationBuilder.DropTable(
                name: "ReportPermissions");

            migrationBuilder.DropTable(
                name: "ReportTemplates");

            migrationBuilder.DropTable(
                name: "ReportVersions");

            migrationBuilder.DropTable(
                name: "SCACs");

            migrationBuilder.DropTable(
                name: "ShelfLives");

            migrationBuilder.DropTable(
                name: "ShipmentEndDates");

            migrationBuilder.DropTable(
                name: "ShipmentLocationTrackings");

            migrationBuilder.DropTable(
                name: "SpecialConditions");

            migrationBuilder.DropTable(
                name: "Tags");

            migrationBuilder.DropTable(
                name: "TaskFollowers");

            migrationBuilder.DropTable(
                name: "Traceabilities");

            migrationBuilder.DropTable(
                name: "UserConnections");

            migrationBuilder.DropTable(
                name: "UserGroups");

            migrationBuilder.DropTable(
                name: "Values");

            migrationBuilder.DropTable(
                name: "Variants");

            migrationBuilder.DropTable(
                name: "Vendors");

            migrationBuilder.DropTable(
                name: "Volumes");

            migrationBuilder.DropTable(
                name: "WithdrawalReason");

            migrationBuilder.DropTable(
                name: "CommissionUsers");

            migrationBuilder.DropTable(
                name: "CustomerCreditApplications");

            migrationBuilder.DropTable(
                name: "CustomerRoles");

            migrationBuilder.DropTable(
                name: "Assets");

            migrationBuilder.DropTable(
                name: "DocumentTemplates");

            migrationBuilder.DropTable(
                name: "Invations");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Fields");

            migrationBuilder.DropTable(
                name: "ModeInfos");

            migrationBuilder.DropTable(
                name: "IncidentDocuments");

            migrationBuilder.DropTable(
                name: "Costs");

            migrationBuilder.DropTable(
                name: "Routes");

            migrationBuilder.DropTable(
                name: "Attributes");

            migrationBuilder.DropTable(
                name: "DeliveryLocations");

            migrationBuilder.DropTable(
                name: "Notes");

            migrationBuilder.DropTable(
                name: "PickUpLocations");

            migrationBuilder.DropTable(
                name: "OwnerRequests");

            migrationBuilder.DropTable(
                name: "ReceiverQuotes");

            migrationBuilder.DropTable(
                name: "AppFiles");

            migrationBuilder.DropTable(
                name: "Reports");

            migrationBuilder.DropTable(
                name: "Groups");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "Units");

            migrationBuilder.DropTable(
                name: "CustomerCreditStatuses");

            migrationBuilder.DropTable(
                name: "Licenses");

            migrationBuilder.DropTable(
                name: "MovementStatuses");

            migrationBuilder.DropTable(
                name: "VehicleInfos");

            migrationBuilder.DropTable(
                name: "Invoices");

            migrationBuilder.DropTable(
                name: "PaymentStatuses");

            migrationBuilder.DropTable(
                name: "IntegrationMetadatas");

            migrationBuilder.DropTable(
                name: "SteamShipLines");

            migrationBuilder.DropTable(
                name: "TotalSegmentValues");

            migrationBuilder.DropTable(
                name: "Reasons");

            migrationBuilder.DropTable(
                name: "Tasks");

            migrationBuilder.DropTable(
                name: "Messages");

            migrationBuilder.DropTable(
                name: "VINs");

            migrationBuilder.DropTable(
                name: "Documents");

            migrationBuilder.DropTable(
                name: "ChatRooms");

            migrationBuilder.DropTable(
                name: "MonetaryValues");

            migrationBuilder.DropTable(
                name: "DocTypes");

            migrationBuilder.DropTable(
                name: "AccountDetails");

            migrationBuilder.DropTable(
                name: "Carriers");

            migrationBuilder.DropTable(
                name: "Billings");

            migrationBuilder.DropTable(
                name: "BusinessClaims");

            migrationBuilder.DropTable(
                name: "CarrierAuthorities");

            migrationBuilder.DropTable(
                name: "CarrierStatuses");

            migrationBuilder.DropTable(
                name: "Emails");

            migrationBuilder.DropTable(
                name: "PaymentTerms");

            migrationBuilder.DropTable(
                name: "Phones");

            migrationBuilder.DropTable(
                name: "RoutingSequences");

            migrationBuilder.DropTable(
                name: "PaymentMethods");

            migrationBuilder.DropTable(
                name: "RoutingGuides");

            migrationBuilder.DropTable(
                name: "RateRanges");

            migrationBuilder.DropTable(
                name: "RoutingStatus");

            migrationBuilder.DropTable(
                name: "ContactInfos");

            migrationBuilder.DropTable(
                name: "Countries");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "CustomerStatuses");

            migrationBuilder.DropTable(
                name: "Factors");

            migrationBuilder.DropTable(
                name: "Accounts");

            migrationBuilder.DropTable(
                name: "ContactOwner");

            migrationBuilder.DropTable(
                name: "CustomerContacts");

            migrationBuilder.DropTable(
                name: "FactorStatuses");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Directions");

            migrationBuilder.DropTable(
                name: "Equipments");

            migrationBuilder.DropTable(
                name: "EquipmentAttributes");

            migrationBuilder.DropTable(
                name: "ShipmentStartDates");

            migrationBuilder.DropTable(
                name: "AppointmentAttribute");

            migrationBuilder.DropTable(
                name: "Shipments");

            migrationBuilder.DropTable(
                name: "Margins");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Trackings");

            migrationBuilder.DropTable(
                name: "GlobalRoutes");

            migrationBuilder.DropTable(
                name: "Lanes");

            migrationBuilder.DropTable(
                name: "LocationInfos");

            migrationBuilder.DropTable(
                name: "OrderStatuses");

            migrationBuilder.DropTable(
                name: "LastEtaDetails");

            migrationBuilder.DropTable(
                name: "RouteSteps");

            migrationBuilder.DropTable(
                name: "ExpectedDwellTimes");

            migrationBuilder.DropTable(
                name: "FragmentDistances");

            migrationBuilder.DropTable(
                name: "LayoverTimes");

            migrationBuilder.DropTable(
                name: "OriginalAppointmentDates");

            migrationBuilder.DropTable(
                name: "PlannedAppointmentDates");

            migrationBuilder.DropTable(
                name: "PlannedDates");

            migrationBuilder.DropTable(
                name: "ShipmentAttributes");

            migrationBuilder.DropTable(
                name: "StopLevelFragmentDistances");

            migrationBuilder.DropTable(
                name: "GPS");

            migrationBuilder.DropTable(
                name: "AppointmentRanges");

            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "Addresses");

            migrationBuilder.DropTable(
                name: "Locations");

            migrationBuilder.DropTable(
                name: "Offers");

            migrationBuilder.DropTable(
                name: "ShipmentStatuses");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "Currencies");

            migrationBuilder.DropTable(
                name: "DeliveryDates");

            migrationBuilder.DropTable(
                name: "Destinations");

            migrationBuilder.DropTable(
                name: "Origins");

            migrationBuilder.DropTable(
                name: "PickUpDates");

            migrationBuilder.DropTable(
                name: "Rejections");

            migrationBuilder.DropTable(
                name: "Transportations");

            migrationBuilder.DropTable(
                name: "Withdrawals");

            migrationBuilder.DropTable(
                name: "RunningLates");

            migrationBuilder.DropTable(
                name: "Deliveries");

            migrationBuilder.DropTable(
                name: "LastFreeDays");

            migrationBuilder.DropTable(
                name: "PickUps");

            migrationBuilder.DropTable(
                name: "LateThresholds");

            migrationBuilder.DropTable(
                name: "Thresholds");

            migrationBuilder.DropTable(
                name: "Temperatures");

            migrationBuilder.DropTable(
                name: "TemperatureStatuses");

            migrationBuilder.DropTable(
                name: "Weights");

            migrationBuilder.DropTable(
                name: "HoldCodeVariants");

            migrationBuilder.DropTable(
                name: "Packages");

            migrationBuilder.DropTable(
                name: "HoldCodes");

            migrationBuilder.DropTable(
                name: "Inventories");

            migrationBuilder.DropTable(
                name: "PackageValues");

            migrationBuilder.DropTable(
                name: "PackageVolumes");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "ProductStatuses");
        }
    }
}
