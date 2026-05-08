using ProducingAPI.AppFiles.DocumentTemplates.CanadianConfirmation.DTOs;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;

namespace ProducingAPI.AppFiles.DocumentTemplates.CanadianConfirmation.Builders
{
    public interface ICanadianConfirmationDataBuilder
    {
        Task<CanadianConfirmationTemplateDataDto> BuildAsync(int orderId);
    }

    public class CanadianConfirmationDataBuilder(
        IOrderRepository orderRepo,
        ICustomerService customerService) : ICanadianConfirmationDataBuilder
    {
        private readonly IOrderRepository _orderRepo = orderRepo;
        private readonly ICustomerService _customerService = customerService;

        public async Task<CanadianConfirmationTemplateDataDto> BuildAsync(int orderId)
        {
            var order = await _orderRepo.GetOrderWithAllDetails(orderId)
                ?? throw new Exception($"Order {orderId} not found.");

            var t = order.Transportation;

            // ----------------------------
            // SECTION 2 – PURCHASER
            // ----------------------------
            var buyer = await _customerService.GetCustomerByIdAsync(order.BuyerCustomerId);
            var buyerAddr = buyer?.Addresses?.FirstOrDefault(a => a.IsPrimary)
                          ?? buyer?.Addresses?.FirstOrDefault();

            string purchaserAddress =
                buyerAddr != null
                    ? $"{buyerAddr.Line1}\n{buyerAddr.City}, {buyerAddr.State} {buyerAddr.Zip}"
                    : string.Empty;

            // ----------------------------
            // DTO (UI fields blank)
            // ----------------------------
            var dto = new CanadianConfirmationTemplateDataDto
            {
                // 1. Vendor (static)
                VendorName = "Producing Inc.",
                VendorAddress = "10720 Caribbean Blvd #400\nCutler Bay, FL 33189",

                // 2. Purchaser
                PurchaserName = buyer?.Name ?? string.Empty,
                PurchaserAddress = purchaserAddress,

                // 3. Exporter (UI)
                ExporterName = string.Empty,
                ExporterAddress = string.Empty,

                // 4. Consignee (UI)
                ConsigneeName = string.Empty,
                ConsigneeAddress = string.Empty,

                // 5. Transport
                CarrierName = order.Carrier?.Name
                              ?? t?.CarrierName
                              ?? string.Empty,

                PlaceOfDirectShipmentToCanada = string.Empty,
                ConveyanceIdentificationNo = string.Empty,
                TransportationMode = string.Empty,

                // 6. Dates
                DateDirectShipmentToCanada = string.Empty,
                DatePurchased = order.CreatedDate.ToString("MM/dd/yyyy"),

                // 7. Country of Transhipment
                CountryOfTranshipment = string.Empty,

                // 8. How sold
                HowSold = string.Empty,

                // 9. SaleMade
                SaleMade = t?.FreightBilling ?? string.Empty,

                // 10. Currency
                CurrencyOfSettlement = "U.S. Dollars",

                // 18–19
                PurchaserOrderNumber = order.CustomerPONumber ?? string.Empty,
                CommercialInvoiceNumber = (order.LegacyPO ?? 0).ToString(),//(order.PONumber ?? 0).ToString(),

                // 22 (UI-only)
                Brokerage = 0,
                PalletCount = 0,
                PalletsCharge = 0,
                AirBagsCharge = 0,
                CoolingCharge = 0,
                IceCharge = 0,
                MiscellaneousCharge = 0,
                GassingCharge = 0,
                InspectionCharge = 0,
                TectrolCharge = 0,
                RecorderCharge = 0,

                CfiaOrDrcNumber = "",
                InspectOrComment = "",
                SpinachStatement = "",
                RecorderNumber = "",

                BrokerageToBePaidTo = "Producing Inc.",

                // 23–26
                DateOfDeliveryIfDeliveredSale = string.Empty,

                TransportFromAmount = 0,
                TransportFromIncludedIn21 = false,
                TransportFromNotIncludedIn21 = false,

                TransportToAmount = 0,
                TransportToIncludedIn21 = false,
                TransportToNotIncludedIn21 = false,

                CrossOverAmount = 0,
                CrossOverIncludedIn21 = false,
                CrossOverNotIncludedIn21 = false,

                // 27
                Representing = "Producing Inc."
            };

            // ----------------------------
            // ITEMS (11–17)
            // ----------------------------
            foreach (var op in order.OrderProducts)
            {
                var product = op.Product;
                var qty = op.OrderedQuantity;

                decimal netWeight = product?.Weight?.Net ?? 0m;
                decimal price = op.Cost;
                decimal total = price * qty;

                dto.Items.Add(new CanadianConfirmationItemDto
                {
                    HarmonizedCode = "", // UI will fill

                    Specification = product?.Name ?? "",
                    CountryOfOrigin = product?.Country?.CountryName ?? "",

                    NetWeight = netWeight,
                    NumberOfPackages = (int)qty,
                    PricePerPackage = price,
                    TotalCost = total
                });
            }

            // ----------------------------
            // TOTALS
            // ----------------------------
            dto.TotalNetWeight = dto.Items.Sum(i => i.NetWeight * i.NumberOfPackages);
            dto.TotalCostAllCommodities = dto.Items.Sum(i => i.TotalCost);

            // Gross weight is UI-only, stays 0

            return dto;
        }
    }
}
