using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Invoice;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Payments
{
    public interface IInvoiceService
    {
        Task<List<GetInvoiceDto>> GetAllInvoicesAsync();
        Task<GetInvoiceDto> GetInvoiceByIdAsync(int invoiceId);
        Task<int> CreateInvoiceAsync(CreateInvoiceDto invoiceDto);
        Task UpdateInvoiceAsync(int invoiceId, UpdateInvoiceDto invoiceDto);
        Task DeleteInvoiceAsync(int invoiceId);
    }
}
