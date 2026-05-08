using Humanizer;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Receivables;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.SalesPeople;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentInstance;
using ProducingAPI.Core.Domain.DTOs.Entities.Note;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderDocument;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderProduct;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderStatusHistory;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderSummary;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportContracts_SQL;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Transportation;
using ProducingAPI.Core.Domain.DTOs.GlobalSearch;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Domain.Enums;
using ProducingAPI.Core.Services.Entities.Interfaces;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset.Equipment;
using ProducingAPI.Core.Services.Entities.Interfaces.Locations;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders.Flexes;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders.LtlShipmentServiceWrapper;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;
using ProducingAPI.Core.Services.Entities.LookUps.Orders;
using ProducingAPI.Core.Services.Entities.Services.Interfaces;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Carriers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Counters;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Documents;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Accounting;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Payments;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Shipments;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Orders
{
    public class OrderService(
            IOrderRepository orderRepository,
            ICustomerService customerService,
            ICarrierService carrierService,
            IVendorService vendorService,
            IDeductionService deductionService,
            IPaymentService paymentService,
            IInvoiceService invoiceService,
            //IEquipmentService equipmentService,
            IFlexAttributeService flexAttributeService,
            ILtlShipmentServiceWrapperService ltlShipmentServiceWrapperService,
            ILocationInfoService locationInfoService,
            IOrderStatusHistoryService orderStatusHistoryService,
            IOrderCostService orderCostService,
            IOrderProductService orderProductService,
            IOrderShipmentService orderShipmentService,
            IOrderDocumentService orderDocumentService,
            IOrderRouteService orderRouteService,
            ITransportationService transportationService,
            ICounterService counterService,
            IUserService userService,
            IDocumentInstanceService documentInstanceService,
            INoteService noteService,
            IFileJacketNotificationService fileJacketNotificationService
            //,
            //IPickUpService pickUpService,
            //IDeliveryService deliveryService
            ) : IOrderService
    {
        private readonly IOrderRepository _orderRepository = orderRepository;
        private readonly ICustomerService _customerService = customerService;
        private readonly ICarrierService _carrierService = carrierService;
        private readonly IVendorService _vendorService = vendorService;
        private readonly IDeductionService _deductionService = deductionService;
        private readonly IPaymentService _paymentService = paymentService;
        private readonly IInvoiceService _invoiceService = invoiceService;
        //private readonly IEquipmentService _equipmentService = equipmentService;
        private readonly IFlexAttributeService _flexAttributeService = flexAttributeService;
        private readonly ILtlShipmentServiceWrapperService _ltlShipmentServiceWrapperService = ltlShipmentServiceWrapperService;
        private readonly ILocationInfoService _locationInfoService = locationInfoService;
        private readonly IOrderStatusHistoryService _orderStatusHistoryService = orderStatusHistoryService;
        private readonly IOrderCostService _orderCostService = orderCostService;
        private readonly IOrderProductService _orderProductService = orderProductService;
        private readonly IOrderShipmentService _orderShipmentService = orderShipmentService;
        private readonly IOrderDocumentService _orderDocumentService = orderDocumentService;
        private readonly IOrderRouteService _orderRouteService = orderRouteService;
        private readonly ITransportationService _transportationService = transportationService;
        private readonly ICounterService _counterService = counterService;
        private readonly IUserService _userService = userService;
        private readonly IDocumentInstanceService _documentInstanceService = documentInstanceService;
        private readonly INoteService _noteService = noteService;
        private readonly IFileJacketNotificationService _fileJacketNotificationService = fileJacketNotificationService;

        //NOTE: Unused PickUp & Delivery
        //private readonly IPickUpService _pickUpService = pickUpService;
        //private readonly IDeliveryService _deliveryService = deliveryService;

        //public async Task<List<GetOrderDto>> GetAllOrders() { }

        public async Task<List<SearchItemDto>> SearchAsync(string query)
        {
            var orders = await _orderRepository.SearchAsync(query, 10);

            return [.. orders.Select(o => new SearchItemDto
            {
                Id = o.OrderId,

                // Main label
                Label = !string.IsNullOrEmpty(o.CustomId)
                    ? o.CustomId
                    : $"PO #{o.LegacyPO}",

                // Secondary info
                SubLabel = o.BuyerCustomer != null
                    ? o.BuyerCustomer.Name
                    : o.Carrier != null
                        ? o.Carrier.Name
                        : o.OrderStatus?.Name,

                Type = "Order",

                Route = $"/orders/view/{o.OrderId}"
            })];
        }

        public async Task<PaginatedResult<GetOrderDto>> GetOrdersPaginatedAsync(OrderQueryParameters parameters)
        {
            return await _orderRepository.GetOrdersPaginatedAsync(parameters);
        }

        public async Task<List<GetOrderDto>> GetAllOrdersAsync()
        {
            var orders = await _orderRepository.GetAllAsync();

            return [.. orders.Select(order => new GetOrderDto {
                LegacyPO = order.LegacyPO,

                ShipDate = order.ShipDate,

                PlannedShipDate = order.PlannedShipDate,
                ActualShipDate = order.ActualShipDate,
                PlannedDeliveryDate = order.PlannedDeliveryDate,
                ActualDeliveryDate = order.ActualDeliveryDate,

                PONumber = order.PONumber,
                CustomerPONumber = order.CustomerPONumber,
                ShipperPONumber = order.ShipperPONumber,
                OrderId = order.OrderId,
                CustomId = order.CustomId,
                //IsParentOrder = order.IsParentOrder,
                //ParentOrderId = order.ParentOrderId,
                //OrderTypeId = order.OrderTypeId,
                OrderStatusId = order.OrderStatusId,
                PaymentTerms = order.PaymentTerms,
                Phase = order.Phase,
                LineItemNumberCounter = order.LineItemNumberCounter,

                CreatedById = order.CreatedById,
                UpdatedById = order.UpdatedById,
                CreatedDate = order.CreatedDate,
                LastUpdatedOn = order.LastUpdatedOn,

                //Additional Customer Role participants
                BuyerCustomerId = order.BuyerCustomerId,
                //ShipperVendorCustomerId = order.ShipperVendorCustomerId,
                GrowerCustomerId = order.GrowerCustomerId,
                //Additional Customer Role participants

                CarrierId = order.CarrierId,
                //VendorId = order.VendorId,
                //DirectionId = order.DirectionId,
                OriginId = order.OriginId,
                DestinationId = order.DestinationId,
                //StartDate = order.StartDate,
                //EndDate = order.EndDate,
                ShipmentCount = order.ShipmentCount,
                PickUpId = order.PickUpId,
                DeliveryId = order.DeliveryId,
                TotalMiles = order.TotalMiles,
                TotalCost = order.TotalCost
                //,LaneId = order.LaneId
            })];
        }

        public async Task<GetOrderDto> GetOrderByIdAsync(int orderId)
        {
            // 1) Get full projected DTO from repo
            var dto = await _orderRepository.GetOrderDetailsByIdAsync(orderId)
                      ?? throw new Exception("Order not found");

            // 2) Enrich with cost / route IDs (currently unused but lets leave as placeholders for future)
            dto.CostIds = await _orderCostService.GetCostIdsByOrderIdAsync(orderId);
            dto.RouteIds = await _orderRouteService.GetRouteIdsByOrderIdAsync(orderId);

            return dto;
        }

        //NOTE: Review ku me lon
        // CustomId generator using shortened GUID
        private static string GenerateCustomId()
        {
            // Generates a unique ID like PRDINC-ABC1234
            string shortGuid = Convert.ToBase64String(Guid.NewGuid().ToByteArray())
                .Replace("=", "")
                .Replace("+", "")
                .Replace("/", "")
                [..8]
                .ToUpper();

            return $"PRDINC-{shortGuid}";
        }

        //NOTE: SUSPECT TO BE REMOVED
        public async Task UpdateOrderAsync(int orderId, UpdateOrderDto orderDto)
        {
            var order = await _orderRepository.GetByIdAsync(orderId) ?? throw new Exception("Order not found");

            if (orderDto.ShipDate.HasValue)
                order.ShipDate = orderDto.ShipDate.Value;

            if (orderDto.PlannedShipDate.HasValue)
                order.PlannedShipDate = orderDto.PlannedShipDate.Value;

            if (orderDto.ActualShipDate.HasValue)
                order.ActualShipDate = orderDto.ActualShipDate.Value;

            if (orderDto.PlannedDeliveryDate.HasValue)
                order.PlannedDeliveryDate = orderDto.PlannedDeliveryDate.Value;

            if (orderDto.ActualDeliveryDate.HasValue)
                order.ActualDeliveryDate = orderDto.ActualDeliveryDate.Value;

            if (!string.IsNullOrEmpty(orderDto.CustomerPONumber))
                order.CustomerPONumber = orderDto.CustomerPONumber;

            if (!string.IsNullOrEmpty(orderDto.ShipperPONumber))
                order.ShipperPONumber = orderDto.ShipperPONumber;

            // Validate related entities using services if necessary
            if (orderDto.BuyerCustomerId.HasValue)
                order.BuyerCustomerId = orderDto.BuyerCustomerId.Value;

            //if (orderDto.ShipperVendorCustomerId.HasValue)
            //    order.ShipperVendorCustomerId = orderDto.ShipperVendorCustomerId.Value;

            if (orderDto.GrowerCustomerId.HasValue)
                order.GrowerCustomerId = orderDto.GrowerCustomerId.Value;

            //if (orderDto.CarrierId.HasValue)
            //    order.CarrierId = orderDto.CarrierId.Value;
            order.CarrierId = orderDto.CarrierId;

            //if (orderDto.VendorId.HasValue)
            //    order.VendorId = orderDto.VendorId.Value;

            if (orderDto.OriginId.HasValue)
                order.OriginId = orderDto.OriginId.Value;

            if (orderDto.DestinationId.HasValue)
                order.DestinationId = orderDto.DestinationId.Value;

            //NOTE: kthehu ndreqi tonat
            // Update modifiable fields
            if (!string.IsNullOrWhiteSpace(orderDto.CustomId)) order.CustomId = orderDto.CustomId;
            if (!string.IsNullOrWhiteSpace(orderDto.PaymentTerms)) order.PaymentTerms = orderDto.PaymentTerms;
            if (!string.IsNullOrWhiteSpace(orderDto.Phase)) order.Phase = orderDto.Phase;
            //if (orderDto.StartDate.HasValue) order.StartDate = orderDto.StartDate.Value;
            //if (orderDto.EndDate.HasValue) order.EndDate = orderDto.EndDate.Value;
            if (orderDto.PickUpId.HasValue) order.PickUpId = orderDto.PickUpId.Value;
            if (orderDto.DeliveryId.HasValue) order.DeliveryId = orderDto.DeliveryId.Value;
            if (orderDto.TotalMiles.HasValue) order.TotalMiles = orderDto.TotalMiles.Value;

            // Controlled fields
            // order.LastUpdatedOn = DateTime.UtcNow;
            order.UpdatedById = orderDto.UpdatedById;

            await _orderRepository.UpdateAsync(order);
        }

        public async Task UpdateCompleteOrderAsync(int orderId, UpdateCompleteOrderDto dto)
        {
            var order = await _orderRepository.GetByIdAsync(orderId)
                ?? throw new Exception("Order not found");

            var isAccountant = await _userService.UserHasRoleAsync(dto.UpdatedById, "Accountant");

            if (order.OrderStatusId == 6 && !isAccountant) //6 is id of Posted status
                throw new Exception("Posted orders can only be edited by accountants.");

            var oldCustomerId = order.BuyerCustomerId;

            var oldTotal = await _orderProductService.GetTotalCostAsync(orderId);

            // -------------------------
            // Update order fields
            // -------------------------

            order.ShipDate = dto.ShipDate ?? order.ShipDate;

            order.PlannedShipDate = dto.PlannedShipDate ?? order.PlannedShipDate;
            order.ActualShipDate = dto.ActualShipDate ?? order.ActualShipDate;

            order.PlannedDeliveryDate = dto.PlannedDeliveryDate ?? order.PlannedDeliveryDate;
            order.ActualDeliveryDate = dto.ActualDeliveryDate ?? order.ActualDeliveryDate;

            order.CustomerPONumber = dto.CustomerPONumber;
            order.ShipperPONumber = dto.ShipperPONumber;

            order.PaymentTerms = dto.PaymentTerms;
            order.Phase = dto.Phase;

            order.BuyerCustomerId = dto.BuyerCustomerId;
            order.GrowerCustomerId = dto.GrowerCustomerId;

            order.CarrierId = dto.CarrierId;

            order.OriginId = dto.OriginId;
            order.DestinationId = dto.DestinationId;

            order.PickUpId = dto.PickUpId;
            order.DeliveryId = dto.DeliveryId;

            //order.TotalMiles = dto.TotalMiles;

            order.UpdatedById = dto.UpdatedById;
            order.LastUpdatedOn = DateTime.UtcNow;

            await _orderRepository.UpdateAsync(order);

            // -------------------------
            // Replace products — preserving Payment history and inline payment fields
            // -------------------------

            var newProducts = dto.OrderProducts.Select(p => new CreateOrderProductDto
            {
                OrderId = orderId,
                ProductId = p.ProductId,

                UOM = p.UOM,
                Pallets = p.Pallets,

                RequiresOrganicCertification = p.RequiresOrganicCertification,
                OrganicCertificationVerified = p.OrganicCertificationVerified,
                Conventional = p.Conventional,

                OrderedQuantity = p.OrderedQuantity,
                QuantityUnit = p.QuantityUnit,

                Temperature = p.Temperature,
                TemperatureType = p.TemperatureType,

                Price = p.Price,
                Cost = p.Cost,

                ShipperVendorCustomerId = p.ShipperVendorCustomerId,

                PickupNumber = p.PickupNumber,
                Label = p.Label
            }).ToList();

            await _orderProductService.ReplaceProductsPreservingPaymentsAsync(orderId, newProducts);

            var newTotal = newProducts.Sum(p =>
                p.OrderedQuantity < 0 ? p.OrderedQuantity * Math.Abs(p.Price) : p.OrderedQuantity * p.Price);

            order.TotalCost = newTotal;

            await _orderRepository.UpdateAsync(order);

            // -------------------------
            // Transportation handling
            // -------------------------

            if (dto.Transportation != null)
            {
                if (order.TransportationId == null)
                {
                    // Create new transportation
                    var transportationId =
                        await _transportationService.CreateTransportationAsync(dto.Transportation);

                    order.TransportationId = transportationId;

                    await _orderRepository.UpdateAsync(order);
                }
                else
                {
                    // Update existing transportation

                    var updateDto = new UpdateTransportationDto
                    {
                        TransportCode = dto.Transportation.TransportCode,
                        CarrierId = dto.Transportation.CarrierId,
                        CarrierEmail = dto.Transportation.CarrierEmail,
                        FreightUOM = dto.Transportation.FreightUOM,
                        FreightCost = dto.Transportation.FreightCost,
                        FreightPrice = dto.Transportation.FreightPrice,
                        FreightBilling = dto.Transportation.FreightBilling,
                        VehicleNumber = dto.Transportation.VehicleNumber,
                        TrailerNumber = dto.Transportation.TrailerNumber,
                        InvoiceNumber = dto.Transportation.InvoiceNumber,
                        AccountingHold = dto.Transportation.AccountingHold,
                        HideCarrier = dto.Transportation.HideCarrier,
                        CarrierName = dto.Transportation.CarrierName,
                        FreightMethod = dto.Transportation.FreightMethod,
                        RecorderNumber = dto.Transportation.RecorderNumber,
                        Temperature = dto.Transportation.Temperature,
                        UpdatedById = dto.UpdatedById
                    };

                    await _transportationService.UpdateTransportationAsync(
                        order.TransportationId.Value,
                        updateDto
                    );
                }
            }

            // -------------------------
            // Financial reconciliation
            // -------------------------

            if (order.BalanceDeducted == true)
            {
                //var newTotal = await _orderProductService.GetTotalCostAsync(orderId);

                var newCustomerId = dto.BuyerCustomerId;

                if (oldCustomerId != newCustomerId)
                {
                    if (oldTotal > 0)
                        await _customerService.RestoreBalanceAsync(
                            oldCustomerId,
                            oldTotal,
                            orderId
                        );

                    if (newTotal > 0)
                    {
                        var balanceCheck = await _customerService.CanAffordAsync(
                            newCustomerId,
                            newTotal
                        );

                        if (!balanceCheck.CanAfford)
                            throw new Exception(balanceCheck.Message);

                        await _customerService.DeductBalanceAsync(
                            newCustomerId,
                            newTotal,
                            orderId
                        );
                    }
                }
                else
                {
                    var difference = newTotal - oldTotal;

                    if (difference > 0)
                    {
                        await _customerService.DeductBalanceAsync(
                            newCustomerId,
                            difference,
                            orderId
                        );
                    }
                    else if (difference < 0)
                    {
                        await _customerService.RestoreBalanceAsync(
                            newCustomerId,
                            Math.Abs(difference),
                            orderId
                        );
                    }
                }
            }
        }

        public async Task DeleteOrderAsync(int orderId, string updatedByUserId)
        {
            _ = await _orderRepository.GetByIdAsync(orderId) ?? throw new Exception("Order not found");

            await UpdateOrderStatusAsync(orderId, 7, updatedByUserId, "Voided");
        }

        public async Task<List<GetOrderDto>> GetOrdersByCustomerIdAsync(int customerId)
        {
            var orders = await _orderRepository.GetOrdersByCustomerIdAsync(customerId);

            return [.. orders.Select(order => new GetOrderDto
            {
                LegacyPO = order.LegacyPO,
                ShipDate = order.ShipDate,
                PONumber = order.PONumber,
                CustomerPONumber = order.CustomerPONumber,
                ShipperPONumber = order.ShipperPONumber,
                OrderId = order.OrderId,
                CustomId = order.CustomId,
                //IsParentOrder = order.IsParentOrder,
                //ParentOrderId = order.ParentOrderId,
                //OrderTypeId = order.OrderTypeId,
                OrderStatusId = order.OrderStatusId,
                PaymentTerms = order.PaymentTerms,
                Phase = order.Phase,
                LineItemNumberCounter = order.LineItemNumberCounter,

                CreatedById = order.CreatedById,
                UpdatedById = order.UpdatedById,
                CreatedDate = order.CreatedDate,
                LastUpdatedOn = order.LastUpdatedOn,

                //Additional Customer Role participants
                BuyerCustomerId = order.BuyerCustomerId,
                //ShipperVendorCustomerId = order.ShipperVendorCustomerId,
                GrowerCustomerId = order.GrowerCustomerId,
                //Additional Customer Role participants

                CarrierId = order.CarrierId,
                //VendorId = order.VendorId,
                //DirectionId = order.DirectionId,
                OriginId = order.OriginId,
                DestinationId = order.DestinationId,
                //StartDate = order.StartDate,
                //EndDate = order.EndDate,
                ShipmentCount = order.ShipmentCount,
                PickUpId = order.PickUpId,
                DeliveryId = order.DeliveryId,
                TotalMiles = order.TotalMiles,
                TotalCost = order.TotalCost
                //,LaneId = order.LaneId,
            })];
        }

        public async Task UpdateOrderStatusAsync(int orderId, int newStatusId, string updatedByUserId, string? comment)
        {
            var order = await _orderRepository.GetByIdAsync(orderId)
                ?? throw new Exception("Order not found");

            //_ = order.OrderStatusId;
            var previousStatusId = order.OrderStatusId;

            order.OrderStatusId = newStatusId;
            order.UpdatedById = updatedByUserId;
            order.LastUpdatedOn = DateTime.UtcNow;

            await _orderRepository.UpdateAsync(order);

            // Generate File Jacket when order transitions to Posted
            const int postedStatusId = 6;

            if (previousStatusId != postedStatusId && newStatusId == postedStatusId)
            {
                var documentInstanceId = await _documentInstanceService.CreateAsync(new CreateDocumentInstanceDto
                {
                    Title = $"File Jacket {orderId}",
                    OrderId = orderId,
                    Mode = "fileJacket",
                    UserId = updatedByUserId
                });

                try
                {
                    await _fileJacketNotificationService.SendFileJacketAsync(orderId, documentInstanceId);
                }
                catch
                {
                    // Email failure is non-critical — status update already committed
                }
            }

            await _orderStatusHistoryService.CreateOrderStatusHistoryAsync(
                new CreateOrderStatusHistoryDto
                {
                    OrderId = orderId,
                    OrderStatusId = newStatusId,
                    UpdatedByUserId = updatedByUserId,
                    Comment = comment
                });

            // Restore balance ONLY ONCE
            var isCancellation =
                newStatusId == 7 /* Voided */ ||
                newStatusId == 8 /* Cancelled */;

            if (isCancellation && order.BalanceDeducted.Value)
            {
                var totalCost = await _orderProductService.GetTotalCostAsync(orderId);

                await _customerService.RestoreBalanceAsync(
                    order.BuyerCustomerId,
                    totalCost,
                    orderId
                );

                order.BalanceDeducted = false;
                await _orderRepository.UpdateAsync(order);
            }
        }

        //public async Task<List<GetParentOrderDto>> GetParentOrdersAsync()
        //{
        //    return await _orderRepository.GetParentOrdersAsync();
        //}

        public async Task UpdateOrderTransportationIdAsync(int orderId, int transportationId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId)
                ?? throw new Exception("Order not found");

            order.TransportationId = transportationId;

            await _orderRepository.UpdateAsync(order);
        }

        public async Task<LegacyPoAvailabilityDto> CheckLegacyPoAvailabilityAsync(int legacyPo)
        {
            var exists = await _orderRepository.LegacyPoExistsAsync(legacyPo);

            if (!exists)
            {
                return new LegacyPoAvailabilityDto
                {
                    LegacyPo = legacyPo,
                    IsAvailable = true
                };
            }

            var existingOrder = await _orderRepository.GetSummaryByLegacyPOAsync(legacyPo);

            return new LegacyPoAvailabilityDto
            {
                LegacyPo = legacyPo,
                IsAvailable = false,
                ExistingOrderId = existingOrder?.OrderId,
                ExistingCustomId = existingOrder?.CustomId,
                ExistingPoNumber = existingOrder?.PONumber
            };
        }

        public async Task<int> CreateCompleteOrderAsync(CreateCompleteOrderDto dto)
        {
            // 0. Safety checks
            if (dto.OrderProducts == null || dto.OrderProducts.Count == 0)
                throw new Exception("Order must contain at least one product.");

            if (dto.LegacyPO.HasValue && dto.LegacyPO.Value > 0)
            {
                var legacyPoAvailability = await CheckLegacyPoAvailabilityAsync(dto.LegacyPO.Value);

                if (!legacyPoAvailability.IsAvailable)
                    throw new Exception($"Legacy PO {dto.LegacyPO.Value} is already assigned to another order.");
            }

            //var totalCost = dto.OrderProducts.Sum(p => p.Cost * p.OrderedQuantity);
            var totalCost = dto.OrderProducts.Sum(p =>
                p.OrderedQuantity < 0 ? p.OrderedQuantity * Math.Abs(p.Price) : p.OrderedQuantity * p.Price);

            // 1. Check buyer balance only when the order consumes credit
            if (totalCost > 0)
            {
                var balanceCheck = await _customerService.CanAffordAsync(
                    dto.BuyerCustomerId,
                    totalCost
                );

                if (!balanceCheck.CanAfford)
                    throw new Exception(balanceCheck.Message);
            }

            //Guard for Nullable Grower
            if (dto.GrowerCustomerId.HasValue && dto.GrowerCustomerId.Value <= 0)
                dto.GrowerCustomerId = null;
            
            // 2. Build ORDER entity (same logic as CreateOrderAsync)
            var order = new Order
            {
                LegacyPO = dto.LegacyPO,

                ShipDate = dto.ShipDate,

                PlannedShipDate = dto.PlannedShipDate,
                ActualShipDate = dto.PlannedShipDate,

                PlannedDeliveryDate = dto.PlannedDeliveryDate,
                ActualDeliveryDate = dto.PlannedDeliveryDate,

                PONumber = await _counterService.GetNextPOAsync(),

                CustomerPONumber = dto.CustomerPONumber,
                ShipperPONumber = dto.ShipperPONumber,

                CustomId = GenerateCustomId(),

                OrderStatusId = dto.OrderStatusId,
                PaymentTerms = dto.PaymentTerms,
                Phase = dto.Phase,
                LineItemNumberCounter = dto.LineItemNumberCounter,

                CreatedById = dto.CreatedById,

                BuyerCustomerId = dto.BuyerCustomerId,
                //ShipperVendorCustomerId = dto.ShipperVendorCustomerId,
                GrowerCustomerId = dto.GrowerCustomerId,

                CarrierId = dto.CarrierId,
                OriginId = dto.OriginId,
                DestinationId = dto.DestinationId,
                PickUpId = dto.PickUpId,
                DeliveryId = dto.DeliveryId,
                TotalMiles = dto.TotalMiles,
                TotalCost = totalCost
            };

            // 3. Prepare related entities (IN MEMORY)
            var orderProducts = dto.OrderProducts
                .Select(p => new OrderProduct
                {
                    ProductId = p.ProductId,
                    UOM = p.UOM,
                    Pallets = p.Pallets,
                    RequiresOrganicCertification = p.RequiresOrganicCertification,
                    OrganicCertificationVerified = p.OrganicCertificationVerified,
                    Conventional = p.Conventional,
                    OrderedQuantity = p.OrderedQuantity,
                    QuantityUnit = p.QuantityUnit,
                    Temperature = p.Temperature,
                    TemperatureType = p.TemperatureType,
                    //Rebate = p.Rebate,
                    Price = p.Price,
                    Cost = p.Cost,

                    ShipperVendorCustomerId = p.ShipperVendorCustomerId,

                    PickupNumber = p.PickupNumber,
                    Label = p.Label
                })
                .ToList();

            //var orderCosts = dto.OrderCosts?
            //    .Select(c => new OrderCost
            //    {
            //        CostTypeId = c.CostTypeId,
            //        Amount = c.Amount,
            //        Notes = c.Notes
            //    })
            //    .ToList()
            //    ?? [];

            //var orderRoutes = dto.OrderRoutes?
            //    .Select(r => new OrderRoute
            //    {
            //        FromLocationId = r.FromLocationId,
            //        ToLocationId = r.ToLocationId,
            //        Sequence = r.Sequence
            //    })
            //    .ToList()
            //    ?? [];

            //var orderShipments = dto.OrderShipments?
            //    .Select(s => new OrderShipment
            //    {
            //        ShipmentTypeId = s.ShipmentTypeId,
            //        Weight = s.Weight,
            //        Quantity = s.Quantity
            //    })
            //    .ToList()
            //    ?? [];

            // 4. Persist atomically (Order + Products + Costs + Routes + Shipments)
            var orderId = await _orderRepository.CreateCompleteAsync(
                new CreateCompleteOrderCommand
                {
                    Order = order,
                    OrderProducts = orderProducts,
                    //OrderCosts = orderCosts,
                    //OrderRoutes = orderRoutes,
                    //OrderShipments = orderShipments
                    BuyerCustomerId = dto.BuyerCustomerId,
                    TotalCost = totalCost
                }
            );

            // 5. Restore OLD behavior for the rest (simple + safe)

            if (dto.OrderCosts?.Count > 0)
                foreach (var cost in dto.OrderCosts)
                {
                    cost.OrderId = orderId;
                    await _orderCostService.CreateOrderCostAsync(cost);
                }

            if (dto.OrderRoutes?.Count > 0)
                foreach (var route in dto.OrderRoutes)
                {
                    route.OrderId = orderId;
                    await _orderRouteService.CreateOrderRouteAsync(route);
                }

            if (dto.OrderShipments?.Count > 0)
                foreach (var shipment in dto.OrderShipments)
                {
                    shipment.OrderId = orderId;
                    await _orderShipmentService.CreateOrderShipmentAsync(shipment);
                }

            // 5. Create Transportation AFTER order exists (unchanged behavior)
            if (dto.Transportation != null)
            {
                var transportationId =
                    await _transportationService.CreateTransportationAsync(dto.Transportation);

                await UpdateOrderTransportationIdAsync(orderId, transportationId);
            }

            if (dto.Notes?.Count > 0)
                foreach (var note in dto.Notes)
                {
                    note.OrderId = orderId;
                    await _noteService.CreateNoteAsync(note);
                }

            // 6. Non-transactional extras (unchanged behavior)
            if (dto.OrderDocuments?.Count > 0)
                foreach (var doc in dto.OrderDocuments)
                    await _orderDocumentService.CreateOrderDocumentAsync(
                        new CreateOrderDocumentDto
                        {
                            OrderId = orderId,
                            DocumentId = doc.DocumentId
                        });

            if (dto.Invoices?.Count > 0)
                foreach (var invoice in dto.Invoices)
                {
                    invoice.OrderId = orderId;
                    await _invoiceService.CreateInvoiceAsync(invoice);
                }

            if (dto.Payments?.Count > 0)
                foreach (var payment in dto.Payments)
                    await _paymentService.CreatePaymentAsync(payment);

            if (dto.Deductions?.Count > 0)
                foreach (var deduction in dto.Deductions)
                    await _deductionService.CreateDeductionAsync(deduction);

            if (dto.FlexAttributes?.Count > 0)
                foreach (var attr in dto.FlexAttributes)
                {
                    attr.OrderId = orderId;
                    await _flexAttributeService.CreateFlexAttributeAsync(attr);
                }

            if (dto.LtlShipmentServiceWrappers?.Count > 0)
                foreach (var wrapper in dto.LtlShipmentServiceWrappers)
                    await _ltlShipmentServiceWrapperService.CreateLtlShipmentServiceWrapperAsync(wrapper);

            // 7. Deduct balance AFTER successful commit
            if (totalCost > 0)
            {
                await _customerService.DeductBalanceAsync(
                    dto.BuyerCustomerId,
                    totalCost,
                    orderId
                );

                order.BalanceDeducted = true;
                await _orderRepository.UpdateAsync(order);
            }

            return orderId;
        }

        public async Task<List<GetOrderDto>> GetOrdersByStatusAsync(int statusId)
        {
            return await _orderRepository.GetOrdersByStatusAsync(statusId);
        }

        public async Task<int> GetOrderCountByStatusAsync(int statusId)
        {
            return await _orderRepository.GetOrderCountByStatusAsync(statusId);
        }

        //Accounting Oriented

        //Navigator
        public async Task<OrderNavigationResponse> GetNavigationForPOAsync(int po)
        {
            var summary = await _orderRepository.GetSummaryByPOAsync(po);
            if (summary == null) return null;

            var previous = await _orderRepository.GetPreviousPOAsync(po);
            var next = await _orderRepository.GetNextPOAsync(po);
            var min = await _orderRepository.GetMinPOAsync();
            var max = await _orderRepository.GetMaxPOAsync();

            return new OrderNavigationResponse
            {
                Current = summary,
                PreviousPO = previous,
                NextPO = next,
                MinPO = min,
                MaxPO = max
            };
        }

        public async Task<OrderNavigationResponse?> GetNextFromPOAsync(int currentPo)
        {
            var nextPo = await _orderRepository.GetNextPOAsync(currentPo);
            if (nextPo == null) return null;

            return await GetNavigationForPOAsync(nextPo.Value);
        }

        public async Task<OrderNavigationResponse?> GetPreviousFromPOAsync(int currentPo)
        {
            var prevPo = await _orderRepository.GetPreviousPOAsync(currentPo);
            if (prevPo == null) return null;

            return await GetNavigationForPOAsync(prevPo.Value);
        }

        //LEGACY Navigator
        public async Task<OrderNavigationResponse> GetNavigationForLegacyPOAsync(int legacyPo, string? scopedUserId = null)
        {
            var summary = await _orderRepository.GetSummaryByLegacyPOAsync(legacyPo, scopedUserId);
            if (summary == null) return null;

            var previous = await _orderRepository.GetPreviousLegacyPOAsync(legacyPo, scopedUserId);
            var next = await _orderRepository.GetNextLegacyPOAsync(legacyPo, scopedUserId);
            var min = await _orderRepository.GetMinLegacyPOAsync(scopedUserId);
            var max = await _orderRepository.GetMaxLegacyPOAsync(scopedUserId);

            return new OrderNavigationResponse
            {
                Current = summary,
                PreviousPO = previous,
                NextPO = next,
                MinPO = min,
                MaxPO = max
            };
        }

        public async Task<OrderNavigationResponse?> GetNextFromLegacyPOAsync(int currentLegacyPo, string? scopedUserId = null)
        {
            var nextPo = await _orderRepository.GetNextLegacyPOAsync(currentLegacyPo, scopedUserId);
            if (nextPo == null) return null;

            return await GetNavigationForLegacyPOAsync(nextPo.Value, scopedUserId);
        }

        public async Task<OrderNavigationResponse?> GetPreviousFromLegacyPOAsync(int currentLegacyPo, string? scopedUserId = null)
        {
            var prevPo = await _orderRepository.GetPreviousLegacyPOAsync(currentLegacyPo, scopedUserId);
            if (prevPo == null) return null;

            return await GetNavigationForLegacyPOAsync(prevPo.Value, scopedUserId);
        }

        public async Task<int> GetMaxLegacyPOAsync(string? scopedUserId = null)
        {
            return await _orderRepository.GetMaxLegacyPOAsync(scopedUserId);
        }

        public async Task<int> GetMinLegacyPOAsync(string? scopedUserId = null)
        {
            return await _orderRepository.GetMinLegacyPOAsync(scopedUserId);
        }

        // Accounting
        //public async Task<List<ReceivableFlatDto>> GetReceivablesFlatAsync()
        //{
        //    return await _orderRepository.GetReceivablesFlatAsync();
        //}

        public async Task UpdateReceivableRowAsync(int orderId, UpdateReceivableRowDto dto)
        {
            await _orderRepository.UpdateOrderReceivableAsync(
                orderId,
                dto.IsReceived,
                dto.ReceivedCheckNumber,
                dto.ReceivedDate,
                dto.ReceivedDiscount
            );
        }

        public async Task BatchReceiveCustomerAsync(BatchReceiveCustomerDto dto)
        {
            var orderIds = dto.Allocations.Select(a => a.OrderId).ToList();
            var orders = await _orderRepository.GetOrdersByIdsAsync(orderIds);
            var orderMap = orders.ToDictionary(o => o.OrderId);
            var paymentRecords = new List<Payment>();

            foreach (var alloc in dto.Allocations)
            {
                if (!orderMap.TryGetValue(alloc.OrderId, out var o)) continue;

                var total = o.OrderProducts.Sum(op => op.Price * op.OrderedQuantity);
                var alreadyReceived = o.AmountReceived ?? 0m;
                var remaining = total - alreadyReceived - (o.ReceivedDiscount ?? 0m);
                var applied = Math.Min(alloc.Amount, Math.Max(0m, remaining));
                if (applied <= 0) continue;

                o.AmountReceived = alreadyReceived + applied;
                o.IsReceived = o.AmountReceived >= total - (o.ReceivedDiscount ?? 0m);
                o.ReceivedCheckNumber = dto.CheckNumber;
                o.ReceivedDate = dto.ReceivedDate;

                paymentRecords.Add(new Payment
                {
                    Type = PaymentType.Receivable,
                    OrderId = o.OrderId,
                    Amount = applied,
                    CheckNumber = dto.CheckNumber,
                    PaidDate = dto.ReceivedDate,
                    Notes = dto.Notes,
                    CreatedAt = DateTime.UtcNow
                });
            }

            await _orderRepository.BatchUpdateReceivablesAsync(orders, paymentRecords);
        }

        // Salesperson analytics
        public Task<int> CountByCreatedByAsync(string userId) =>
            _orderRepository.CountByCreatedByAsync(userId);

        public Task<int> CountByShareUserAsync(string userId) =>
            _orderRepository.CountByShareUserAsync(userId);

        public Task<PaginatedResult<SalesPersonOrderRowDto>> GetSalesPersonOrdersPagedAsync(SalesPersonOrderQueryParameters p) =>
            _orderRepository.GetSalesPersonOrdersPagedAsync(p);

        public Task<List<SalesPersonTeamStatsDto>> GetOrderStatusCountsByCreatedByAsync() =>
            _orderRepository.GetOrderStatusCountsByCreatedByAsync();
    }
}

