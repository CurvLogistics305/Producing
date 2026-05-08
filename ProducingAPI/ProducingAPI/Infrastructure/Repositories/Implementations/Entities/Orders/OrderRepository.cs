using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer;
using ProducingAPI.Core.Domain.DTOs.Entities.Locations;
using ProducingAPI.Core.Domain.DTOs.Entities.Locations.LocationInfo;
using ProducingAPI.Core.Domain.DTOs.Entities.Note;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderProduct;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderShare;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderStatus;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderSummary;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.SalesPeople;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Entities.Products;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Deliveries;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.PickUps;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Transportation;
using ProducingAPI.Core.Domain.DTOs.Entities.User;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.Flexes;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Extensions.Helpers;
using ProducingAPI.Infrastructure.Extensions.Queryables;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;
using System.Linq.Expressions;
using LtlSSW = ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.LtlShipmentServiceWrapper.LtlShipmentServiceWrapper;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Orders
{
    public class OrderRepository(ApplicationDbContext context) : BaseRepository<Order>(context), IOrderRepository
    {
        public async Task<List<Order>> SearchAsync(string query, int take = 5)
        {
            if (string.IsNullOrWhiteSpace(query))
                return [];

            var term = query.Trim();
            var isNumber = int.TryParse(term, out var parsedLegacyPo);

            return await _context.Orders
                .Include(o => o.BuyerCustomer)
                .Include(o => o.Carrier)
                .Include(o => o.OrderStatus)
                .Where(o =>
                    (o.CustomId != null && o.CustomId.Contains(term)) ||
                    (o.CustomerPONumber != null && o.CustomerPONumber.Contains(term)) ||
                    (o.ShipperPONumber != null && o.ShipperPONumber.Contains(term)) ||

                    // Proper int comparison
                    (isNumber && o.LegacyPO == parsedLegacyPo) ||

                    (o.BuyerCustomer != null && o.BuyerCustomer.Name.Contains(term)) ||
                    (o.Carrier != null && o.Carrier.Name.Contains(term)) ||
                    (o.OrderStatus != null && o.OrderStatus.Name.Contains(term)) ||

                    (o.CreatedBy != null &&
                        ((o.CreatedBy.FirstName + " " + o.CreatedBy.LastName).Contains(term) ||
                         o.CreatedBy.Email.Contains(term)))
                )
                .OrderByDescending(o => o.CreatedDate)
                .Take(take)
                .ToListAsync();
        }

        public async Task<List<Order>> GetOrdersByCustomerIdAsync(int customerId)
        {
            return await _context.Orders
                .Where(o => o.BuyerCustomerId == customerId)
                .ToListAsync();
        }

        public async Task<int> CreateCompleteAsync(CreateCompleteOrderCommand cmd)
        {
            using var tx = await _context.Database.BeginTransactionAsync();

            try
            {
                //await _context.Orders.AddAsync(cmd.Order);
                //await _context.SaveChangesAsync();
                await AddAsync(cmd.Order);

                var orderId = cmd.Order.OrderId;

                cmd.OrderProducts.ForEach(p => p.OrderId = orderId);
                //cmd.OrderCosts.ForEach(c => c.OrderId = orderId);
                //cmd.OrderRoutes.ForEach(r => r.OrderId = orderId);
                //cmd.OrderShipments.ForEach(s => s.OrderId = orderId);

                if (cmd.OrderProducts.Count != 0)
                    await _context.OrderProducts.AddRangeAsync(cmd.OrderProducts);

                //if (cmd.OrderCosts.Count != 0)
                //    await _context.OrderCosts.AddRangeAsync(cmd.OrderCosts);

                //if (cmd.OrderRoutes.Count != 0)
                //    await _context.OrderRoutes.AddRangeAsync(cmd.OrderRoutes);

                //if (cmd.OrderShipments.Count != 0)
                //    await _context.OrderShipments.AddRangeAsync(cmd.OrderShipments);

                // ⚠️ IMPORTANT: balance mutation is NOT done here
                // Repository does NOT call CustomerService

                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return orderId;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public Task<bool> LegacyPoExistsAsync(int legacyPo)
        {
            return _context.Orders.AnyAsync(o => o.LegacyPO == legacyPo);
        }

        private static readonly Expression<Func<Order, GetOrderDto>> OrderProjection = order => new GetOrderDto
        {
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
            OrderStatus = new GetOrderStatusDto
            {
                OrderStatusId = order.OrderStatus.OrderStatusId,
                Name = order.OrderStatus.Name
            },

            PaymentTerms = order.PaymentTerms,

            Phase = order.Phase,
            LineItemNumberCounter = order.LineItemNumberCounter,

            CreatedById = order.CreatedById,
            CreatedBy = order.CreatedBy == null ? null : new GetUserDto
            {
                UserId = order.CreatedById,
                FirstName = order.CreatedBy.FirstName,
                LastName = order.CreatedBy.LastName,
                Email = order.CreatedBy.Email,
                Title = order.CreatedBy.Title,
                AvatarUrl = order.CreatedBy.AvatarUrl
            },

            UpdatedById = order.UpdatedById,
            UpdatedBy = order.UpdatedBy == null ? null : new GetUserDto
            {
                UserId = order.UpdatedById,
                FirstName = order.UpdatedBy.FirstName,
                LastName = order.UpdatedBy.LastName,
                Email = order.UpdatedBy.Email,
                Title = order.UpdatedBy.Title,
                AvatarUrl = order.UpdatedBy.AvatarUrl
            },

            CreatedDate = order.CreatedDate,
            LastUpdatedOn = order.LastUpdatedOn,

            //CustomerId = order.CustomerId,
            //Customer = new GetCustomerDto
            //{
            //    CustomerId = order.Customer.CustomerId,
            //    Name = order.Customer.Name
            //},

            BuyerCustomerId = order.BuyerCustomerId,
            BuyerCustomer = order.BuyerCustomer == null ? null : new GetCustomerDto
            {
                CustomerId = order.BuyerCustomer.CustomerId,
                Name = order.BuyerCustomer.Name
            },

            //ShipperVendorCustomerId = order.ShipperVendorCustomerId,
            //ShipperVendorCustomer = order.ShipperVendorCustomer == null ? null : new GetCustomerDto
            //{
            //    CustomerId = order.ShipperVendorCustomer.CustomerId,
            //    Name = order.ShipperVendorCustomer.Name
            //},

            GrowerCustomerId = order.GrowerCustomerId,
            GrowerCustomer = order.GrowerCustomer == null ? null : new GetCustomerDto
            {
                CustomerId = order.GrowerCustomer.CustomerId,
                Name = order.GrowerCustomer.Name
            },

            //VendorCustomerId = order.VendorCustomerId,
            //VendorCustomer = order.VendorCustomer == null ? null : new GetCustomerDto
            //{
            //    CustomerId = order.VendorCustomer.CustomerId,
            //    Name = order.VendorCustomer.Name
            //},

            CarrierId = order.CarrierId,
            Carrier = order.Carrier == null ? null : new GetCarrierDto
            {
                CarrierId = order.Carrier.CarrierId,
                Name = order.Carrier.Name
            },

            TransportationId = order.TransportationId,

            Transportation = order.Transportation == null ? null : new GetTransportationDto
            {
                TransportationId = order.Transportation.TransportationId,

                TransportCode = order.Transportation.TransportCode,

                CarrierId = order.Transportation.CarrierId,

                Carrier = order.Transportation.Carrier == null ? null : new GetCarrierDto
                {
                    CarrierId = order.Transportation.Carrier.CarrierId,
                    Name = order.Transportation.Carrier.Name
                },

                CarrierEmail = order.Transportation.CarrierEmail,

                FreightUOM = order.Transportation.FreightUOM,
                FreightCost = order.Transportation.FreightCost ?? 0,
                FreightPrice = order.Transportation.FreightPrice ?? 0,
                FreightBilling = order.Transportation.FreightBilling,

                VehicleNumber = order.Transportation.VehicleNumber,
                TrailerNumber = order.Transportation.TrailerNumber,
                InvoiceNumber = order.Transportation.InvoiceNumber,

                AccountingHold = order.Transportation.AccountingHold,
                HideCarrier = order.Transportation.HideCarrier,

                CarrierName = order.Transportation.CarrierName,
                FreightMethod = order.Transportation.FreightMethod,
                RecorderNumber = order.Transportation.RecorderNumber,
                Temperature = order.Transportation.Temperature
            },

            //VendorId = order.VendorId,
            //DirectionId = order.DirectionId,
            OriginId = order.OriginId,
            Origin = order.Origin == null ? null : new GetLocationInfoDto
            {
                LocationInfoId = order.OriginId.Value,

                LocationId = order.Origin.LocationId,
                Location = order.Origin.Location == null ? null : new GetLocationDto
                {
                    LocationId = order.Origin.Location.LocationId,
                    Name = order.Origin.Location.Name,
                    LoCode = order.Origin.Location.LoCode,
                    City = order.Origin.Location.City,
                },

                AppointmentId = order.Origin.AppointmentId
            },

            DestinationId = order.DestinationId,
            Destination = order.Destination == null ? null : new GetLocationInfoDto
            {
                LocationInfoId = order.DestinationId.Value,

                LocationId = order.Destination.LocationId,
                Location = order.Destination.Location == null ? null : new GetLocationDto
                {
                    LocationId = order.Destination.Location.LocationId,
                    Name = order.Destination.Location.Name,
                    LoCode = order.Destination.Location.LoCode,
                    City = order.Destination.Location.City,
                },

                AppointmentId = order.Destination.AppointmentId
            },

            //StartDate = order.StartDate,
            //EndDate = order.EndDate,
            ShipmentCount = order.ShipmentCount,

            PickUpId = order.PickUpId,
            PickUp = order.PickUp == null ? null : new GetPickUpDto
            {
                PickUpId = order.PickUp.PickUpId,
                PlannedDateTime = order.PickUp.PlannedDateTime
            },

            DeliveryId = order.DeliveryId,
            Delivery = order.Delivery == null ? null : new GetDeliveryDto
            {
                DeliveryId = order.Delivery.DeliveryId,
                PlannedDateTime = order.Delivery.PlannedDateTime
            },

            TotalMiles = order.TotalMiles,
            TotalCost = order.TotalCost,
            //,LaneId = order.LaneId

            OrderProducts = order.OrderProducts.Select(op => new GetOrderProductDto
            {
                Id = op.Id,
                OrderId = op.OrderId,

                ProductId = op.ProductId,
                Product = new GetProductDto
                {
                    ProductId = op.Product.ProductId,
                    Name = op.Product.Name,
                    //ADD MORE IF NEEDED
                },

                OrderedQuantity = op.OrderedQuantity,
                QuantityUnit = op.QuantityUnit,

                UOM = op.UOM,
                Pallets = op.Pallets,

                Temperature = op.Temperature,
                TemperatureType = op.TemperatureType,

                Price = op.Price,
                Cost = op.Cost,

                ShipperVendorCustomerId = op.ShipperVendorCustomerId,
                ShipperVendorCustomer = op.ShipperVendorCustomer == null ? null : new GetCustomerDto
                {
                    CustomerId = op.ShipperVendorCustomer.CustomerId,
                    Name = op.ShipperVendorCustomer.Name
                },

                PickupNumber = op.PickupNumber,
                Label = op.Label,

                RequiresOrganicCertification = op.RequiresOrganicCertification,
                OrganicCertificationVerified = op.OrganicCertificationVerified,
                Conventional = op.Conventional
            }).ToList(),

            OrderNotes = order.Notes.Select(n => new GetNoteDto
            {
                NoteId = n.NoteId,
                Content = n.Content,
                OrderId = n.OrderId,
                CreatedById = n.CreatedById,
                CreatedBy = n.CreatedBy == null ? null : new GetUserDto
                {
                    UserId = n.CreatedById,
                    FirstName = n.CreatedBy.FirstName,
                    LastName = n.CreatedBy.LastName,
                    Email = n.CreatedBy.Email,
                    Title = n.CreatedBy.Title,
                    AvatarUrl = n.CreatedBy.AvatarUrl
                },
                UpdatedById = n.UpdatedById,
                UpdatedBy = n.UpdatedBy == null ? null : new GetUserDto
                {
                    UserId = n.UpdatedById,
                    FirstName = n.UpdatedBy.FirstName,
                    LastName = n.UpdatedBy.LastName,
                    Email = n.UpdatedBy.Email,
                    Title = n.UpdatedBy.Title,
                    AvatarUrl = n.UpdatedBy.AvatarUrl
                },
                CreatedDate = n.CreatedDate,
                LastUpdatedOn = n.LastUpdatedOn
            }).ToList(),

            OrderShares = order.OrderShares.Select(s => new GetOrderShareDto
            {
                Id = s.Id,
                OrderId = s.OrderId,
                UserId = s.UserId,
                User = s.User == null ? null : new GetUserDto
                {
                    UserId = s.UserId,
                    FirstName = s.User.FirstName,
                    LastName = s.User.LastName,
                    Email = s.User.Email
                }
            }).ToList()
        };

        public async Task<PaginatedResult<GetOrderDto>> GetOrdersPaginatedAsync(OrderQueryParameters parameters)
        {
            // 1) Base query (no Includes needed for projection)
            var query = _context.Orders.AsQueryable();

            if (!string.IsNullOrEmpty(parameters.ScopedUserId))
                query = query.Where(o =>
                    o.CreatedById == parameters.ScopedUserId ||
                    o.OrderShares.Any(os => os.UserId == parameters.ScopedUserId));

            // 2) Filters
            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var term = parameters.SearchTerm.Trim().ToLower();
                var isNumericTerm = int.TryParse(parameters.SearchTerm.Trim(), out var numericTerm);

                query = query.Where(o =>
                    o.CustomId.ToLower().Contains(term) ||
                    (isNumericTerm && o.LegacyPO == numericTerm) ||
                    o.BuyerCustomer.Name.ToLower().Contains(term) ||
                    (o.GrowerCustomer != null && o.GrowerCustomer.Name.ToLower().Contains(term)) ||
                    (o.Carrier != null && o.Carrier.Name.ToLower().Contains(term)) ||
                    o.OrderStatus.Name.ToLower().Contains(term) ||
                    (o.CustomerPONumber != null && o.CustomerPONumber.ToLower().Contains(term)) ||
                    (o.ShipperPONumber != null && o.ShipperPONumber.ToLower().Contains(term)) ||
                    (o.CreatedBy.FirstName + " " + o.CreatedBy.LastName).ToLower().Contains(term) ||
                    (o.UpdatedBy.FirstName + " " + o.UpdatedBy.LastName).ToLower().Contains(term) ||
                    o.Origin.Location.Name.ToLower().Contains(term) ||
                    o.Destination.Location.Name.ToLower().Contains(term)
                );
            }

            if (!string.IsNullOrWhiteSpace(parameters.CustomId))
                query = query.Where(o => o.CustomId.Contains(parameters.CustomId));

            if (parameters.OrderStatusId.HasValue)
                query = query.Where(o => o.OrderStatusId == parameters.OrderStatusId.Value);

            if (parameters.BuyerCustomerId.HasValue)
                query = query.Where(o => o.BuyerCustomerId == parameters.BuyerCustomerId.Value);

            //if (parameters.ShipperVendorCustomerId.HasValue)
            //    query = query.Where(o => o.ShipperVendorCustomerId == parameters.ShipperVendorCustomerId.Value);

            if (parameters.GrowerCustomerId.HasValue)
                query = query.Where(o => o.GrowerCustomerId == parameters.GrowerCustomerId.Value);

            if (parameters.CarrierId.HasValue)
                query = query.Where(o => o.CarrierId == parameters.CarrierId.Value);

            if (parameters.IsReceived.HasValue)
                query = query.Where(o => o.IsReceived == parameters.IsReceived.Value);

            if (parameters.LegacyPO.HasValue)
                query = query.Where(o => o.LegacyPO == parameters.LegacyPO.Value);

            if (!string.IsNullOrWhiteSpace(parameters.CustomerPONumber))
                query = query.Where(o => o.CustomerPONumber != null && o.CustomerPONumber.Contains(parameters.CustomerPONumber));

            if (!string.IsNullOrWhiteSpace(parameters.ShipperPONumber))
                query = query.Where(o => o.ShipperPONumber != null && o.ShipperPONumber.Contains(parameters.ShipperPONumber));

            //if (parameters.StartDateFrom.HasValue)
            //    query = query.Where(o => o.StartDate >= parameters.StartDateFrom.Value);

            //if (parameters.StartDateTo.HasValue)
            //{
            //    var toDate = parameters.StartDateTo.Value.Date.AddDays(1);
            //    query = query.Where(o => o.StartDate < toDate);
            //}

            //if (parameters.EndDateFrom.HasValue)
            //    query = query.Where(o => o.EndDate >= parameters.EndDateFrom.Value);

            //if (parameters.EndDateTo.HasValue)
            //{
            //    var toDate = parameters.EndDateTo.Value.Date.AddDays(1);
            //    query = query.Where(o => o.EndDate < toDate);
            //}

            // 3) Sort map (allowed sort fields)
            var sortMap = new Dictionary<string, Expression<Func<Order, object>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["CustomId"] = o => o.CustomId,
                ["LegacyPO"] = o => (object)(o.LegacyPO ?? 0),
                ["ShipDate"] = o => o.ShipDate,
                ["PlannedShipDate"] = o => o.PlannedShipDate,
                ["ActualShipDate"] = o => o.ActualShipDate,
                ["PlannedDeliveryDate"] = o => o.PlannedDeliveryDate,
                ["ActualDeliveryDate"] = o => o.ActualDeliveryDate,
                ["BuyerCustomer"] = o => o.BuyerCustomer.Name ?? string.Empty,
                ["GrowerCustomer"] = o => o.GrowerCustomer.Name ?? string.Empty,
                ["Carrier"] = o => o.Carrier.Name ?? string.Empty,
                ["CreatedDate"] = o => o.CreatedDate,
                ["LastUpdatedOn"] = o => o.LastUpdatedOn,
                ["OrderStatus"] = o => o.OrderStatus.Name ?? string.Empty,
                ["CreatedBy"] = o => o.CreatedBy.LastName ?? string.Empty,
                ["UpdatedBy"] = o => o.UpdatedBy.LastName ?? string.Empty
            };

            // 4) Projection


            // 5) Delegate to PaginateAsync
            return await query.PaginateAsync(
                pageNumber: parameters.PageNumber,
                pageSize: parameters.PageSize,
                sortBy: parameters.SortBy,
                sortDirection: parameters.SortDirection,
                sortSelectors: sortMap,
                projection: OrderProjection
            );
        }

        public Task<GetOrderDto?> GetOrderDetailsByIdAsync(int orderId)
        {
            return _context.Orders
                .AsNoTracking()
                .Where(o => o.OrderId == orderId)
                .Select(OrderProjection)
                .FirstOrDefaultAsync();
        }

        public async Task<List<GetOrderDto>> GetOrdersByStatusAsync(int statusId)
        {
            return await _context.Orders
                .AsNoTracking()
                .Where(o => o.OrderStatusId == statusId)
                .Select(OrderProjection)
                .ToListAsync();
        }

        public async Task<int> GetOrderCountByStatusAsync(int statusId)
        {
            return await _context.Orders
                .CountAsync(o => o.OrderStatusId == statusId);
        }

        //Accounting Oriented

        //Navigator
        public async Task<OrderSummaryDto> GetSummaryByPOAsync(int po)
        {
            return await _context.Orders
                .Where(o => o.PONumber == po)
                .Select(o => new OrderSummaryDto
                {
                    OrderId = o.OrderId,

                    LegacyPO = o.LegacyPO,

                    ShipDate = o.ShipDate,

                    PlannedShipDate = o.PlannedShipDate,
                    ActualShipDate = o.ActualShipDate,

                    PlannedDeliveryDate = o.PlannedDeliveryDate,
                    ActualDeliveryDate = o.ActualDeliveryDate,

                    PONumber = o.PONumber,
                    CustomerPONumber = o.CustomerPONumber,
                    ShipperPONumber = o.ShipperPONumber,
                    CustomId = o.CustomId,

                    OrderStatusName = o.OrderStatus.Name,
                    Phase = o.Phase,

                    BuyerName = o.BuyerCustomer.Name,
                    GrowerName = o.GrowerCustomer != null ? o.GrowerCustomer.Name : null,

                    CarrierName = o.Carrier != null ? o.Carrier.Name : null,

                    OriginName = o.Origin != null ? o.Origin.Location.Name : null,
                    OriginCity = o.Origin != null ? o.Origin.Location.City : null,
                    DestinationName = o.Destination != null ? o.Destination.Location.Name : null,
                    DestinationCity = o.Destination != null ? o.Destination.Location.City : null,

                    RouteDisplay =
                        (o.Origin != null ? o.Origin.Location.City : "N/A")
                        + " → " +
                        (o.Destination != null ? o.Destination.Location.City : "N/A"),

                    PickupPlannedDateTime = o.PickUp != null ? o.PickUp.PlannedDateTime : null,
                    DeliveryPlannedDateTime = o.Delivery != null ? o.Delivery.PlannedDateTime : null,

                    PickupStatus = o.PickUp == null ? "Not scheduled" : "Scheduled",
                    DeliveryStatus = o.Delivery == null ? "Not scheduled" : "Scheduled",

                    ProductCount = o.OrderProducts.Count,
                    ProductsLabel = o.OrderProducts.Count == 1
                        ? "1 product"
                        : o.OrderProducts.Count + " products",

                    Products = o.OrderProducts
                        .Select(op => new OrderProductSummaryDto
                        {
                            ProductId = op.ProductId,
                            ProductName = op.Product.Name,
                            OrderedQuantity = op.OrderedQuantity,
                            QuantityUnit = op.QuantityUnit,
                            Price = op.Price,
                            Cost = op.Cost,
                            ShipperVendorName = op.ShipperVendorCustomer != null ? op.ShipperVendorCustomer.Name : null,
                            PickupNumber = op.PickupNumber,
                            Label = op.Label
                        })
                        .ToList(),

                    TotalPrice = o.OrderProducts.Sum(p => p.Price * p.OrderedQuantity),
                    TotalCost = o.OrderProducts.Sum(p => p.Cost * p.OrderedQuantity),

                    InvoiceDate = o.InvoiceDate,
                    PaymentDate = o.PaymentDate,
                    HasInvoice = o.InvoiceDate != null,
                    HasPayment = o.PaymentDate != null
                })
                .FirstOrDefaultAsync();
        }

        public async Task<int?> GetNextPOAsync(int po)
        {
            return await _context.Orders
                .Where(o => o.PONumber > po)
                .OrderBy(o => o.PONumber)
                .Select(o => o.PONumber)
                .FirstOrDefaultAsync();
        }

        public async Task<int?> GetPreviousPOAsync(int po)
        {
            return await _context.Orders
                .Where(o => o.PONumber < po)
                .OrderByDescending(o => o.PONumber)
                .Select(o => o.PONumber)
                .FirstOrDefaultAsync();
        }

        public async Task<int> GetMinPOAsync()
        {
            return await _context.Orders.MinAsync(o => (int?)o.PONumber) ?? 0;
        }

        public async Task<int> GetMaxPOAsync()
        {
            return await _context.Orders.MaxAsync(o => (int?)o.PONumber) ?? 0;
        }

        private IQueryable<Order> ApplyScopeFilter(IQueryable<Order> query, string? scopedUserId)
        {
            if (string.IsNullOrEmpty(scopedUserId)) return query;
            return query.Where(o =>
                o.CreatedById == scopedUserId ||
                o.OrderShares.Any(os => os.UserId == scopedUserId));
        }

        //LEGACY Navigator
        public async Task<OrderSummaryDto> GetSummaryByLegacyPOAsync(int legacyPo, string? scopedUserId = null)
        {
            return await ApplyScopeFilter(_context.Orders.AsNoTracking(), scopedUserId)
                .Where(o => o.LegacyPO == legacyPo)
                .Select(o => new OrderSummaryDto
                {
                    OrderId = o.OrderId,

                    LegacyPO = o.LegacyPO,

                    ShipDate = o.ShipDate,

                    PlannedShipDate = o.PlannedShipDate,
                    ActualShipDate = o.ActualShipDate,

                    PlannedDeliveryDate = o.PlannedDeliveryDate,
                    ActualDeliveryDate = o.ActualDeliveryDate,

                    PONumber = o.PONumber,
                    CustomerPONumber = o.CustomerPONumber,
                    ShipperPONumber = o.ShipperPONumber,
                    CustomId = o.CustomId,

                    OrderStatusName = o.OrderStatus.Name,
                    Phase = o.Phase,

                    BuyerName = o.BuyerCustomer.Name,
                    GrowerName = o.GrowerCustomer != null ? o.GrowerCustomer.Name : null,

                    CarrierName = o.Carrier != null ? o.Carrier.Name : null,

                    OriginName = o.Origin != null ? o.Origin.Location.Name : null,
                    OriginCity = o.Origin != null ? o.Origin.Location.City : null,
                    DestinationName = o.Destination != null ? o.Destination.Location.Name : null,
                    DestinationCity = o.Destination != null ? o.Destination.Location.City : null,

                    RouteDisplay =
                        (o.Origin != null ? o.Origin.Location.City : "N/A")
                        + " → " +
                        (o.Destination != null ? o.Destination.Location.City : "N/A"),

                    PickupPlannedDateTime = o.PickUp != null ? o.PickUp.PlannedDateTime : null,
                    DeliveryPlannedDateTime = o.Delivery != null ? o.Delivery.PlannedDateTime : null,

                    PickupStatus = o.PickUp == null ? "Not scheduled" : "Scheduled",
                    DeliveryStatus = o.Delivery == null ? "Not scheduled" : "Scheduled",

                    ProductCount = o.OrderProducts.Count,
                    ProductsLabel = o.OrderProducts.Count == 1
                        ? "1 product"
                        : o.OrderProducts.Count + " products",

                    Products = o.OrderProducts
                        .Select(op => new OrderProductSummaryDto
                        {
                            ProductId = op.ProductId,
                            ProductName = op.Product.Name,
                            OrderedQuantity = op.OrderedQuantity,
                            QuantityUnit = op.QuantityUnit,
                            Price = op.Price,
                            Cost = op.Cost,
                            ShipperVendorName = op.ShipperVendorCustomer != null ? op.ShipperVendorCustomer.Name : null,
                            PickupNumber = op.PickupNumber,
                            Label = op.Label
                        })
                        .ToList(),

                    TotalPrice = o.OrderProducts.Sum(p => p.Price * p.OrderedQuantity),
                    TotalCost = o.OrderProducts.Sum(p => p.Cost * p.OrderedQuantity),

                    InvoiceDate = o.InvoiceDate,
                    PaymentDate = o.PaymentDate,
                    HasInvoice = o.InvoiceDate != null,
                    HasPayment = o.PaymentDate != null
                })
                .FirstOrDefaultAsync();
        }

        public async Task<int?> GetNextLegacyPOAsync(int legacyPo, string? scopedUserId = null)
        {
            return await ApplyScopeFilter(_context.Orders, scopedUserId)
                .Where(o => o.LegacyPO != null && o.LegacyPO > legacyPo)
                .OrderBy(o => o.LegacyPO)
                .Select(o => o.LegacyPO)
                .FirstOrDefaultAsync();
        }

        public async Task<int?> GetPreviousLegacyPOAsync(int legacyPo, string? scopedUserId = null)
        {
            return await ApplyScopeFilter(_context.Orders, scopedUserId)
                .Where(o => o.LegacyPO != null && o.LegacyPO < legacyPo)
                .OrderByDescending(o => o.LegacyPO)
                .Select(o => o.LegacyPO)
                .FirstOrDefaultAsync();
        }

        public async Task<int> GetMaxLegacyPOAsync(string? scopedUserId = null)
        {
            return await ApplyScopeFilter(_context.Orders, scopedUserId)
                .Where(o => o.LegacyPO != null)
                .MaxAsync(o => (int?)o.LegacyPO) ?? 0;
        }

        public async Task<int> GetMinLegacyPOAsync(string? scopedUserId = null)
        {
            return await ApplyScopeFilter(_context.Orders, scopedUserId)
                .Where(o => o.LegacyPO != null)
                .MinAsync(o => (int?)o.LegacyPO) ?? 0;
        }

        public async Task UpdateOrderReceivableAsync(int orderId, bool isReceived, string? receivedCheckNumber, DateTime? receivedDate, decimal? receivedDiscount)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.OrderId == orderId)
                ?? throw new Exception($"Order {orderId} not found.");

            order.IsReceived = isReceived;
            order.ReceivedCheckNumber = receivedCheckNumber;
            order.ReceivedDate = receivedDate;
            order.ReceivedDiscount = receivedDiscount;

            await _context.SaveChangesAsync();
        }

        public async Task<List<Order>> GetOrdersByIdsAsync(List<int> ids)
        {
            return await _context.Orders
                .Include(o => o.OrderProducts)
                .Include(o => o.Payments)
                .Where(o => ids.Contains(o.OrderId))
                .ToListAsync();
        }

        public async Task BatchUpdateReceivablesAsync(List<Order> orders, List<Payment> payments)
        {
            _context.Payments.AddRange(payments);
            await _context.SaveChangesAsync();
        }

        //Documents
        public Task<Order> GetOrderWithAllDetails(int orderId)
        {
            return _context.Orders
                .Include(o => o.CreatedBy)
                .Include(o => o.Carrier)
                .Include(o => o.Transportation)
                .Include(o => o.BuyerCustomer)
                //.Include(o => o.ShipperVendorCustomer)
                .Include(o => o.GrowerCustomer)
                .Include(o => o.Origin)
                .Include(o => o.Destination)
                .Include(o => o.OrderProducts)
                    .ThenInclude(op => op.Product)
                        .ThenInclude(p => p.Country)
                .Include(o => o.OrderProducts)
                    .ThenInclude(op => op.Product.Weight)
                .Include(o => o.OrderProducts)
                    .ThenInclude(op => op.ShipperVendorCustomer)
                .Include(o => o.PickUp)
                .Include(o => o.Delivery)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);
        }
        //return _context.Orders

        //    .Include(o => o.BuyerCustomer)
        //        .ThenInclude(c => c.Addresses)
        //        .ThenInclude(c => c.// to get primary address
        //    .Include(o => o.Carrier)
        //    .Include(o => o.Transportation)
        //    .Include(o => o.PickUp)
        //    .Include(o => o.Delivery)
        //    .Include(o => o.Origin)
        //        .ThenInclude(loc => loc.Location)
        //    .Include(o => o.Destination)
        //        .ThenInclude(loc => loc.Location)
        //    .FirstOrDefaultAsync(o => o.OrderId == orderId);


        // Salesperson analytics
        public async Task<int> CountByCreatedByAsync(string userId) =>
            await _context.Orders.CountAsync(o => o.CreatedById == userId);

        public async Task<int> CountByShareUserAsync(string userId) =>
            await _context.OrderShares.CountAsync(os => os.UserId == userId);

        public async Task<PaginatedResult<SalesPersonOrderRowDto>> GetSalesPersonOrdersPagedAsync(SalesPersonOrderQueryParameters p)
        {
            IQueryable<Order> query = p.Scope == "shared"
                ? _context.Orders.Where(o => o.OrderShares.Any(os => os.UserId == p.UserId))
                : _context.Orders.Where(o => o.CreatedById == p.UserId);

            if (p.StatusId.HasValue) query = query.Where(o => o.OrderStatusId == p.StatusId);
            if (p.DateFrom.HasValue) query = query.Where(o => o.ShipDate >= p.DateFrom);
            if (p.DateTo.HasValue) query = query.Where(o => o.ShipDate <= p.DateTo);

            var total = await query.CountAsync();

            var items = await query
                .OrderByDescending(o => o.ShipDate)
                .Skip((p.PageNumber - 1) * p.PageSize)
                .Take(p.PageSize)
                .Select(o => new SalesPersonOrderRowDto
                {
                    OrderId = o.OrderId,
                    LegacyPO = o.LegacyPO,
                    CustomerName = o.BuyerCustomer != null ? o.BuyerCustomer.Name : "—",
                    ShipDate = o.ShipDate,
                    StatusName = o.OrderStatus != null ? o.OrderStatus.Name : "—",
                    StatusId = o.OrderStatusId,
                    Revenue = o.OrderProducts.Sum(op => op.Price * op.OrderedQuantity),
                    COGS = o.OrderProducts.Sum(op => op.Cost * op.OrderedQuantity),
                    GrossProfit = o.OrderProducts.Sum(op => (op.Price - op.Cost) * op.OrderedQuantity)
                })
                .ToListAsync();

            return new PaginatedResult<SalesPersonOrderRowDto> { Items = items, TotalCount = total };
        }

        public async Task<List<SalesPersonTeamStatsDto>> GetOrderStatusCountsByCreatedByAsync()
        {
            // Orders the person created
            var created = await _context.Orders
                .Where(o => o.CreatedById != null)
                .Select(o => new
                {
                    UserId    = o.CreatedById!,
                    FirstName = o.CreatedBy != null ? o.CreatedBy.FirstName : string.Empty,
                    LastName  = o.CreatedBy != null ? o.CreatedBy.LastName  : string.Empty,
                    o.OrderId,
                    o.OrderStatusId
                })
                .ToListAsync();

            // OrderShare records: each row = an order shared WITH a specific user (they are the recipient)
            var shared = await _context.OrderShares
                .Select(os => new
                {
                    UserId    = os.UserId,
                    FirstName = os.User != null ? os.User.FirstName : string.Empty,
                    LastName  = os.User != null ? os.User.LastName  : string.Empty,
                    os.OrderId,
                    OrderStatusId = os.Order.OrderStatusId
                })
                .ToListAsync();

            // Orders that appear in any OrderShare record (i.e. were shared with at least one person)
            var sharedOrderIdSet = new HashSet<int>(shared.Select(s => s.OrderId));

            // Per-person lookup tables for the new breakdown columns
            var createdByUser    = created.GroupBy(x => x.UserId).ToDictionary(g => g.Key, g => g.ToList());
            var sharedWithUser   = shared.GroupBy(x => x.UserId).ToDictionary(g => g.Key, g => g.ToList());

            // Merge, deduplicate by (UserId, OrderId) so shared+created orders aren't double-counted
            var all = created
                .Select(x => (x.UserId, x.FirstName, x.LastName, x.OrderId, x.OrderStatusId))
                .Concat(shared.Select(x => (x.UserId, x.FirstName, x.LastName, x.OrderId, x.OrderStatusId)))
                .DistinctBy(x => (x.UserId, x.OrderId))
                .ToList();

            return all
                .GroupBy(r => new { r.UserId, r.FirstName, r.LastName })
                .Select(g =>
                {
                    var ownCreated   = createdByUser.GetValueOrDefault(g.Key.UserId) ?? [];
                    var participating = sharedWithUser.GetValueOrDefault(g.Key.UserId) ?? [];
                    return new SalesPersonTeamStatsDto
                    {
                        SalesPersonId         = g.Key.UserId,
                        SalesPersonName       = $"{g.Key.FirstName} {g.Key.LastName}".Trim(),
                        TotalOrderCount       = g.Count(),
                        ActiveOrderCount      = g.Count(r => r.OrderStatusId >= 1 && r.OrderStatusId <= 5),
                        VoidedCount           = g.Count(r => r.OrderStatusId == 7),
                        CancelledCount        = g.Count(r => r.OrderStatusId == 8),
                        AloneOrderCount       = ownCreated.Count(o => !sharedOrderIdSet.Contains(o.OrderId)),
                        ParticipatingOrderCount = participating.Count
                    };
                })
                .ToList();
        }
    }
}

