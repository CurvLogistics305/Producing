using ProducingAPI.AppFiles.DocumentTemplates.BillOfLading.DTOs;
using ProducingAPI.Core.Domain.DTOs.Entities.Locations;
using ProducingAPI.Core.Services.Entities.Interfaces.Locations;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;
using System.Globalization;

namespace ProducingAPI.AppFiles.DocumentTemplates.BillOfLading.Builders
{
    public interface IBillOfLadingDataBuilder
    {
        Task<BillOfLadingTemplateDataDto> BuildAsync(int orderId);
    }

    public class BillOfLadingDataBuilder(
        IOrderRepository orderRepo,
        ICustomerService customerService,
        ILocationService locationService
    ) : IBillOfLadingDataBuilder
    {
        private readonly IOrderRepository _orderRepo = orderRepo;
        private readonly ICustomerService _customerService = customerService;
        private readonly ILocationService _locationService = locationService;

        public async Task<BillOfLadingTemplateDataDto> BuildAsync(int orderId)
        {
            var order = await _orderRepo.GetOrderWithAllDetails(orderId)
                ?? throw new Exception($"Order {orderId} not found");

            // ====================== BILL TO =========================
            var customer = await _customerService.GetCustomerByIdAsync(order.BuyerCustomerId);

            var billAddress = customer.Addresses?
                .FirstOrDefault(a => a.IsPrimary)
                ?? customer.Addresses?.FirstOrDefault();

            var billCity = billAddress?.City ?? "";
            var billState = billAddress?.State ?? "";
            var billZip = billAddress?.Zip ?? "";
            var billCityStateZip = string.IsNullOrWhiteSpace(billCity)
                ? $"{billState} {billZip}".Trim()
                : $"{billCity}, {billState} {billZip}".Trim();

            var billPhone = customer.Phones?
                .FirstOrDefault(p => p.IsPrimary && !p.Deleted)
                ?? customer.Phones?.FirstOrDefault(p => !p.Deleted);

            var billTo = new AddressBlockDto
            {
                Name = customer.Name,
                Line1 = billAddress?.Line1 ?? "",
                Line2 = billAddress?.Line2 ?? "",
                CityStateZip = billCityStateZip,
                Phone = billPhone?.Number ?? ""
            };

            // ====================== SHIP TO =========================
            GetLocationDto? delivery = null;

            if (order.Delivery?.LocationId != null)
                delivery = await _locationService.GetLocationByIdAsync(order.Delivery.LocationId.Value);

            var shipTo = new AddressBlockDto
            {
                Name = delivery?.Name ?? "",
                Line1 = delivery?.Directions ?? "",
                Line2 = delivery?.SpecialInstructions ?? "",
                CityStateZip = delivery?.City ?? ""
            };

            // ======================= DATES ==========================
            string shipDate = order.ShipDate != default
                ? order.ShipDate.ToString("MM/dd/yyyy")
                : "";
            string arrivalDate = order.ActualDeliveryDate != default
                ? order.ActualDeliveryDate.ToString("MM/dd/yyyy")
                : "";

            // ======================= TRANSPORT =======================
            var t = order.Transportation;

            string carrierName = order.Carrier?.Name ?? "";
            string freightBilling = t?.FreightBilling ?? "";
            string freightRate = t?.FreightPrice != null
                ? "$" + t.FreightPrice.Value.ToString("N2", CultureInfo.InvariantCulture)
                : "";
            string salesPerson = $"{order.CreatedBy?.FirstName} {order.CreatedBy?.LastName}".Trim();
            string temp = t?.Temperature ?? "";

            // ======================== ITEMS ==========================
            var items = order.OrderProducts.Select(op =>
            {
                var product = op.Product;

                decimal perUnitWeight = product?.Weight?.Net ?? 0;
                decimal totalWeight = perUnitWeight * op.OrderedQuantity;

                return new BillOfLadingItemDto
                {
                    Qty = op.OrderedQuantity,
                    Description = product?.Name ?? "",
                    Uom = op.QuantityUnit ?? "",
                    STCountry = product?.Country?.CountryName ?? "",
                    Label = op.Label ?? "",
                    PickupNumber = op.PickupNumber ?? "",
                    Pallets = (decimal)(op.Pallets ?? 0d),
                    Weight = totalWeight
                };
            }).ToList();

            // ======================== FINAL DTO ========================
            return new BillOfLadingTemplateDataDto
            {
                ShipDate = shipDate,
                ArrivalDate = arrivalDate,
                InvoiceNo = order.LegacyPO?.ToString() ?? "",
                PoNo = order.CustomerPONumber ?? "",
                Temp = temp,
                Terms = order.PaymentTerms ?? "Net 21",

                BillTo = billTo,
                ShipTo = shipTo,

                Comments = "",

                CarrierName = carrierName,
                VehicleNo = t?.VehicleNumber ?? "",
                TrailerNo = t?.TrailerNumber ?? "",
                FreightBilling = freightBilling,
                FreightRate = freightRate,
                SalesPerson = salesPerson,

                Items = items,

                DriverName = "",
                DriverSignature = "",

                Time = ""
            };
        }
    }
}
