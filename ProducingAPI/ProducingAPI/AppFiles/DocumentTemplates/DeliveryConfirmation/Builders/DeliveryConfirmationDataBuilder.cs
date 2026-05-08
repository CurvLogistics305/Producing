using ProducingAPI.AppFiles.DocumentTemplates.DeliveryConfirmation.DTOs;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;

namespace ProducingAPI.AppFiles.DocumentTemplates.DeliveryConfirmation.Builders
{
    public interface IDeliveryConfirmationDataBuilder
    {
        Task<DeliveryConfirmationTemplateDataDto> BuildAsync(int orderId);
    }

    public class DeliveryConfirmationDataBuilder(
        IOrderRepository orderRepo,
        ICustomerService customerService) : IDeliveryConfirmationDataBuilder
    {
        private readonly IOrderRepository _orderRepo = orderRepo;
        private readonly ICustomerService _customerService = customerService;

        public async Task<DeliveryConfirmationTemplateDataDto> BuildAsync(int orderId)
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
                  + (string.IsNullOrWhiteSpace(billAddress.Line2)
                        ? string.Empty
                        : Environment.NewLine + billAddress.Line2)
                  + Environment.NewLine
                  + $"{billAddress.City}, {billAddress.State} {billAddress.Zip}"
                : string.Empty;

            // ======================== SHIP TO ============================
            // Same as BillTo unless UI overrides
            string shipToName = billToName;
            string shipToAddress = billToAddressText;

            // ====================== TRANSPORTATION =======================
            var t = order.Transportation;

            string carrierName = order.Carrier?.Name ?? string.Empty;
            string freightBilling = t?.FreightBilling ?? string.Empty;
            string vehicleNo = t?.VehicleNumber ?? string.Empty;
            string trailerNo = t?.TrailerNumber ?? string.Empty;

            // Sales Person from CreatedBy
            string salesPerson = string.Empty;
            if (order.CreatedBy != null)
            {
                var first = order.CreatedBy.FirstName ?? string.Empty;
                var last = order.CreatedBy.LastName ?? string.Empty;
                salesPerson = $"{first} {last}".Trim();
            }

            // ======================== LINE ITEMS =========================
            var items = order.OrderProducts?.Select(op => new DeliveryConfirmationItemDto
            {
                PickupNumber = op.PickupNumber ?? string.Empty,
                Vendor = op.ShipperVendorCustomer?.Name ?? string.Empty,
                Quantity = op.OrderedQuantity,
                Description = op.Product?.Name ?? string.Empty,
                STCountry = op.Product?.Country?.CountryName ?? string.Empty,
                Contract = freightBilling,
                FOBPrice = op.Price,
                Brkg = null,
                FreightRate = null,
                DelPrice = null
            }).ToList() ?? new List<DeliveryConfirmationItemDto>();

            string shipDate = order.ShipDate != default
                ? order.ShipDate.ToString("MM/dd/yyyy")
                : "";

            string arrivalDate = order.ActualDeliveryDate != default
                ? order.ActualDeliveryDate.ToString("MM/dd/yyyy")
                : "";

            string freightRateStr = t?.FreightPrice != null
                ? "$" + t.FreightPrice.Value.ToString("N2", System.Globalization.CultureInfo.InvariantCulture)
                : "";

            // ========================== FINAL DTO =========================
            return new DeliveryConfirmationTemplateDataDto
            {
                ShipDate = shipDate,
                InvoiceNo = order.LegacyPO?.ToString() ?? string.Empty,
                ArrivalDate = arrivalDate,
                FileNo = "",
                Terms = order.PaymentTerms ?? "Net 10",
                PoNumber = order.CustomerPONumber ?? string.Empty,

                BillToName = billToName,
                BillToAddress = billToAddressText,
                ShipToName = shipToName,
                ShipToAddress = shipToAddress,

                Comments = "",

                Carrier = carrierName,
                VehicleNumber = vehicleNo,
                TrailerNumber = trailerNo,
                FreightBilling = freightBilling,
                FreightRate = freightRateStr,
                Time = "",
                SalesPerson = salesPerson,

                Items = items,

                PrintedDate = DateTime.Now.ToString("MM/dd/yyyy")
            };
        }
    }
}
