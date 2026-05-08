using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Commissions;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Receivables;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Extensions.Queryables;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;
using System.Linq.Expressions;
using ProducingAPI.Core.Domain.Enums;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Orders
{
    public class OrderProductRepository(ApplicationDbContext context) : BaseRepository<OrderProduct>(context), IOrderProductRepository
    {
        public async Task CreateOrderProductAsync(OrderProduct orderProduct)
        {
            _context.OrderProducts.Add(orderProduct);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteOrderProductAsync(int id)
        {
            var entity = await GetOrderProductAsync(id);
            if (entity == null) return;

            _context.OrderProducts.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteOrderProductsByOrderIdAsync(int orderId)
        {
            var entities = await _context.OrderProducts
                .Where(op => op.OrderId == orderId)
                .ToListAsync();

            if (entities.Count == 0) return;

            _context.OrderProducts.RemoveRange(entities);

            await _context.SaveChangesAsync();
        }

        public async Task<List<OrderProduct>> GetAllOrderProductsAsync()
        {
            return await _context.OrderProducts
                .Include(op => op.Order)
                .Include(op => op.Product)
                .ToListAsync();
        }

        public async Task<OrderProduct> GetOrderProductAsync(int id)
        {
            return await _context.OrderProducts
                .Include(op => op.Order)
                .Include(op => op.Product)
                .Include(op => op.ShipperVendorCustomer)
                .FirstOrDefaultAsync(op => op.Id == id);
        }

        public async Task<List<OrderProduct>> GetOrdersByProductIdAsync(int productId)
        {
            return await _context.OrderProducts
                .Include(op => op.Order)
                .Where(op => op.ProductId == productId)
                .ToListAsync();
        }

        public async Task<List<OrderProduct>> GetProductsByOrderIdAsync(int orderId)
        {
            return await _context.OrderProducts
                .Include(op => op.Product)
                .Include(op => op.ShipperVendorCustomer)
                .Where(op => op.OrderId == orderId)
                .ToListAsync();
        }

        public async Task CreateOrderProductsAsync(List<OrderProduct> orderProducts)
        {
            await _context.OrderProducts.AddRangeAsync(orderProducts);
            await _context.SaveChangesAsync();
        }

        public async Task<decimal> GetTotalCostByOrderIdAsync(int orderId)
        {
            return await _context.OrderProducts
                .Where(op => op.OrderId == orderId)
                .SumAsync(op => op.OrderedQuantity < 0
                    ? op.OrderedQuantity * Math.Abs(op.Price)
                    : op.OrderedQuantity * op.Price);
            //NOTE: It was just Price without * OrderedQuantity previously
                //.SumAsync(op => op.Cost);
        }

        //Accounting Oriented
        public async Task<PaginatedResult<AgingFlatDto>> GetAgingFlatAsync(AgingQueryParameters parameters)
        {
            // 1. BASE QUERY (flattened)
            var query = _context.OrderProducts
                .Where(op =>
                    op.Order.OrderStatusId == 6 &&
                    op.Order.BuyerCustomer != null
                );

            // 2. FILTERS

            if (parameters.BuyerCustomerId.HasValue)
            {
                query = query.Where(op =>
                    op.Order.BuyerCustomerId == parameters.BuyerCustomerId.Value);
            }

            if (!string.IsNullOrWhiteSpace(parameters.InvoiceNumber))
            {
                var term = parameters.InvoiceNumber.ToLower();

                query = query.Where(op =>
                    op.PickupNumber != null &&
                    op.PickupNumber.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var term = parameters.SearchTerm.ToLower();

                query = query.Where(op =>
                    op.Order.BuyerCustomer.Name.ToLower().Contains(term) ||
                    (op.PickupNumber != null && op.PickupNumber.ToLower().Contains(term)));
            }

            // 3. PROJECTION (FLAT DTO)
            var projection = query.Select(op => new AgingFlatDto
            {
                OrderId = op.OrderId,
                LegacyPO = op.Order.LegacyPO,
                CustomerPO = op.Order.CustomerPONumber,
                ShipDate = op.Order.ShipDate,

                CustomerId = op.Order.BuyerCustomerId,
                CustomerName = op.Order.BuyerCustomer.Name,

                InvoiceNumber = op.PickupNumber,

                Amount = op.Price * op.OrderedQuantity
            });

            // 4. SORT MAP (same pattern as Orders)
            var sortMap = new Dictionary<string, Expression<Func<AgingFlatDto, object>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["CustomerName"] = x => x.CustomerName,
                ["ShipDate"] = x => x.ShipDate,
                ["InvoiceNumber"] = x => x.InvoiceNumber
            };

            // 5. PAGINATE USING YOUR HELPER
            return await projection.PaginateAsync(
                pageNumber: parameters.PageNumber,
                pageSize: parameters.PageSize,
                sortBy: parameters.SortBy,
                sortDirection: parameters.SortDirection,
                sortSelectors: sortMap,
                projection: x => x
            );
        }

        public async Task<List<CommissionFlatDto>> GetCommissionFlatAsync()
        {
            return await _context.OrderProducts
                .AsNoTracking()
                .Where(op =>
                    op.Order.OrderStatusId == 6 &&
                    op.Order.BuyerCustomer != null &&
                    op.Order.CreatedBy != null
                )
                .Select(op => new CommissionFlatDto
                {
                    OrderId = op.OrderId,
                    LegacyPO = op.Order.LegacyPO,
                    ShipDate = op.Order.ShipDate,

                    SalesPersonId = op.Order.CreatedById,
                    SalesPersonName = op.Order.CreatedBy.FirstName + " " + op.Order.CreatedBy.LastName,
                    CommissionRate = op.Order.CreatedBy.CommissionRate ?? 0,

                    CustomerId = op.Order.BuyerCustomerId,
                    CustomerName = op.Order.BuyerCustomer.Name,

                    Price = op.Price,
                    Cost = op.Cost,
                    Quantity = op.OrderedQuantity
                })
                .ToListAsync();
        }

        public async Task<List<VendorPayableFlatDto>> GetVendorPayablesFlatAsync()
        {
            return await _context.OrderProducts
                .AsNoTracking()
                .Where(op =>
                    op.Order.OrderStatusId == 6 &&
                    op.ShipperVendorCustomer != null
                )
                .Select(op => new VendorPayableFlatDto
                {
                    OrderId = op.OrderId,
                    OrderProductId = op.Id,

                    DocumentNumber = op.Order.LegacyPO,

                    ShipDate = op.Order.ShipDate,

                    VendorId = op.ShipperVendorCustomerId,
                    VendorName = op.ShipperVendorCustomer.Name,

                    PickupNumber = op.PickupNumber,

                    OrderedQuantity = op.OrderedQuantity,
                    Cost = op.Cost,

                    Amount = op.Cost * op.OrderedQuantity,

                    OriginalAmount = op.Cost * op.OrderedQuantity,

                    DueDate = null, // computed from PaymentTerms in AccountingService
                    PaymentTerms = op.Order.PaymentTerms,

                    Description = op.Product != null ? op.Product.Name : null,

                    IsPaid = op.IsPaid,
                    CheckNumber = op.CheckNumber,
                    PaidDate = op.PaidDate,
                    Discount = op.Discount,
                    AmountPaid = op.AmountPaid,

                    Payments = op.Payments
                        .Where(p => p.Type == PaymentType.Payable)
                        .Select(p => new VendorPaymentHistoryDto
                        {
                            PaymentId = p.PaymentId,
                            Amount = p.Amount,
                            CheckNumber = p.CheckNumber,
                            PaidDate = p.PaidDate,
                            Notes = p.Notes,
                            CreatedAt = p.CreatedAt
                        }).ToList()
                })
                .ToListAsync();
        }

        public async Task<List<ReceivableFlatDto>> GetReceivablesFlatAsync()
        {
            return await _context.Orders
                .AsNoTracking()
                .Where(o =>
                    o.OrderStatusId == 6 &&
                    o.BuyerCustomer != null
                )
                .Select(o => new ReceivableFlatDto
                {
                    OrderId = o.OrderId,
                    LegacyPO = o.LegacyPO,
                    ShipDate = o.ShipDate,

                    BuyerCustomerId = o.BuyerCustomerId,
                    BuyerCustomerName = o.BuyerCustomer.Name,
                    CustomerPONumber = o.CustomerPONumber,
                    CreditBalance = o.BuyerCustomer.Balance ?? 0m,

                    TotalAmount = o.OrderProducts
                        .Sum(op => op.Price * op.OrderedQuantity),

                    PaymentTerms = o.PaymentTerms,

                    IsReceived = o.IsReceived,
                    ReceivedCheckNumber = o.ReceivedCheckNumber,
                    ReceivedDate = o.ReceivedDate,
                    ReceivedDiscount = o.ReceivedDiscount,
                    AmountReceived = o.AmountReceived,

                    Payments = o.Payments
                        .Where(p => p.Type == PaymentType.Receivable)
                        .OrderBy(p => p.PaidDate)
                        .Select(p => new ReceivablePaymentHistoryDto
                        {
                            PaymentId = p.PaymentId,
                            Amount = p.Amount,
                            CheckNumber = p.CheckNumber,
                            PaidDate = p.PaidDate,
                            Notes = p.Notes,
                            CreatedAt = p.CreatedAt
                        })
                        .ToList()
                })
                .ToListAsync();
        }

        public async Task UpdateOrderProductPaymentAsync(int orderProductId, bool isPaid, string? checkNumber, DateTime? paidDate, decimal? discount, decimal? amountPaid)
        {
            var entity = await _context.OrderProducts
                .FirstOrDefaultAsync(op => op.Id == orderProductId)
                ?? throw new Exception($"OrderProduct {orderProductId} not found.");

            entity.IsPaid = isPaid;
            entity.CheckNumber = checkNumber;
            entity.PaidDate = paidDate;
            entity.Discount = discount;
            entity.AmountPaid = amountPaid;

            await _context.SaveChangesAsync();
        }

        public async Task<List<OrderProduct>> GetOrderProductsByIdsAsync(List<int> ids)
        {
            return await _context.OrderProducts
                .Include(op => op.Order)
                .Include(op => op.Payments)
                .Where(op => ids.Contains(op.Id))
                .ToListAsync();
        }

        public async Task BatchUpdatePaymentsAsync(List<OrderProduct> entities)
        {
            await _context.SaveChangesAsync();
        }

        public async Task DeleteOrderProductsByIdsAsync(List<int> ids)
        {
            if (ids == null || ids.Count == 0) return;

            var entities = await _context.OrderProducts
                .Where(op => ids.Contains(op.Id))
                .ToListAsync();

            if (entities.Count == 0) return;

            _context.OrderProducts.RemoveRange(entities);
            await _context.SaveChangesAsync();
        }
    }
}

//public async Task DeleteOrderProductAsync(int orderId, int productId)
//{
//    var orderProduct = await GetOrderProductAsync(orderId, productId);
//    if (orderProduct != null)
//    {
//        _context.OrderProducts.Remove(orderProduct);
//        await _context.SaveChangesAsync();
//    }
//}

//public async Task<OrderProduct> GetOrderProductAsync(int orderId, int productId)
//{
//    return await _context.OrderProducts
//        .Include(op => op.Order)
//        .Include(op => op.Product)
//        .Include(op => op.ShipperVendorCustomer)
//        .FirstOrDefaultAsync(op => op.OrderId == orderId && op.ProductId == productId);
//}