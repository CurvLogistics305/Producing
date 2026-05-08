using ProducingAPI.AppFiles.DocumentTemplates.Passing.DTOs;
using ProducingAPI.Core.Services.Entities.Interfaces.Locations;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Shipments;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;
using System.Globalization;

namespace ProducingAPI.AppFiles.DocumentTemplates.Passing.Builders
{
    public interface IPassingDocumentDataBuilder
    {
        Task<PassingTemplateDataDto> BuildAsync(int orderId);
    }

    public class PassingDocumentDataBuilder(
        IOrderRepository orderRepo,
        ICustomerService customerService,
        ILocationService locationService,
        ITransportationService transportationService
    ) : IPassingDocumentDataBuilder
    {
        private readonly IOrderRepository _orderRepo = orderRepo;
        private readonly ICustomerService _customerService = customerService;
        private readonly ILocationService _locationService = locationService;
        private readonly ITransportationService _transportationService = transportationService;

        public async Task<PassingTemplateDataDto> BuildAsync(int orderId)
        {
            var order = await _orderRepo.GetOrderWithAllDetails(orderId)
                ?? throw new Exception($"Order {orderId} not found");

            // ======================== BILL TO ============================
            var customer = await _customerService.GetCustomerByIdAsync(order.BuyerCustomerId);

            var billAddress = customer?.Addresses?
                .FirstOrDefault(a => a.IsPrimary)
                ?? customer?.Addresses?.FirstOrDefault();

            string billToName = customer?.Name ?? string.Empty;
            string billToAddressText = billAddress != null
                ? $"{billAddress.Line1}"
                  + (string.IsNullOrWhiteSpace(billAddress.Line2) ? "" : Environment.NewLine + billAddress.Line2)
                  + Environment.NewLine
                  + $"{billAddress.City}, {billAddress.State} {billAddress.Zip}"
                : string.Empty;

            // ======================== SHIP TO ============================
            string shipToName = billToName;
            string shipToAddress = billToAddressText;

            // ======================= DATES ===============================
            string shipDate = order.ShipDate != default
                ? order.ShipDate.ToString("MM/dd/yyyy")
                : "";
            string arrivalDate = order.ActualDeliveryDate != default
                ? order.ActualDeliveryDate.ToString("MM/dd/yyyy")
                : "";

            // ====================== TRANSPORTATION =======================
            var t = order.Transportation;

            string carrierName = order.Carrier?.Name ?? "";
            string freightBilling = t?.FreightBilling ?? "";
            string freightRate = t?.FreightPrice != null
                ? "$" + t.FreightPrice.Value.ToString("N2", CultureInfo.InvariantCulture)
                : "";
            string vehicleNo = t?.VehicleNumber ?? "";
            string trailerNo = t?.TrailerNumber ?? "";
            string salesPerson = $"{order.CreatedBy?.FirstName} {order.CreatedBy?.LastName}".Trim();

            // ======================== LINE ITEMS =========================
            var items = order.OrderProducts?.Select(op =>
            {
                var unitPrice = op.Price;                 // SELLING PRICE
                var qty = op.OrderedQuantity;
                var extension = unitPrice * qty;

                return new PassingItemDto
                {
                    RefNumber =
                        !string.IsNullOrWhiteSpace(op.PickupNumber)
                            ? op.PickupNumber
                            : op.Product?.CustomId ?? "",

                    Quantity = (int)qty,
                    Description = op.Product?.Name ?? "",
                    STCountry = op.Product?.Country?.CountryName ?? "",
                    Label = op.Label ?? "",
                    Contract = freightBilling,

                    UnitPrice = unitPrice,
                    Extension = extension
                };
            }).ToList() ?? [];

            // ========================== FINAL DTO =========================
            return new PassingTemplateDataDto
            {
                InvoiceNumber = order.LegacyPO?.ToString() ?? "",
                FileNumber = "",
                Terms = order.PaymentTerms ?? "Net 21",
                Comments = "",

                // Dates:
                ShipDate = shipDate,
                ArrivalDate = arrivalDate,

                // PO Number = Customer PO
                PoNumber = order.CustomerPONumber ?? "",

                // Addresses:
                BillToName = billToName,
                BillToAddress = billToAddressText,
                ShipToName = shipToName,
                ShipToAddress = shipToAddress,

                // Transportation:
                Carrier = carrierName,
                VehicleNumber = vehicleNo,
                TrailerNumber = trailerNo,
                FreightBilling = freightBilling,
                FreightRate = freightRate,
                Time = "",
                SalesPerson = salesPerson,

                Items = items
            };
        }
    }
}

// ======================== LINE ITEMS =========================
//var items = order.OrderProducts?.Select(op => new PassingItemDto
//{
//    RefNumber = "",                                // UI will fill
//    Quantity = (int)op.OrderedQuantity,
//    Description = op.Product?.Name ?? "",
//    STCountry = op.Product?.Country?.CountryName ?? "",
//    Label = freightBilling,                        // default
//    Contract = "",                                 // UI will fill
//    UnitPrice = op.Price,
//    Extension = op.Price * op.OrderedQuantity      // correct calc
//}).ToList() ?? [];