//NOTE: Suspect to be removed
//public async Task UpdateOrderStatusAsyncOLD(int orderId, int newStatusId, string updatedByUserId)
//{
//    var order = await _orderRepository.GetByIdAsync(orderId) ?? throw new Exception("Order not found");

//    order.OrderStatusId = newStatusId;

//    order.UpdatedById = updatedByUserId;
//    order.LastUpdatedOn = DateTime.UtcNow;

//    await _orderRepository.UpdateAsync(order);

//    // Log the status change
//    var orderStatusHistoryDto = new CreateOrderStatusHistoryDto
//    {
//        OrderId = orderId,
//        OrderStatusId = newStatusId,
//        UpdatedByUserId = updatedByUserId
//    };

//    await _orderStatusHistoryService.CreateOrderStatusHistoryAsync(orderStatusHistoryDto);
//}

//NOTE: UNUSED - Suspect to be removed
//public async Task<int> CreateOrderAsync(CreateOrderDto orderDto)
//{
//    // Validate related entities using services
//    _ = await _customerService.GetCustomerByIdAsync(orderDto.BuyerCustomerId) ?? throw new Exception("Customer not found");

//    if (orderDto.CarrierId.HasValue)
//        _ = await _carrierService.GetCarrierByIdAsync(orderDto.CarrierId.Value)
//            ?? throw new Exception("Carrier not found");
//    //_ = await _vendorService.GetVendorByIdAsync(orderDto.VendorId) ?? throw new Exception("Vendor not found");
//    //_ = await _locationInfoService.GetLocationInfoByIdAsync(orderDto.OriginId) ?? throw new Exception("Origin not found");
//    //_ = await _locationInfoService.GetLocationInfoByIdAsync(orderDto.DestinationId) ?? throw new Exception("Destination not found");

