using ProducingAPI.AppFiles.DocumentTemplates.FileJacket.DTOs;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Shipments;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;

namespace ProducingAPI.AppFiles.DocumentTemplates.FileJacket.Builders
{
    public interface IFileJacketDataBuilder
    {
        Task<FileJacketTemplateDataDto> BuildAsync(int orderId);
    }

    public class FileJacketDataBuilder(
        IOrderRepository orderRepo,
        ICustomerService customerService,
        ITransportationService transportationService) : IFileJacketDataBuilder
    {
        private readonly IOrderRepository _orderRepo = orderRepo;
        private readonly ICustomerService _customerService = customerService;
        private readonly ITransportationService _transportationService = transportationService;

        public async Task<FileJacketTemplateDataDto> BuildAsync(int orderId)
        {
            var order = await _orderRepo.GetOrderWithAllDetails(orderId)
                ?? throw new Exception($"Order {orderId} not found.");

            // ============================================================
            // SOLD TO (Buyer)
            // ============================================================
            var buyer = await _customerService.GetCustomerByIdAsync(order.BuyerCustomerId);

            var buyerAddress = buyer?.Addresses?
                .FirstOrDefault(a => a.IsPrimary)
                ?? buyer?.Addresses?.FirstOrDefault();

            string soldToName = buyer?.Name ?? "";
            string soldToAddress = buyerAddress != null
                ? $"{buyerAddress.Line1}"
                  + (string.IsNullOrWhiteSpace(buyerAddress.Line2) ? "" : Environment.NewLine + buyerAddress.Line2)
                  + Environment.NewLine
                  + $"{buyerAddress.City}, {buyerAddress.State} {buyerAddress.Zip}"
                : "";


            // ============================================================
            // SHIP TO (its not shipper vendor its from UI)
            // ============================================================

            string shipToName = "";
            string shipToAddress = "";

            // ============================================================
            // TRANSPORTATION
            // ============================================================
            var t = order.Transportation;

            string vehicleId = t?.VehicleNumber ?? "";
            string carrierName = order.Carrier?.Name ?? "";
            string freightMethod = t?.FreightMethod ?? "";
            string freightBilling = t?.FreightBilling ?? "";
            string freightType = t?.FreightUOM ?? "";
            string freightRate = t?.FreightPrice != null
                ? "$" + t.FreightPrice.Value.ToString("N2", System.Globalization.CultureInfo.InvariantCulture)
                : "";
            string freightTerms = "";
            string shipmentDate = order.ShipDate != default
                ? order.ShipDate.ToString("yyyy-MM-dd")
                : order.CreatedDate.ToString("yyyy-MM-dd");
            string transportationPoNumber = order.CustomerPONumber ?? "";
            string terms = order.PaymentTerms ?? "Net 10";

            // ============================================================
            // SALESPERSON (CreatedBy)
            // ============================================================
            string salesPerson =
                order.CreatedBy == null
                ? ""
                : $"{order.CreatedBy.FirstName} {order.CreatedBy.LastName}".Trim();

            // ============================================================
            // ITEMS → GROUPED BY VENDOR
            // ============================================================

            var vendorGroups = new List<FileJacketVendorGroupDto>();

            // Group by Vendor
            var grouped = order.OrderProducts
                .GroupBy(op => op.ShipperVendorCustomerId);

            foreach (var group in grouped)
            {
                var vendorId = group.Key;

                // Resolve vendor
                var vendor = vendorId.HasValue
                    ? await _customerService.GetCustomerByIdAsync(vendorId.Value)
                    : null;

                var vendorAddress = vendor?.Addresses?
                    .FirstOrDefault(a => a.IsPrimary)
                    ?? vendor?.Addresses?.FirstOrDefault();

                string vendorName = vendor?.Name ?? "Unknown Vendor";

                string vendorAddressStr = vendorAddress != null
                    ? $"{vendorAddress.Line1}"
                      + (string.IsNullOrWhiteSpace(vendorAddress.Line2) ? "" : Environment.NewLine + vendorAddress.Line2)
                      + Environment.NewLine
                      + $"{vendorAddress.City}, {vendorAddress.State} {vendorAddress.Zip}"
                    : "";

                var items = new List<FileJacketItemDto>();

                decimal totalQty = 0;
                decimal totalCost = 0;
                decimal totalSale = 0;
                decimal totalProfit = 0;

                foreach (var op in group)
                {
                    var product = op.Product;

                    decimal qty = op.OrderedQuantity;
                    decimal cost = op.Price;   // selling
                    decimal price = op.Cost;   // buying

                    decimal itemTotalCost = cost * qty;
                    decimal itemTotalSale = price * qty;
                    decimal itemProfit = 0; // keep your logic for now

                    string pickup = !string.IsNullOrWhiteSpace(op.PickupNumber)
                        ? op.PickupNumber
                        : (product?.CustomId ?? "");

                    items.Add(new FileJacketItemDto
                    {
                        PickupNumber = pickup,
                        Quantity = qty,
                        Description = product?.Name ?? "",

                        Rpt = "",
                        Bkg = "",
                        Inv = "",
                        PercentPB = "",
                        Contract = op.Label ?? "",

                        Cost = cost.ToString("0.0000"),
                        Price = price.ToString("0.0000"),

                        TotalCost = itemTotalCost.ToString("#,##0.00"),
                        TotalSaleBkg = itemTotalSale.ToString("#,##0.00"),
                        NetProfit = itemProfit.ToString("#,##0.00")
                    });

                    totalQty += qty;
                    totalCost += itemTotalCost;
                    totalSale += itemTotalSale;
                    totalProfit += itemProfit;
                }

                vendorGroups.Add(new FileJacketVendorGroupDto
                {
                    VendorId = vendorId,
                    VendorName = vendorName,
                    VendorAddress = vendorAddressStr,

                    Items = items,

                    TotalQuantity = totalQty.ToString("N0"),
                    TotalCost = totalCost.ToString("#,##0.00"),
                    TotalSaleBkg = totalSale.ToString("#,##0.00"),
                    NetProfit = totalProfit.ToString("#,##0.00")
                });
            }
            // ============================================================
            // ITEMS (OrderProducts)
            // ============================================================
            //var items = new List<FileJacketItemDto>();

            //foreach (var op in order.OrderProducts)
            //{
            //    var product = op.Product;

            //    //Was Rebate before
            //    decimal sellingPrice = op.Price;     // "Cost" column in File Jacket
            //    decimal buyingPrice = op.Cost;       // "Price" column
            //    decimal qty = op.OrderedQuantity;

            //    // math
            //    decimal totalCost = sellingPrice * qty;
            //    decimal totalSaleBkg = buyingPrice * qty;
            //    decimal netProfit = 0;//totalSaleBkg - totalCost;

            //    // formatting
            //    string sellingFmt = sellingPrice.ToString("0.0000");
            //    string buyingFmt = buyingPrice.ToString("0.0000");
            //    string totalCostFmt = totalCost.ToString("#,##0.00");
            //    string totalSaleFmt = totalSaleBkg.ToString("#,##0.00");
            //    string netProfitFmt = netProfit.ToString("#,##0.00");

            //    // fallback pickup number
            //    string pickup = !string.IsNullOrWhiteSpace(op.PickupNumber)
            //        ? op.PickupNumber
            //        : (product?.CustomId ?? "");

            //    items.Add(new FileJacketItemDto
            //    {
            //        PickupNumber = pickup,
            //        Quantity = qty,
            //        Description = product?.Name ?? "",

            //        // Manual fields (still empty unless UI fills later)
            //        Rpt = "",
            //        Bkg = "",
            //        Inv = "",
            //        PercentPB = "",
            //        Contract = op.Label ?? "",

            //        // numeric fields
            //        Cost = sellingFmt,
            //        Price = buyingFmt,
            //        TotalCost = totalCostFmt,
            //        TotalSaleBkg = totalSaleFmt,
            //        NetProfit = netProfitFmt
            //    });
            //}


            // ============================================================
            // TOTALS (business logic may change later)
            // ============================================================
            //string totalRebateFreight = "0.00";   // left empty unless rule exists
            //string totalAmount = items.Sum(x => decimal.Parse(x.TotalCost.Replace(",", ""))).ToString("#,##0.00");
            //string grandTotal = "0.00";   // manual?
            //string grandTotalAmount = items.Sum(x => decimal.Parse(x.TotalSaleBkg.Replace(",", ""))).ToString("#,##0.00");
            // ============================================================
            // TOTALS (FROM GROUPS, NOT ITEMS)
            // ============================================================

            decimal grandCost = 0;
            decimal grandSale = 0;
            decimal grandProfit = 0;

            foreach (var group in vendorGroups)
            {
                // Parse back only ONCE here (safe because we formatted it)
                decimal cost = decimal.Parse(group.TotalCost.Replace(",", ""));
                decimal sale = decimal.Parse(group.TotalSaleBkg.Replace(",", ""));
                decimal profit = decimal.Parse(group.NetProfit.Replace(",", ""));

                grandCost += cost;
                grandSale += sale;
                grandProfit += profit;
            }

            string totalRebateFreight = "0.00";

            string totalAmount = grandCost.ToString("#,##0.00");
            string grandTotal = "0.00"; // manual
            string grandTotalAmount = grandSale.ToString("#,##0.00");


            // ============================================================
            // FINAL DTO
            // ============================================================
            //return new FileJacketTemplateDataDto
            //{
            //    // TOP RIGHT HEADER
            //    InvoiceNumber = order.LegacyPO?.ToString() ?? "",//order.PONumber?.ToString() ?? "",
            //    FileNumber = "",//order.FileNumber ?? "",
            //    WorkOrderAdjDate = DateTime.Now.ToString("yyyy-MM-dd"),
            //    ShipDate = shipmentDate,
            //    PoNumber = transportationPoNumber,
            //    Terms = terms,

            //    // ADDRESSES
            //    SoldToName = soldToName,
            //    SoldToAddress = soldToAddress,
            //    ShipToName = shipToName,
            //    ShipToAddress = shipToAddress,

            //    // TRANSPORTATION
            //    VehicleId = vehicleId,
            //    TransportationCarrier = carrierName,
            //    FreightBilling = freightBilling,
            //    FreightRate = freightRate,
            //    FreightType = freightType,
            //    ShipVia = "",//t?.ShipVia ?? "",
            //    FreightMethod = freightMethod,
            //    FreightTerms = freightTerms,
            //    TimeOut = "",//t?.TimeOut ?? "",
            //    SalesPerson = salesPerson,

            //    // ITEMS
            //    Items = items,

            //    // TOTALS
            //    TotalRebateFreight = totalRebateFreight,
            //    TotalAmount = totalAmount,
            //    GrandTotal = grandTotal,
            //    GrandTotalAmount = grandTotalAmount,

            //    // FOOTER
            //    PrintedDate = DateTime.Now.ToString("yyyy-MM-dd")
            //};

            return new FileJacketTemplateDataDto
            {
                // HEADER
                InvoiceNumber = order.LegacyPO?.ToString() ?? "",
                FileNumber = "",
                WorkOrderAdjDate = DateTime.Now.ToString("yyyy-MM-dd"),

                ShipDate = shipmentDate,
                PoNumber = transportationPoNumber,
                Terms = terms,

                // ADDRESSES
                SoldToName = soldToName,
                SoldToAddress = soldToAddress,
                ShipToName = shipToName,
                ShipToAddress = shipToAddress,

                // TRANSPORT
                VehicleId = vehicleId,
                TransportationCarrier = carrierName,
                FreightBilling = freightBilling,
                FreightRate = freightRate,
                FreightType = freightType,
                ShipVia = "",
                FreightMethod = freightMethod,
                FreightTerms = freightTerms,
                TimeOut = "",
                SalesPerson = salesPerson,

                // 🔥 CORE CHANGE
                VendorGroups = vendorGroups,

                // TOTALS
                TotalRebateFreight = totalRebateFreight,
                TotalAmount = totalAmount,
                GrandTotal = grandTotal,
                GrandTotalAmount = grandTotalAmount,

                // FOOTER
                PrintedDate = DateTime.Now.ToString("yyyy-MM-dd")
            };
        }
    }
}