//public async Task<List<Order>> GetOrdersByParentOrderIdAsync(int parentOrderId)
//{
//    return await _context.Orders
//        .Where(o => o.ParentOrderId == parentOrderId)
//        .ToListAsync();
//}

//public async Task<List<GetParentOrderDto>> GetParentOrdersAsync()
//{
//    return await _context.Orders
//        .Where(o => o.IsParentOrder)
//        .Select(o => new GetParentOrderDto
//        {
//            OrderId = o.OrderId,
//            CustomId = o.CustomId
//        })
//        .ToListAsync();
//}

//PREVIOUS v1
//public async Task<PaginatedResult<GetOrderDto>> GetOrdersAsyncV1(OrderQueryParameters parameters)
//{
//    var query = _context.Orders.AsQueryable();

//    if (!string.IsNullOrWhiteSpace(parameters.CustomId))
//        query = query.Where(o => o.CustomId.Contains(parameters.CustomId));

//    if (parameters.OrderStatusId.HasValue)
//        query = query.Where(o => o.OrderStatusId == parameters.OrderStatusId.Value);

//    if (parameters.BuyerCustomerId.HasValue)
//        query = query.Where(o => o.BuyerCustomerId == parameters.BuyerCustomerId.Value);

//    if (parameters.CarrierId.HasValue)
//        query = query.Where(o => o.CarrierId == parameters.CarrierId.Value);