//    try
//    {
//        var order = new Order
//        {
//            ShipDate = orderDto.ShipDate,
//            PONumber = await _counterService.GetNextPOAsync(),
//            CustomerPONumber = orderDto.CustomerPONumber,
//            ShipperPONumber = orderDto.ShipperPONumber,
//            CustomId = GenerateCustomId(),//orderDto.CustomId,
//                                          //IsParentOrder = orderDto.IsParentOrder,
//                                          //ParentOrderId = orderDto.ParentOrderId,
//                                          //OrderTypeId = orderDto.OrderTypeId,
//            OrderStatusId = orderDto.OrderStatusId,
//            PaymentTerms = orderDto.PaymentTerms,
//            Phase = orderDto.Phase,
//            LineItemNumberCounter = orderDto.LineItemNumberCounter,

//            CreatedById = orderDto.CreatedById,

//            //Additional Customer Role participants
//            BuyerCustomerId = orderDto.BuyerCustomerId,
//            //ShipperVendorCustomerId = orderDto.ShipperVendorCustomerId,
//            GrowerCustomerId = orderDto.GrowerCustomerId,
//            //Additional Customer Role participants

//            CarrierId = orderDto.CarrierId,
//            //VendorId = orderDto.VendorId,
//            //DirectionId = orderDto.DirectionId,
//            OriginId = orderDto.OriginId,
//            DestinationId = orderDto.DestinationId,
//            //StartDate = orderDto.StartDate,
//            //EndDate = orderDto.EndDate,
//            PickUpId = orderDto.PickUpId,
//            DeliveryId = orderDto.DeliveryId,
//            TotalMiles = orderDto.TotalMiles
//            //,
//            //Set in base repo
//            //CreatedDate = DateTime.UtcNow,
//            //LastUpdatedOn = DateTime.UtcNow,
//            //LaneId = orderDto.LaneId
//        };

