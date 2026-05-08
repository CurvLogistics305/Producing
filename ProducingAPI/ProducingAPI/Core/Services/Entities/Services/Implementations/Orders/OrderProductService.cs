using Humanizer;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Commissions;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Receivables;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderProduct;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Services.Entities.LookUps.Orders;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Products;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Payments;
using ProducingAPI.Core.Domain.Enums;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Orders
{
    //public decimal OrderedQuantity { get; set; }
    //public string QuantityUnit { get; set; }

    //// Handling quantity (optional)
    //public decimal? HandlingQuantity { get; set; }
    //public string HandlingUnit { get; set; }
    public class OrderProductService(
            IOrderProductRepository orderProductRepository,
            IOrderLookupService orderLookupService,
            IProductService productService,
            IPaymentRepository paymentRepository) : IOrderProductService
    {
        private readonly IOrderProductRepository _orderProductRepository = orderProductRepository;
        private readonly IOrderLookupService _orderLookupService = orderLookupService;
        private readonly IProductService _productService = productService;
        private readonly IPaymentRepository _paymentRepository = paymentRepository;

        public async Task<GetOrderProductDto> GetOrderProductAsync(int id)
        {
            var op = await _orderProductRepository.GetOrderProductAsync(id)
                ?? throw new Exception("Order-Product relationship not found");

            return new GetOrderProductDto
            {
                Id = id,

                OrderId = op.OrderId,

                ProductId = op.ProductId,
                Product = op.Product != null
                    ? new Domain.DTOs.Entities.Products.GetProductDto
                    {
                        ProductId = op.Product.ProductId,
                        Name = op.Product.Name,
                        //Description = op.Product.Description,
                        //CategoryId = op.Product.CategoryId,
                        //Category = op.Product.Category != null
                        //{
                        //    CategoryId = op.Product.Category.CategoryId,
                        //    Name = op.Product.Category.Name
                        //},
                        //Price = op.Product.Price,
                        //Cost = op.Product.Cost
                    }
                    : null,

                UOM = op.UOM,
                Pallets = op.Pallets,

                RequiresOrganicCertification = op.RequiresOrganicCertification,
                OrganicCertificationVerified = op.OrganicCertificationVerified,
                Conventional = op.Conventional,

                OrderedQuantity = op.OrderedQuantity,
                QuantityUnit = op.QuantityUnit,

                Temperature = op.Temperature,
                TemperatureType = op.TemperatureType,

                //Rebate = op.Rebate,
                Price = op.Price,
                Cost = op.Cost,

                ShipperVendorCustomerId = op.ShipperVendorCustomerId,
                ShipperVendorCustomer = op.ShipperVendorCustomer != null
                    ? new GetCustomerDto
                    {
                        CustomerId = op.ShipperVendorCustomer.CustomerId,
                        Name = op.ShipperVendorCustomer.Name,
                        //Address = op.ShipperVendorCustomer.Address,
                        //City = op.ShipperVendorCustomer.City,
                        //State = op.ShipperVendorCustomer.State,
                        //ZipCode = op.ShipperVendorCustomer.ZipCode,
                        //Phone = op.ShipperVendorCustomer.Phone,
                        //Email = op.ShipperVendorCustomer.Email
                    }
                    : null,

                PickupNumber = op.PickupNumber,
                Label = op.Label
            };
        }

        public async Task<List<GetOrderProductDto>> GetAllOrderProductsAsync()
        {
            var ops = await _orderProductRepository.GetAllOrderProductsAsync();

            return [.. ops.Select(op => new GetOrderProductDto
            {
                Id = op.Id,

                OrderId = op.OrderId,

                ProductId = op.ProductId,
                Product = op.Product != null
                    ? new Domain.DTOs.Entities.Products.GetProductDto
                    {
                        ProductId = op.Product.ProductId,
                        Name = op.Product.Name,
                        //Description = op.Product.Description,
                        //CategoryId = op.Product.CategoryId,
                        //Category = op.Product.Category != null
                        //{
                        //    CategoryId = op.Product.Category.CategoryId,
                        //    Name = op.Product.Category.Name
                        //},
                        //Price = op.Product.Price,
                        //Cost = op.Product.Cost
                    }
                    : null,

                UOM = op.UOM,
                Pallets = op.Pallets,

                RequiresOrganicCertification = op.RequiresOrganicCertification,
                OrganicCertificationVerified = op.OrganicCertificationVerified,
                Conventional = op.Conventional,

                OrderedQuantity = op.OrderedQuantity,
                QuantityUnit = op.QuantityUnit,

                Temperature = op.Temperature,
                TemperatureType = op.TemperatureType,

                //Rebate = op.Rebate,
                Price = op.Price,
                Cost = op.Cost,

                ShipperVendorCustomerId = op.ShipperVendorCustomerId,
                ShipperVendorCustomer = op.ShipperVendorCustomer != null
                    ? new GetCustomerDto
                    {
                        CustomerId = op.ShipperVendorCustomer.CustomerId,
                        Name = op.ShipperVendorCustomer.Name,
                        //Address = op.ShipperVendorCustomer.Address,
                        //City = op.ShipperVendorCustomer.City,
                        //State = op.ShipperVendorCustomer.State,
                        //ZipCode = op.ShipperVendorCustomer.ZipCode,
                        //Phone = op.ShipperVendorCustomer.Phone,
                        //Email = op.ShipperVendorCustomer.Email
                    }
                    : null,

                PickupNumber = op.PickupNumber,
                Label = op.Label
            })];
        }

        public async Task<List<int>> GetOrderIdsByProductIdAsync(int productId)
        {
            var orderProducts = await _orderProductRepository.GetOrdersByProductIdAsync(productId);
            return [.. orderProducts.Select(op => op.OrderId)];
        }

        public async Task<List<int>> GetProductIdsByOrderIdAsync(int orderId)
        {
            var orderProducts = await _orderProductRepository.GetProductsByOrderIdAsync(orderId);
            return [.. orderProducts.Select(op => op.ProductId)];
        }

        public async Task CreateOrderProductAsync(CreateOrderProductDto dto)
        {
            _ = await _orderLookupService.GetOrderDtoByIdAsync(dto.OrderId)
                ?? throw new Exception("Order not found");

            _ = await _productService.GetProductByIdAsync(dto.ProductId)
                ?? throw new Exception("Product not found");

            var entity = new OrderProduct
            {
                OrderId = dto.OrderId,
                ProductId = dto.ProductId,

                UOM = dto.UOM,
                Pallets = dto.Pallets,

                RequiresOrganicCertification = dto.RequiresOrganicCertification,
                OrganicCertificationVerified = dto.OrganicCertificationVerified,
                Conventional = dto.Conventional,

                OrderedQuantity = dto.OrderedQuantity,
                QuantityUnit = dto.QuantityUnit,

                Temperature = dto.Temperature,
                TemperatureType = dto.TemperatureType,

                //Rebate = op.Rebate,
                Price = dto.Price,
                Cost = dto.Cost,

                ShipperVendorCustomerId = dto.ShipperVendorCustomerId,

                PickupNumber = dto.PickupNumber,
                Label = dto.Label
            };

            await _orderProductRepository.CreateOrderProductAsync(entity);
        }

        public async Task DeleteOrderProductAsync(int id)//(int orderId, int productId)
        {
            await _orderProductRepository.DeleteOrderProductAsync(id);//(orderId, productId);
        }

        public async Task DeleteOrderProductsByOrderIdAsync(int orderId)
        {
            await _orderProductRepository.DeleteOrderProductsByOrderIdAsync(orderId);
        }

        public async Task AddOrderProductsAsync(List<CreateOrderProductDto> orderProducts)
        {
            // Validate input
            if (orderProducts == null || orderProducts.Count == 0)
                throw new ArgumentException("No order products provided");

            // Validate all products belong to same order
            var orderId = orderProducts.First().OrderId;

            if (orderProducts.Any(op => op.OrderId != orderId))
                throw new ArgumentException("All products must belong to the same order");

            // Validate order exists using existing repository method
            _ = await _orderLookupService.GetOrderDtoByIdAsync(orderId)
                ?? throw new Exception($"Order {orderId} not found");

            // Get existing order products
            //var existingOrderProducts = await _orderProductRepository
            //    .FindAsync(op => op.OrderId == orderId);

            var entities = new List<OrderProduct>();

            foreach (var dto in orderProducts)
            {
                // Validate product exists
                _ = await _productService.GetProductByIdAsync(dto.ProductId)
                    ?? throw new Exception($"Product {dto.ProductId} not found");

                entities.Add(new OrderProduct
                {
                    OrderId = dto.OrderId,
                    ProductId = dto.ProductId,

                    UOM = dto.UOM,
                    Pallets = dto.Pallets,

                    RequiresOrganicCertification = dto.RequiresOrganicCertification,
                    OrganicCertificationVerified = dto.OrganicCertificationVerified,
                    Conventional = dto.Conventional,

                    OrderedQuantity = dto.OrderedQuantity,
                    QuantityUnit = dto.QuantityUnit,

                    Temperature = dto.Temperature,
                    TemperatureType = dto.TemperatureType,

                    Price = dto.Price,
                    Cost = dto.Cost,

                    ShipperVendorCustomerId = dto.ShipperVendorCustomerId,

                    PickupNumber = dto.PickupNumber,
                    Label = dto.Label
                });
            }

            await _orderProductRepository.CreateOrderProductsAsync(entities);
        }

        public async Task<decimal> GetTotalCostAsync(int orderId)
        {
            return await _orderProductRepository
                .GetTotalCostByOrderIdAsync(orderId);
        }

        public async Task<List<GetOrderProductDto>> GetOrderProductsByOrderIdAsync(int orderId)
        {
            var ops = await _orderProductRepository.GetProductsByOrderIdAsync(orderId);

            return [.. ops.Select(op => new GetOrderProductDto
            {
                Id = op.Id,
                OrderId = op.OrderId,
                ProductId = op.ProductId,
                UOM = op.UOM,
                Pallets = op.Pallets,
                RequiresOrganicCertification = op.RequiresOrganicCertification,
                OrganicCertificationVerified = op.OrganicCertificationVerified,
                Conventional = op.Conventional,
                OrderedQuantity = op.OrderedQuantity,
                QuantityUnit = op.QuantityUnit,
                Temperature = op.Temperature,
                TemperatureType = op.TemperatureType,
                Price = op.Price,
                Cost = op.Cost,
                ShipperVendorCustomerId = op.ShipperVendorCustomerId,
                ShipperVendorCustomer = op.ShipperVendorCustomer != null
                    ? new GetCustomerDto { CustomerId = op.ShipperVendorCustomer.CustomerId, Name = op.ShipperVendorCustomer.Name }
                    : null,
                PickupNumber = op.PickupNumber,
                Label = op.Label,
                IsPaid = op.IsPaid,
                CheckNumber = op.CheckNumber,
                PaidDate = op.PaidDate,
                Discount = op.Discount
            })];
        }

        // Accounting
        public async Task<PaginatedResult<AgingFlatDto>> GetAgingFlatAsync(AgingQueryParameters parameters)
        {
            return await _orderProductRepository.GetAgingFlatAsync(parameters);
        }

        public async Task<List<CommissionFlatDto>> GetCommissionFlatAsync()
        {
            return await _orderProductRepository.GetCommissionFlatAsync();
        }

        public async Task<List<VendorPayableFlatDto>> GetVendorPayablesFlatAsync()
        {
            return await _orderProductRepository.GetVendorPayablesFlatAsync();
        }

        public async Task<List<ReceivableFlatDto>> GetReceivablesFlatAsync()
        {
            return await _orderProductRepository.GetReceivablesFlatAsync();
        }

        public async Task UpdatePayableRowAsync(int orderProductId, UpdatePayableRowDto dto)
        {
            await _orderProductRepository.UpdateOrderProductPaymentAsync(
                orderProductId,
                dto.IsPaid,
                dto.CheckNumber,
                dto.PaidDate,
                dto.Discount,
                dto.AmountPaid
            );
        }

        public async Task ReplaceProductsPreservingPaymentsAsync(int orderId, List<CreateOrderProductDto> incoming)
        {
            // ── 1. Load existing products with their Payment records ──────────────
            var existingEntities = await _orderProductRepository.GetProductsByOrderIdAsync(orderId);
            var existingIds      = existingEntities.Select(e => e.Id).ToList();
            var existingWithPayments = await _orderProductRepository.GetOrderProductsByIdsAsync(existingIds);

            // ── 2. Matching key: (ProductId, VendorId, PickupNumber) ──────────────
            //    Same composite the payables flat query and accounting reports key on.
            //    Cast VendorId to int? so it aligns with the entity's nullable column.
            var existingByKey = existingWithPayments
                .GroupBy(e => (e.ProductId, e.ShipperVendorCustomerId, e.PickupNumber))
                .ToDictionary(g => g.Key, g => g.First());

            var incomingKeys = incoming
                .Select(p => (p.ProductId, VendorId: (int?)p.ShipperVendorCustomerId, p.PickupNumber))
                .ToHashSet();

            // ── 3. Business rule: block removal of products that have payment history ──
            //    Removing a paid line from an order would orphan Payment records and
            //    corrupt Payables / A-P Aging. The accountant must handle reversals.
            foreach (var old in existingWithPayments)
            {
                var key = (old.ProductId, old.ShipperVendorCustomerId, old.PickupNumber);
                if (!incomingKeys.Contains(key) && old.Payments?.Count > 0)
                {
                    throw new InvalidOperationException(
                        $"Cannot remove commodity line (product {old.ProductId}, " +
                        $"vendor {old.ShipperVendorCustomerId}, pickup '{old.PickupNumber ?? "—"}') " +
                        $"because it has {old.Payments.Count} payment record(s). " +
                        $"Contact an accountant to handle this adjustment.");
                }
            }

            // ── 4. Build new entities (no IDs yet) ───────────────────────────────
            var newEntities = incoming.Select(p => new OrderProduct
            {
                OrderId                      = p.OrderId,
                ProductId                    = p.ProductId,
                UOM                          = p.UOM,
                Pallets                      = p.Pallets,
                RequiresOrganicCertification = p.RequiresOrganicCertification,
                OrganicCertificationVerified = p.OrganicCertificationVerified,
                Conventional                 = p.Conventional,
                OrderedQuantity              = p.OrderedQuantity,
                QuantityUnit                 = p.QuantityUnit,
                Temperature                  = p.Temperature,
                TemperatureType              = p.TemperatureType,
                Price                        = p.Price,
                Cost                         = p.Cost,
                ShipperVendorCustomerId      = p.ShipperVendorCustomerId,
                PickupNumber                 = p.PickupNumber,
                Label                        = p.Label
            }).ToList();

            // ── 5. Execute atomically ─────────────────────────────────────────────
            //    All steps share one ambient transaction so a mid-flight failure
            //    cannot leave the order in a partially-replaced state.
            using var scope = new System.Transactions.TransactionScope(
                System.Transactions.TransactionScopeOption.RequiresNew,
                new System.Transactions.TransactionOptions
                {
                    IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted
                },
                System.Transactions.TransactionScopeAsyncFlowOption.Enabled);

            // 5a. INSERT new products — EF populates their IDs after SaveChanges
            await _orderProductRepository.CreateOrderProductsAsync(newEntities);

            // 5b. For each new product, carry over payment history and inline fields
            //     from the matching old product
            foreach (var newEntity in newEntities)
            {
                var key = (newEntity.ProductId, newEntity.ShipperVendorCustomerId, newEntity.PickupNumber);
                if (!existingByKey.TryGetValue(key, out var old)) continue;

                if (old.Payments?.Count > 0)
                    await _paymentRepository.ReassignOrderProductAsync(old.Id, newEntity.Id);

                if (old.IsPaid || old.CheckNumber != null || old.PaidDate != null
                    || old.Discount != null || old.AmountPaid != null)
                {
                    await _orderProductRepository.UpdateOrderProductPaymentAsync(
                        newEntity.Id,
                        old.IsPaid,
                        old.CheckNumber,
                        old.PaidDate,
                        old.Discount,
                        old.AmountPaid);
                }
            }

            // 5c. Delete old products — safe now, no Payment FKs reference them
            await _orderProductRepository.DeleteOrderProductsByIdsAsync(existingIds);

            scope.Complete();
        }

        public async Task BatchPayVendorAsync(BatchPayVendorDto dto)
        {
            // Collect all IDs to load — constituent IDs for merged rows, representative ID otherwise
            var allIds = new HashSet<int>();
            foreach (var alloc in dto.Allocations)
            {
                if (alloc.ConstituentOrderProductIds is { Count: > 0 } ids)
                    ids.ForEach(id => allIds.Add(id));
                else
                    allIds.Add(alloc.OrderProductId);
            }

            var entities = await _orderProductRepository.GetOrderProductsByIdsAsync([.. allIds]);
            var entityMap = entities.ToDictionary(e => e.Id);
            var paymentRecords = new List<Payment>();
            var touchedEntities = new HashSet<OrderProduct>();

            foreach (var alloc in dto.Allocations)
            {
                var constituentIds = alloc.ConstituentOrderProductIds is { Count: > 0 } cids
                    ? cids
                    : [alloc.OrderProductId];

                var constituentEntities = constituentIds
                    .Where(entityMap.ContainsKey)
                    .Select(id => entityMap[id])
                    .ToList();

                if (constituentEntities.Count == 0) continue;

                // Compute proportional share of alloc.Amount for each constituent
                var totalOriginal = constituentEntities.Sum(e => e.Cost * e.OrderedQuantity);

                foreach (var entity in constituentEntities)
                {
                    var entityOriginal = entity.Cost * entity.OrderedQuantity;
                    var proportion = totalOriginal > 0 ? entityOriginal / totalOriginal : 1m / constituentEntities.Count;
                    var proportionalAmount = alloc.Amount * proportion;

                    var alreadyPaid = entity.AmountPaid ?? 0m;
                    var remaining = entityOriginal - alreadyPaid - (entity.Discount ?? 0m);
                    var applied = Math.Min(proportionalAmount, remaining);
                    if (applied <= 0) continue;

                    entity.AmountPaid = alreadyPaid + applied;
                    entity.IsPaid = entity.AmountPaid >= entityOriginal - (entity.Discount ?? 0m);
                    entity.CheckNumber = dto.CheckNumber;
                    entity.PaidDate = dto.PaidDate;

                    paymentRecords.Add(new Payment
                    {
                        Type = PaymentType.Payable,
                        OrderProductId = entity.Id,
                        Amount = applied,
                        CheckNumber = dto.CheckNumber,
                        PaidDate = dto.PaidDate,
                        Notes = dto.Notes,
                        CreatedAt = DateTime.UtcNow
                    });

                    touchedEntities.Add(entity);
                }
            }

            await _orderProductRepository.BatchUpdatePaymentsAsync([.. touchedEntities]);

            foreach (var record in paymentRecords)
                await _paymentRepository.AddPaymentAsync(record);
        }
    }
}

