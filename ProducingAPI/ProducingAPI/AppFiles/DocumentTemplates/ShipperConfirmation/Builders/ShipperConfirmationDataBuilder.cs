using ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.DTOs;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Address;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;

namespace ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.Builders
{
    public interface IShipperConfirmationDataBuilder
    {
        //Task<ShipperConfirmationTemplateDataDto> BuildAsync(int orderId);
        Task<List<ShipperConfirmationTemplateDataDto>> BuildAsync(int orderId);
    }

    public class ShipperConfirmationDataBuilder(
        IOrderRepository orderRepo,
        ICustomerService customerService) : IShipperConfirmationDataBuilder
    {
        private readonly IOrderRepository _orderRepo = orderRepo;
        private readonly ICustomerService _customerService = customerService;

        public async Task<List<ShipperConfirmationTemplateDataDto>> BuildAsync(int orderId)
        {
            var order = await _orderRepo.GetOrderWithAllDetails(orderId)
                ?? throw new Exception($"Order {orderId} not found.");

            if (order.OrderProducts == null || !order.OrderProducts.Any())
                throw new Exception("Order has no products.");

            if (order.OrderProducts.Any(op => op.ShipperVendorCustomerId == null))
                throw new Exception("All order products must have a shipper vendor.");

            //if (order.Transportation == null)
            //    throw new Exception("Order missing transportation.");

            // ================= BILL TO =================
            const string billToName = "Producing Inc.";
            const string billToAddress = "10720 Caribbean Blvd. #400\nCutler Bay, FL 33189";

            // ================= SHIP TO =================
            var customer = await _customerService.GetCustomerByIdAsync(order.BuyerCustomerId);

            var shipAddr = customer?.Addresses?.FirstOrDefault(a => a.IsPrimary)
                           ?? customer?.Addresses?.FirstOrDefault();

            string shipToAddress = FormatAddress(shipAddr);

            // ================= DATES =================
            string shipDate = order.ShipDate != default
                ? order.ShipDate.ToString("MM/dd/yyyy")
                : "";

            string arrivalDate = order.ActualDeliveryDate != default
                ? order.ActualDeliveryDate.ToString("MM/dd/yyyy")
                : "";

            var transportation = order.Transportation;

            // ================= GROUP BY VENDOR =================
            var grouped = order.OrderProducts
                .GroupBy(op => op.ShipperVendorCustomerId!.Value)
                .ToList();

            // ================= LOAD ALL VENDORS (NO N+1) =================
            var vendorIds = grouped.Select(g => g.Key).Distinct().ToList();

            //var vendorsList = await _customerService.GetCustomersByIdsAsync(vendorIds);
            //var vendors = vendorsList.ToDictionary(v => v.CustomerId);
            var vendors = await GetVendorsAsync(vendorIds);

            var result = new List<ShipperConfirmationTemplateDataDto>();

            // ================= BUILD PER VENDOR =================
            foreach (var group in grouped.OrderBy(g => vendors[g.Key].Name))
            {
                var vendor = vendors[group.Key];

                var vendorAddr = vendor?.Addresses?.FirstOrDefault(a => a.IsPrimary)
                                 ?? vendor?.Addresses?.FirstOrDefault();

                string vendorAddress = FormatAddress(vendorAddr);

                // ================= ITEMS =================
                var items = group.Select(op =>
                {
                    decimal qty = op.OrderedQuantity;
                    decimal price = op.Cost; //Cost is what we owe the Shipper/Vendor, Price is what we receive from Buyer Customer
                    decimal ext = Math.Round(qty * price, 2);

                    return new ShipperConfirmationItemDto
                    {
                        PickupNumber = op.PickupNumber ?? "",
                        Quantity = qty,
                        Description = op.Product?.Name ?? "",
                        Label = op.Label ?? "",
                        Problem = "",
                        Contract = transportation?.FreightBilling ?? "",
                        Price = price,
                        Brkg = 0,
                        Extension = ext
                    };
                }).ToList();

                decimal total = items.Sum(i => i.Extension);

                // ================= DTO =================
                result.Add(new ShipperConfirmationTemplateDataDto
                {
                    ShipDate = shipDate,
                    InvoiceNumber = order.LegacyPO?.ToString() ?? "",
                    ArrivalDate = arrivalDate,
                    FileNumber = "",
                    Terms = order.PaymentTerms,

                    PoNumber = order.CustomerPONumber ?? "",

                    VendorCustomerId = group.Key,
                    VendorName = vendor?.Name ?? "",
                    VendorAddress = vendorAddress,

                    BillToName = billToName,
                    BillToAddress = billToAddress,

                    ShipToName = customer?.Name ?? "",
                    ShipToAddress = shipToAddress,

                    Carrier = order.Carrier?.Name ?? transportation?.CarrierName ?? "",
                    VehicleNumber = transportation?.VehicleNumber ?? "",
                    TrailerNumber = transportation?.TrailerNumber ?? "",
                    FreightBilling = transportation?.FreightBilling ?? "",
                    SalesPerson = string.IsNullOrWhiteSpace(order.CreatedBy?.FirstName)
                        ? "System"
                        : $"{order.CreatedBy.FirstName} {order.CreatedBy.LastName}".Trim(),
                    Time = "",

                    Items = items,
                    TotalAmount = total
                });
            }

            return result;
        }

        // ================= HELPERS =================
        private static string FormatAddress(GetAddressDto? addr)
        {
            if (addr == null) return "";

            return $"{addr.Line1}\n{addr.City}, {addr.State} {addr.Zip}";
        }

        private async Task<Dictionary<int, GetCustomerDto>> GetVendorsAsync(List<int> vendorIds)
        {
            var dict = new Dictionary<int, GetCustomerDto>();

            foreach (var id in vendorIds.Distinct())
            {
                var customer = await _customerService.GetCustomerByIdAsync(id);
                dict[id] = customer;
            }

            return dict;
        }
    }
}

