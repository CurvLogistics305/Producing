using ProducingAPI.AppFiles.DocumentTemplates.Invoice.DTOs;
using ProducingAPI.Core.Domain.DTOs.Entities.Locations;
using ProducingAPI.Core.Services.Entities.Interfaces.Locations;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Shipments;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;
using System.Globalization;

namespace ProducingAPI.AppFiles.DocumentTemplates.Invoice.Builders
{
    public interface IInvoiceDataBuilder
    {
        Task<InvoiceTemplateDataDto> BuildAsync(int orderId);
    }

    public class InvoiceDataBuilder(
        IOrderRepository orderRepo,
        ICustomerService customerService,
        ILocationService locationService,
        ITransportationService transportationService)
        : IInvoiceDataBuilder
    {
        private readonly IOrderRepository _orderRepo = orderRepo;
        private readonly ICustomerService _customerService = customerService;
        private readonly ILocationService _locationService = locationService;
        private readonly ITransportationService _transportationService = transportationService;

        public async Task<InvoiceTemplateDataDto> BuildAsync(int orderId)
        {
            var order = await _orderRepo.GetOrderWithAllDetails(orderId)
                ?? throw new Exception($"Order {orderId} not found");

            // ========================= BILL TO ==========================
            var customer = await _customerService.GetCustomerByIdAsync(order.BuyerCustomerId);

            var billAddress = customer.Addresses?
                .FirstOrDefault(a => a.IsPrimary)
                ?? customer.Addresses?.FirstOrDefault();

            string billToName = customer.Name;
            string billToAddress = billAddress != null
                ? $"{billAddress.Line1}{Environment.NewLine}"
                  + $"{billAddress.City}, {billAddress.State} {billAddress.Zip}"
                : string.Empty;

            // ========================= SHIP TO ==========================
            // Same as BillTo unless UI overrides
            string shipToName = billToName;
            string shipToAddress = billToAddress;

            // ========================= DATES ============================
            //string shipDate = order.PickUp?.PlannedDateTime?.ToString("MM/dd/yy") ?? "";
            //string arrivalDate = order.Delivery?.PlannedDateTime?.ToString("MM/dd/yy") ?? "";

            string shipDate = order.ShipDate != default
                ? order.ShipDate.ToString("MM/dd/yyyy")
                : "";
            string arrivalDate = order.ActualDeliveryDate != default
                ? order.ActualDeliveryDate.ToString("MM/dd/yyyy")
                : "";

            // ========================= TRANSPORTATION ===================
            var t = order.Transportation;
            string carrierName = order.Carrier?.Name ?? "";  // Correct source

            string freightBilling = t?.FreightBilling ?? "";
            string freightRate = t?.FreightPrice != null
                ? "$" + t.FreightPrice.Value.ToString("N2", CultureInfo.InvariantCulture)
                : "";
            string vehicleNo = t?.VehicleNumber ?? "";
            string trailerNo = t?.TrailerNumber ?? "";

            string salesPerson = $"{order.CreatedBy?.FirstName} {order.CreatedBy?.LastName}".Trim();

            // ========================= INVOICE NUMBERS ==================
            // INVOICE NO = Order.PONumber
            string invoiceNumber = order.LegacyPO?.ToString() ?? "";//order.PONumber?.ToString() ?? "";

            // PO NUMBER = CustomerPONumber
            string poNumber = order.CustomerPONumber ?? "";

            // File Number → UI supplied, builder leaves blank
            string fileNumber = "";

            // ===================== ITEMS (PRODUCT ROWS) =====================
            var items = order.OrderProducts.Select(op =>
            {
                var product = op.Product;

                var unitPrice = op.Price; // SELLING PRICE
                var extension = unitPrice * op.OrderedQuantity;

                return new InvoiceItemDto
                {
                    RefNumber = op.PickupNumber ?? "",
                    Quantity = op.OrderedQuantity,
                    Description = product?.Name ?? "",
                    STCountry = product?.Country?.CountryName ?? "",
                    Label = "",
                    Contract = t?.FreightBilling ?? "",
                    UnitPrice = unitPrice,
                    Extension = extension
                };
            }).ToList();

            // Add billing label to each row
            var billing = (t?.FreightBilling ?? "").Trim().ToUpper();
            var freightPrice = t?.FreightPrice ?? 0;
            bool isFOB = billing.Contains("FOB");
            bool isDelivered = billing.Contains("DELIVERED");

            foreach (var it in items)
                it.Label = billing;

            // ===================== FREIGHT HANDLING =========================
            if (isFOB && freightPrice > 0)
            {
                // Add as row
                items.Add(new InvoiceItemDto
                {
                    RefNumber = "",
                    Quantity = 1,
                    Description = "Freight Cost",
                    STCountry = "",
                    Label = "",
                    Contract = "F.O.B.",
                    UnitPrice = freightPrice,
                    Extension = freightPrice
                });
            }

            // ===================== TOTAL DUE ================================
            decimal totalDue = items.Sum(i => i.Extension);

            // ========================= FINAL DTO ========================
            return new InvoiceTemplateDataDto
            {
                InvoiceNumber = invoiceNumber,
                FileNumber = fileNumber,
                PoNumber = poNumber,
                Terms = order.PaymentTerms ?? "Net 21",

                ShipDate = shipDate,
                ArrivalDate = arrivalDate,

                BillToName = billToName,
                BillToAddress = billToAddress,

                ShipToName = shipToName,
                ShipToAddress = shipToAddress,

                Carrier = carrierName,
                VehicleNumber = vehicleNo,
                TrailerNumber = trailerNo,
                FreightBilling = freightBilling,
                FreightRate = freightRate,
                Time = "",
                SalesPerson = salesPerson,

                Items = items,

                Comments = "",  // UI fills
                LegalNotes = "PLEASE PAY FROM THIS DOCUMENT. THIS IS YOUR INVOICE.",
                TotalDue = totalDue
            };
        }
    }
}