//    //if (parameters.StartDateFrom.HasValue)
//    //    query = query.Where(o => o.StartDate >= parameters.StartDateFrom.Value);

//    //if (parameters.StartDateTo.HasValue)
//    //    query = query.Where(o => o.StartDate <= parameters.StartDateTo.Value);

//    // Sorting
//    query = parameters.SortBy switch
//    {
//        "CustomId" => parameters.SortDirection == "asc"
//            ? query.OrderBy(o => o.CustomId)
//            : query.OrderByDescending(o => o.CustomId),

//        _ => parameters.SortDirection == "asc"
//            ? query.OrderBy(o => o.CreatedDate)
//            : query.OrderByDescending(o => o.CreatedDate),
//    };

//    var totalCount = await query.CountAsync();

//    var items = await query
//        .Skip((parameters.PageNumber - 1) * parameters.PageSize)
//        .Take(parameters.PageSize)
//        .Select(order => new GetOrderDto
//        {
//            OrderId = order.OrderId,
//            CustomId = order.CustomId,
//            //IsParentOrder = order.IsParentOrder,
//            //ParentOrderId = order.ParentOrderId,
//            //OrderTypeId = order.OrderTypeId,
//            OrderStatusId = order.OrderStatusId,
//            OrderStatus = new GetOrderStatusDto
//            {
//                OrderStatusId = order.OrderStatus.OrderStatusId,
//                Name = order.OrderStatus.Name
//            },
//            Phase = order.Phase,
//            LineItemNumberCounter = order.LineItemNumberCounter,