//PREVIOUS SINGLE VENDOR ORIENTED SHIPPER CONFIRMATION - REWORKED TO SUPPORT MULTIPLE VENDORS PER ORDER
//public async Task<ShipperConfirmationTemplateDataDto> BuildAsync(int orderId)
//{
//    var order = await _orderRepo.GetOrderWithAllDetails(orderId)
//        ?? throw new Exception($"Order {orderId} not found.");

//    // ================= BILL TO (static Producing Inc.) =================
//    string billToName = "Producing Inc.";
//    string billToAddress = "10720 Caribbean Blvd. #400\nCutler Bay, FL 33189";

//    // ================= VENDOR =================
//    var vendor = "FIX"; //order.ShipperVendorCustomer;
//    var vendorAddr = "FIX";  //vendor?.Addresses?.FirstOrDefault(a => a.IsPrimary)
//                             //?? vendor?.Addresses?.FirstOrDefault();

//    string vendorAddress = "FIX"; // vendorAddr != null
//        //? $"{vendorAddr.Line1}\n{vendorAddr.City}, {vendorAddr.State} {vendorAddr.Zip}"
//        //: "";

//    // ================= SHIP TO =================
//    var customer = await _customerService.GetCustomerByIdAsync(order.BuyerCustomerId);
//    var shipAddr = customer?.Addresses?.FirstOrDefault(a => a.IsPrimary)
//                   ?? customer?.Addresses?.FirstOrDefault();

//    string shipToAddress = shipAddr != null
//        ? $"{shipAddr.Line1}\n{shipAddr.City}, {shipAddr.State} {shipAddr.Zip}"
//        : "";

//    // ================= DATES =================
//    string shipDate = order.CreatedDate.ToString("MM/dd/yy");
//    //string arrivalDate = order.Delivery?.PlannedDateTime?.ToString("MM/dd/yy") ?? "";
//    string arrivalDate =
//        order.Delivery?.ActualArrival != null
//            ? order.Delivery.ActualArrival.Value.ToString("MM/dd/yy")
//            : order.Delivery?.PlannedDateTime != null
//                ? order.Delivery.PlannedDateTime.Value.ToString("MM/dd/yy")
//                : "";

//    // ================= TRANSPORTATION =================
//    var t = order.Transportation;

//    // ================= ITEMS =================
//    var items = order.OrderProducts.Select(op =>
//    {
//        decimal qty = op.OrderedQuantity;
//        //decimal cost = op.Cost;                // <=== use Cost, not Rebate  
//        //decimal ext = qty * cost;
//        //Was Rebate before
//        decimal price = op.Price;
//        decimal ext = qty * price;

//        return new ShipperConfirmationItemDto
//        {
//            PickupNumber = op.PickupNumber ?? "",
//            Quantity = qty,
//            Description = op.Product?.Name ?? "",
//            Label = op.Label ?? "",
//            Problem = "",
//            Contract = t?.FreightBilling ?? "",
//            Price = price,                       // <=== price column
//            Brkg = 0,                          // <=== UI-only field
//            Extension = ext                     // <=== qty * cost
//        };
//    }).ToList();

//    decimal total = items.Sum(i => i.Extension);

//    // ================= FINAL DTO =================
//    return new ShipperConfirmationTemplateDataDto
//    {
//        ShipDate = shipDate,
//        InvoiceNumber = order.LegacyPO?.ToString() ?? "",//order.PONumber?.ToString() ?? "",
//        ArrivalDate = arrivalDate,
//        FileNumber = "", // UI fills
//        Terms = order.PaymentTerms,

//        PoNumber = order.CustomerPONumber ?? "",

//        VendorName = "FIX",// vendor?.Name ?? "",
//        VendorAddress = vendorAddress,

//        BillToName = billToName,
//        BillToAddress = billToAddress,

//        //ShipToName = customer?.Name ?? "",
//        ShipToAddress = shipToAddress,

//        Carrier = order.Carrier?.Name ?? t?.CarrierName ?? "",
//        VehicleNumber = t?.VehicleNumber ?? "",
//        TrailerNumber = t?.TrailerNumber ?? "",
//        FreightBilling = t?.FreightBilling ?? "",
//        SalesPerson = $"{order.CreatedBy?.FirstName} {order.CreatedBy?.LastName}".Trim(),      // UI sets
//        Time = "",             // UI sets

//        Items = items,
//        TotalAmount = total
//    };
//}