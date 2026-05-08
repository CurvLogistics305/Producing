using ProducingAPI.AppFiles.DocumentTemplates.BuyerConfirmation.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.BuyerConfirmation.Templates;
using ProducingAPI.AppFiles.Services;

namespace ProducingAPI.AppFiles.DocumentTemplates.BuyerConfirmation.Services
{
    public interface IBuyerConfirmationDocumentService
    {
        Task<byte[]> GenerateBuyerConfirmationAsync(BuyerConfirmationTemplateDataDto data);
    }

    public class BuyerConfirmationDocumentService(IQuestPdfService questPdfService) : IBuyerConfirmationDocumentService
    {
        private readonly IQuestPdfService _questPdfService = questPdfService;

        public Task<byte[]> GenerateBuyerConfirmationAsync(BuyerConfirmationTemplateDataDto data)
        {
            var document = new BuyerConfirmationPdfDocument(data);
            var pdfBytes = _questPdfService.GeneratePdf(document);
            return Task.FromResult(pdfBytes);
        }
    }
}