//            CreatedById = order.CreatedById,
//            UpdatedById = order.UpdatedById,

//            CreatedDate = order.CreatedDate,
//            LastUpdatedOn = order.LastUpdatedOn,

//            //CustomerId = order.CustomerId,
//            //Customer = new GetCustomerDto
//            //{
//            //    CustomerId = order.Customer.CustomerId,
//            //    Name = order.Customer.Name
//            //},
//            BuyerCustomerId = order.BuyerCustomerId,
//            BuyerCustomer = order.BuyerCustomer == null ? null : new GetCustomerDto
//            {
//                CustomerId = order.BuyerCustomer.CustomerId,
//                Name = order.BuyerCustomer.Name
//            },

//            ShipperVendorCustomerId = order.ShipperVendorCustomerId,
//            ShipperVendorCustomer = order.ShipperVendorCustomer == null ? null : new GetCustomerDto
//            {
//                CustomerId = order.ShipperVendorCustomer.CustomerId,
//                Name = order.ShipperVendorCustomer.Name
//            },

//            GrowerCustomerId = order.GrowerCustomerId,
//            GrowerCustomer = order.GrowerCustomer == null ? null : new GetCustomerDto
//            {
//                CustomerId = order.GrowerCustomer.CustomerId,
//                Name = order.GrowerCustomer.Name
//            },

