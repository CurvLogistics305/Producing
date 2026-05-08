using ProducingAPI.AppFiles.DocumentTemplates.BuyerConfirmation.DTOs;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;

namespace ProducingAPI.AppFiles.DocumentTemplates.BuyerConfirmation.Builders
{
    public interface IBuyerConfirmationDataBuilder
    {
        Task<BuyerConfirmationTemplateDataDto> BuildAsync(int orderId);
    }

    public class BuyerConfirmationDataBuilder(IOrderRepository repo) : IBuyerConfirmationDataBuilder
    {
        private readonly IOrderRepository _orderRepo = repo;

        public async Task<BuyerConfirmationTemplateDataDto> BuildAsync(int orderId)
        {
            var order = await _orderRepo.GetOrderWithAllDetails(orderId)
                ?? throw new Exception($"Order {orderId} not found.");

            var buyer = order.BuyerCustomer
                ?? throw new Exception("Buyer customer is null for this order.");

            var addresses = buyer.Addresses ?? [];
            var billAddr = addresses.FirstOrDefault(a => a.IsPrimary) ?? addresses.FirstOrDefault();

            string billTo = $"{buyer.Name}\n{billAddr?.Line1}\n{billAddr?.City}, {billAddr?.State} {billAddr?.Zip}";

            // Same as BillTo unless UI overrides
            string shipTo = billTo;

            var t = order.Transportation;

            var products = order.OrderProducts ?? [];

            var items = products.Select(op => new BuyerConfirmationItemDto
            {
                PickupNumber = op.PickupNumber ?? "",
                Vendor = op.ShipperVendorCustomer?.Name ?? "",
                Quantity = (int)op.OrderedQuantity,
                Description = op.Product?.Name ?? "",
                STCountry = op.Product?.Country?.CountryName ?? "",
                Label = op.Label ?? "",
                Contract = t?.FreightBilling ?? "",
                Price = op.Price,
                Brkg = ""
            }).ToList();

            string shipDate = order.ShipDate != default
                ? order.ShipDate.ToString("MM/dd/yyyy")
                : "";

            string arrivalDate = order.ActualDeliveryDate != default
                ? order.ActualDeliveryDate.ToString("MM/dd/yyyy")
                : "";

            string freightRate = t?.FreightPrice != null
                ? "$" + t.FreightPrice.Value.ToString("N2", System.Globalization.CultureInfo.InvariantCulture)
                : "";

            return new BuyerConfirmationTemplateDataDto
            {
                ShipDate = shipDate,
                InvoiceNumber = order.LegacyPO?.ToString() ?? "",
                ArrivalDate = arrivalDate,
                FileNumber = "",
                Terms = order.PaymentTerms ?? "Net 21",
                PoNumber = order.CustomerPONumber ?? "",

                BillTo = billTo,
                ShipTo = shipTo,
                Comments = "",

                Carrier = order.Carrier?.Name ?? "",
                VehicleNumber = t?.VehicleNumber ?? "",
                TrailerNumber = t?.TrailerNumber ?? "",
                FreightBilling = t?.FreightBilling ?? "",
                FreightRate = freightRate,
                Time = "",
                SalesPerson = $"{order.CreatedBy?.FirstName} {order.CreatedBy?.LastName}".Trim(),

                Items = items
            };
        }
    }
}
