using ProducingAPI.Core.Domain.DTOs.Entities.Accounting;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentInstance;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Commissions;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports.Reports;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Receivables;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.SalesPeople;
using ProducingAPI.Core.Domain.DTOs.Responses;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Accounting
{
    public interface IAccountingService
    {
        Task<AccountingDashboardDto> GetDashboardAsync();
        Task<PaginatedResult<AgingCustomerGroupDto>> GetArAgingPaginatedAsync(AgingQueryParameters parameters);
        Task<PaginatedResult<AgingCustomerGroupDto>> GetApAgingAsync(AgingQueryParameters parameters);
        //Task<DetailedAgingDto> GetDetailedAgingAsync();
        Task<List<CommissionGroupDto>> GetCommissionsAsync();
        Task<List<VendorPayableGroupDto>> GetVendorPayablesAsync();
        Task<List<ReceivableCustomerGroupDto>> GetReceivablesAsync();
        Task UpdatePayableRowAsync(int orderProductId, UpdatePayableRowDto dto);
        Task BatchPayVendorAsync(BatchPayVendorDto dto);
        Task UpdateReceivableRowAsync(int orderId, UpdateReceivableRowDto dto);
        Task BatchReceiveCustomerAsync(BatchReceiveCustomerDto dto);
        Task<FinancialReportDto> GetFinancialReportAsync(FinancialQueryParameters parameters);

        // Salesperson analytics
        Task<SalesPersonSummaryDto> GetSalesPersonSummaryAsync(string userId, DateTime? dateFrom, DateTime? dateTo);
        Task<PaginatedResult<SalesPersonOrderRowDto>> GetSalesPersonOrdersAsync(SalesPersonOrderQueryParameters p);
        Task<List<SalesPersonTeamStatsDto>> GetSalesPersonTeamStatsAsync();

        // Shipper confirmation email
        Task<GetDocumentInstanceDto> GenerateShipperConfirmationForVendorAsync(int orderId, int vendorCustomerId, string userId);
        Task SendShipperConfirmationEmailAsync(SendShipperConfirmationEmailDto dto);
    }
}