//            CarrierId = order.CarrierId,
//            Carrier = new GetCarrierDto
//            {
//                CarrierId = order.Carrier.CarrierId,
//                Name = order.Carrier.Name
//            },
//            //VendorId = order.VendorId,
//            //DirectionId = order.DirectionId,
//            OriginId = order.OriginId,
//            DestinationId = order.DestinationId,
//            //StartDate = order.StartDate,
//            //EndDate = order.EndDate,
//            ShipmentCount = order.ShipmentCount,
//            PickUpId = order.PickUpId,
//            DeliveryId = order.DeliveryId,
//            TotalMiles = order.TotalMiles
//            //,LaneId = order.LaneId
//        })
//        .ToListAsync();

//    return new PaginatedResult<GetOrderDto>
//    {
//        Items = items,
//        TotalCount = totalCount
//    };
//}


//UNUSED
//public async Task<int> AddOrderWithRelatedEntitiesAsync(
//    Order order,
//    List<OrderProduct> orderProducts,
//    List<OrderCost> orderCosts,
//    List<OrderRoute> orderRoutes,
//    List<OrderDocument> orderDocuments,
//    List<OrderShipment> orderShipments,
//    List<FlexAttribute> flexAttributes,
//    List<Payment> payments,
//    List<Invoice> invoices,
//    List<Deduction> deductions,
//    List<LtlSSW> ltlSswRecords
//)
//{
//    using var transaction = await _context.Database.BeginTransactionAsync();