//        await _orderRepository.AddAsync(order);

//        return order.OrderId;
//    }
//    catch (Exception ex)
//    {

//        throw ex;
//    }

//}

//NOTE: SHTINE UPDATE AUTHOR BY EDHE UPDATE TIME

//var order = await _orderRepository.GetByIdAsync(orderId) ?? throw new Exception("Order not found");

//var costIds = await _orderCostService.GetCostIdsByOrderIdAsync(orderId);
//var routeIds = await _orderRouteService.GetRouteIdsByOrderIdAsync(orderId);

//return new GetOrderDto
//{
//    PONumber = order.PONumber,
//    OrderId = order.OrderId,
//    CustomerPONumber = order.CustomerPONumber,
//    ShipperPONumber = order.ShipperPONumber,
//    CustomId = order.CustomId,
//    //IsParentOrder = order.IsParentOrder,
//    //ParentOrderId = order.ParentOrderId,
//    //OrderTypeId = order.OrderTypeId,
//    OrderStatusId = order.OrderStatusId,

//    Phase = order.Phase,
//    LineItemNumberCounter = order.LineItemNumberCounter,

//    CreatedById = order.CreatedById,
//    UpdatedById = order.UpdatedById,
//    CreatedDate = order.CreatedDate,
//    LastUpdatedOn = order.LastUpdatedOn,