// Process each product
//foreach (var opDto in orderProducts)
//{
//    // Verify product exists using existing repository method
//    var product = await _productService.GetProductByIdAsync(opDto.ProductId) ?? throw new Exception($"Product {opDto.ProductId} not found");

//    // Check if relationship already exists
//    if (!existingOrderProducts.Any(ep => ep.ProductId == opDto.ProductId))
//        await _orderProductRepository.AddAsync(new OrderProduct
//        {
//            OrderId = opDto.OrderId,
//            ProductId = opDto.ProductId,

//            UOM = opDto.UOM,
//            Pallets = opDto.Pallets,

//            RequiresOrganicCertification = opDto.RequiresOrganicCertification,
//            OrganicCertificationVerified = opDto.OrganicCertificationVerified,
//            Conventional = opDto.Conventional,

//            OrderedQuantity = opDto.OrderedQuantity,
//            QuantityUnit = opDto.QuantityUnit,

//            Temperature = opDto.Temperature,
//            TemperatureType = opDto.TemperatureType,

//            //Rebate = op.Rebate,
//            Price = opDto.Price,
//            Cost = opDto.Cost,

//            ShipperVendorCustomerId = opDto.ShipperVendorCustomerId,

//            PickupNumber = opDto.PickupNumber,
//            Label = opDto.Label
//        });
//}

//public async Task CreateOrderProductsAsync(int orderId, List<int> productIds)
//{
//    var order = await _orderService.GetOrderByIdAsync(orderId)
//        ?? throw new Exception("Order not found");

//    var products = await _productService.GetProductsByIdsAsync(productIds);
//    if (products.Count != productIds.Count)
//        throw new Exception("One or more products not found");

//    var existingProducts = await _orderProductRepository
//        .GetProductsByOrderIdAsync(orderId);

//    var newOrderProducts = productIds
//        .Except(existingProducts.Select(x => x.ProductId))
//        .Select(productId => new OrderProduct
//        {
//            OrderId = orderId,
//            ProductId = productId,
//            RequiresOrganicCertification = false, // Default values
//            OrganicCertificationVerified = false
//        })
//        .ToList();

//    await _orderProductRepository.CreateOrderProductsAsync(newOrderProducts);
//}