//    try
//    {
//        //await _context.Orders.AddAsync(order);
//        //await _context.SaveChangesAsync(); // So we get the OrderId
//        await AddAsync(order);

//        var orderId = order.OrderId;

//        // Set foreign keys
//        orderProducts?.ForEach(p => p.OrderId = orderId);
//        orderCosts?.ForEach(c => c.OrderId = orderId);
//        orderRoutes?.ForEach(r => r.OrderId = orderId);
//        orderDocuments?.ForEach(d => d.OrderId = orderId);
//        orderShipments?.ForEach(s => s.OrderId = orderId);
//        flexAttributes?.ForEach(f => f.OrderId = orderId);
//        invoices?.ForEach(i => i.OrderId = orderId);
//        // Payments may rely on InvoiceId — assumed to be already valid
//        // Deductions assumed independent

//        // Bulk insert each related list
//        if (orderProducts?.Count > 0) await _context.OrderProducts.AddRangeAsync(orderProducts);
//        //if (orderProducts?.Count > 0)
//        //{
//        //    AuditHelper.ApplyAudit(orderProducts);
//        //    await _context.OrderProducts.AddRangeAsync(orderProducts);
//        //}

//        if (orderCosts?.Count > 0) await _context.OrderCosts.AddRangeAsync(orderCosts);
//        //if (orderCosts?.Count > 0)
//        //{
//        //    AuditHelper.ApplyAudit(orderCosts);
//        //    await _context.OrderCosts.AddRangeAsync(orderCosts);
//        //}