//    //Additional Customer Role participants
//    BuyerCustomerId = order.BuyerCustomerId,
//    ShipperVendorCustomerId = order.ShipperVendorCustomerId,
//    GrowerCustomerId = order.GrowerCustomerId,
//    //Additional Customer Role participants

//    CarrierId = order.CarrierId,
//    //VendorId = order.VendorId,
//    //DirectionId = order.DirectionId,
//    OriginId = order.OriginId,
//    DestinationId = order.DestinationId,
//    //StartDate = order.StartDate,
//    //EndDate = order.EndDate,
//    ShipmentCount = order.ShipmentCount,
//    PickUpId = order.PickUpId,
//    DeliveryId = order.DeliveryId,
//    TotalMiles = order.TotalMiles,
//    //LaneId = order.LaneId,
//    //Fetch services
//    //NOTE: Products can be fetched by OrderProducts service injection and use?
//    //ProductIds = order.Products.Select(p => p.ProductId).ToList(),
//    CostIds = costIds,//[.. order.Costs.Select(c => c.CostId)],
//    RouteIds = routeIds,
//    //NOTE: Ignore for now, but they come from OrderShipments
//    //ShipmentIds = order.Shipments.Select(s => s.ShipmentId).ToList(),
//    //DriverIds = order.Drivers.Select(d => d.DriverId).ToList(),
//    //EquipmentIds = [.. order.Equipments.Select(e => e.EquipmentId)]
//};
