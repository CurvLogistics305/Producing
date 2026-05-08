using ProducingAPI.AppFiles.DocumentTemplates.Invoice.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.Invoice.Templates;
using ProducingAPI.AppFiles.Services;

namespace ProducingAPI.AppFiles.DocumentTemplates.Invoice.Services
{
    public interface IInvoiceDocumentService
    {
        Task<byte[]> GenerateInvoiceAsync(InvoiceTemplateDataDto data);
    }

    public class InvoiceDocumentService(IQuestPdfService questPdfService) : IInvoiceDocumentService
    {
        private readonly IQuestPdfService _questPdfService = questPdfService;

        public Task<byte[]> GenerateInvoiceAsync(InvoiceTemplateDataDto data)
        {
            var document = new InvoicePdfDocument(data);
            var pdfBytes = _questPdfService.GeneratePdf(document);
            return Task.FromResult(pdfBytes);
        }
    }
}