//        if (orderRoutes?.Count > 0) await _context.OrderRoutes.AddRangeAsync(orderRoutes);
//        //if (orderRoutes?.Count > 0)
//        //{
//        //    AuditHelper.ApplyAudit(orderRoutes);
//        //    await _context.OrderRoutes.AddRangeAsync(orderRoutes);
//        //}

//        if (orderDocuments?.Count > 0) await _context.OrderDocuments.AddRangeAsync(orderDocuments);
//        //if (orderDocuments?.Count > 0)
//        //{
//        //    AuditHelper.ApplyAudit(orderDocuments);
//        //    await _context.OrderDocuments.AddRangeAsync(orderDocuments);
//        //}

//        if (orderShipments?.Count > 0) await _context.OrderShipments.AddRangeAsync(orderShipments);
//        //if (orderShipments?.Count > 0)
//        //{
//        //    AuditHelper.ApplyAudit(orderShipments);
//        //    await _context.OrderShipments.AddRangeAsync(orderShipments);
//        //}

//        if (flexAttributes?.Count > 0) await _context.FlexAttributes.AddRangeAsync(flexAttributes);
//        //if (flexAttributes?.Count > 0)
//        //{
//        //    AuditHelper.ApplyAudit(flexAttributes);
//        //    await _context.FlexAttributes.AddRangeAsync(flexAttributes);
//        //}

