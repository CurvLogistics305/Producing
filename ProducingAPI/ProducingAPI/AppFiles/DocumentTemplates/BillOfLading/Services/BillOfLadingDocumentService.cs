using ProducingAPI.AppFiles.DocumentTemplates.BillOfLading.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.BillOfLading.Templates;
using ProducingAPI.AppFiles.Services;

namespace ProducingAPI.AppFiles.DocumentTemplates.BillOfLading.Services
{
    public interface IBillOfLadingDocumentService
    {
        Task<byte[]> GenerateBOLAsync(BillOfLadingTemplateDataDto data);
    }

    public class BillOfLadingDocumentService(IQuestPdfService questPdfService) : IBillOfLadingDocumentService
    {
        private readonly IQuestPdfService _questPdfService = questPdfService;

        public Task<byte[]> GenerateBOLAsync(BillOfLadingTemplateDataDto data)
        {
            var document = new BillOfLadingPdfDocument(data);
            var pdfBytes = _questPdfService.GeneratePdf(document);
            return Task.FromResult(pdfBytes);
        }
    }
}
