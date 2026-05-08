using ProducingAPI.Core.Domain.DTOs.Entities.Accounting;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Commissions;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Receivables;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders
{
    public interface IOrderProductRepository : IBaseRepository<OrderProduct>
    {
        Task CreateOrderProductAsync(OrderProduct orderProduct);

        //Task DeleteOrderProductAsync(int orderId, int productId);
        Task DeleteOrderProductAsync(int id);

        Task DeleteOrderProductsByOrderIdAsync(int orderId);

        Task<List<OrderProduct>> GetAllOrderProductsAsync();
        Task<List<OrderProduct>> GetOrdersByProductIdAsync(int productId);

        //Task<OrderProduct> GetOrderProductAsync(int orderId, int productId);
        Task<OrderProduct> GetOrderProductAsync(int id);

        Task<List<OrderProduct>> GetProductsByOrderIdAsync(int orderId);

        Task CreateOrderProductsAsync(List<OrderProduct> orderProducts);

        Task<decimal> GetTotalCostByOrderIdAsync(int orderId);

        //Accounting Oriented
        Task<PaginatedResult<AgingFlatDto>> GetAgingFlatAsync(AgingQueryParameters parameters);
        Task<List<CommissionFlatDto>> GetCommissionFlatAsync();
        Task<List<VendorPayableFlatDto>> GetVendorPayablesFlatAsync();
        Task<List<ReceivableFlatDto>> GetReceivablesFlatAsync();
        Task UpdateOrderProductPaymentAsync(int orderProductId, bool isPaid, string? checkNumber, DateTime? paidDate, decimal? discount, decimal? amountPaid);
        Task<List<OrderProduct>> GetOrderProductsByIdsAsync(List<int> ids);
        Task BatchUpdatePaymentsAsync(List<OrderProduct> entities);
        Task DeleteOrderProductsByIdsAsync(List<int> ids);
    }
}