//        if (invoices?.Count > 0) await _context.Invoices.AddRangeAsync(invoices);
//        //if (invoices?.Count > 0)
//        //{
//        //    AuditHelper.ApplyAudit(invoices);
//        //    await _context.Invoices.AddRangeAsync(invoices);
//        //}

//        if (payments?.Count > 0) await _context.Payments.AddRangeAsync(payments);
//        //if (payments?.Count > 0)
//        //{
//        //    AuditHelper.ApplyAudit(payments);
//        //    await _context.Payments.AddRangeAsync(payments);
//        //}

//        if (deductions?.Count > 0) await _context.Deductions.AddRangeAsync(deductions);
//        //if (deductions?.Count > 0)
//        //{
//        //    AuditHelper.ApplyAudit(deductions);
//        //    await _context.Deductions.AddRangeAsync(deductions);
//        //}

//        if (ltlSswRecords?.Count > 0) await _context.LtlShipmentServices.AddRangeAsync(ltlSswRecords);
//        //if (ltlSswRecords?.Count > 0)
//        //{
//        //    AuditHelper.ApplyAudit(ltlSswRecords);
//        //    await _context.LtlSswRecords.AddRangeAsync(ltlSswRecords);
//        //}

//        await _context.SaveChangesAsync();
//        await transaction.CommitAsync();

//        return orderId;
//    }
//    catch
//    {
//        await transaction.RollbackAsync();
//        throw;
//    }
//}
