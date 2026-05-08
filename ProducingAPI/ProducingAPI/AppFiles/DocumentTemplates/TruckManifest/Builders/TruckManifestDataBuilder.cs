using ProducingAPI.AppFiles.DocumentTemplates.BillOfLading.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.TruckManifest.DTOs;
using ProducingAPI.Core.Domain.DTOs.Entities.Locations;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;
using ProducingAPI.Core.Services.Entities.Interfaces.Locations;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;

namespace ProducingAPI.AppFiles.DocumentTemplates.TruckManifest.Builders
{
    public interface ITruckManifestDataBuilder
    {
        Task<TruckManifestTemplateDataDto> BuildAsync(int orderId);
    }

    public class TruckManifestDataBuilder(
        IOrderRepository orderRepo,
        ICustomerService customerService,
        ILocationService locationService
    ) : ITruckManifestDataBuilder
    {
        private readonly IOrderRepository _orderRepo = orderRepo;
        private readonly ICustomerService _customerService = customerService;
        private readonly ILocationService _locationService = locationService;

        public async Task<TruckManifestTemplateDataDto> BuildAsync(int orderId)
        {
            var order = await _orderRepo.GetOrderWithAllDetails(orderId)
                ?? throw new Exception($"Order {orderId} not found.");

            // ======================== BILL TO ============================
            var billTo = new AddressBlockDto
            {
                Name = "Producing Inc.",
                Line1 = "10720 Caribbean Blvd. #400",
                CityStateZip = "Cutler Bay, FL 33189"
            };

            // ======================== SHIP TO ============================
            var shipTo = new AddressBlockDto(); // user fills in UI

            // ====================== TRANSPORTATION =======================
            var t = order.Transportation;

            // ======================== DATES ==============================
            string shipDate = order.ShipDate != default
                ? order.ShipDate.ToString("MM/dd/yy")
                : "";

            string arrivalDate = order.ActualDeliveryDate != default
                ? order.ActualDeliveryDate.ToString("MM/dd/yyyy")
                : "";

            // ======================== TEMP ================================
            string temp = t?.Temperature ?? "";

            // ======================== VENDOR NAMES =======================
            var vendorIds = order.OrderProducts
                .Where(op => op.ShipperVendorCustomerId != null)
                .Select(op => op.ShipperVendorCustomerId!.Value)
                .Distinct()
                .ToList();

            var vendorNames = new Dictionary<int, string>();
            foreach (var vid in vendorIds)
            {
                var v = await _customerService.GetCustomerByIdAsync(vid);
                vendorNames[vid] = v?.Name ?? "";
            }

            // ======================== LINE ITEMS =========================
            var items = new List<TruckManifestItemDto>();

            foreach (var op in order.OrderProducts)
            {
                var product = op.Product;
                var qty = op.OrderedQuantity;

                var unitWeight = product?.Weight?.Net ?? 0m;
                var lineWeight = unitWeight * qty;

                string vendorName = op.ShipperVendorCustomerId.HasValue &&
                                    vendorNames.TryGetValue(op.ShipperVendorCustomerId.Value, out var vn)
                    ? vn
                    : "";

                items.Add(new TruckManifestItemDto
                {
                    PickupNumber = op.PickupNumber ?? product?.CustomId ?? "",
                    WrhsPhone = "",
                    Address = "",
                    Vendor = vendorName,
                    Quantity = qty,
                    Description = product?.Name ?? "",
                    Pallets = op.Pallets ?? 0,
                    Weight = lineWeight
                });
            }

            // ======================== SUMMARIES ==========================
            double totalPallets = items.Sum(i => i.Pallets);
            decimal totalWeight = items.Sum(i => i.Weight);
            decimal totalUnits = items.Sum(i => i.Quantity);

            // ========================== FINAL DTO ========================
            return new TruckManifestTemplateDataDto
            {
                ShipDate = shipDate,
                InvoiceNumber = order.LegacyPO?.ToString() ?? "",
                FileNumber = "",
                PoNumber = order.CustomerPONumber ?? "",
                ArrivalDate = arrivalDate,
                Recorder = t?.RecorderNumber ?? "",
                Temp = temp,

                BillTo = billTo,
                ShipTo = shipTo,

                Carrier = order.Carrier?.Name ?? t?.CarrierName ?? "",
                VehicleNumber = t?.VehicleNumber ?? "",
                TrailerNumber = t?.TrailerNumber ?? "",
                FreightBilling = t?.FreightBilling ?? "",
                FreightRate = t?.FreightCost != null ? $"${t.FreightCost:N2}" : "",
                PalletsSummary = totalPallets.ToString("0.0"),
                WeightSummary = totalWeight.ToString("N0"),
                Units = totalUnits.ToString("N0"),

                Comments = "",
                Items = items
            };
        }
    }
}
