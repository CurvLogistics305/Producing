using ProducingAPI.Core.Domain.DTOs.Entities.Accounting;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Commissions;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Receivables;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderProduct;
using ProducingAPI.Core.Domain.DTOs.Responses;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders
{
    public interface IOrderProductService
    {
        Task CreateOrderProductAsync(CreateOrderProductDto orderProductDto);
        Task DeleteOrderProductAsync(int id);//(int orderId, int productId);
        Task DeleteOrderProductsByOrderIdAsync(int orderId);
        Task<List<GetOrderProductDto>> GetAllOrderProductsAsync();
        Task<GetOrderProductDto> GetOrderProductAsync(int id);//(int orderId, int productId);
        Task<List<int>> GetOrderIdsByProductIdAsync(int productId);
        Task<List<int>> GetProductIdsByOrderIdAsync(int orderId);

        Task AddOrderProductsAsync(List<CreateOrderProductDto> orderProducts);

        Task<decimal> GetTotalCostAsync(int orderId);
        Task<List<GetOrderProductDto>> GetOrderProductsByOrderIdAsync(int orderId);

        // Accounting
        Task<PaginatedResult<AgingFlatDto>> GetAgingFlatAsync(AgingQueryParameters parameters);
        Task<List<CommissionFlatDto>> GetCommissionFlatAsync();
        Task<List<VendorPayableFlatDto>> GetVendorPayablesFlatAsync();
        Task<List<ReceivableFlatDto>> GetReceivablesFlatAsync();
        Task UpdatePayableRowAsync(int orderProductId, UpdatePayableRowDto dto);
        Task BatchPayVendorAsync(BatchPayVendorDto dto);
        Task ReplaceProductsPreservingPaymentsAsync(int orderId, List<CreateOrderProductDto> incoming);
    }
}
