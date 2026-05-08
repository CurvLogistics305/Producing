using ProducingAPI.AppFiles.DocumentTemplates.DeliveryConfirmation.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.DeliveryConfirmation.Templates;
using ProducingAPI.AppFiles.Services;

namespace ProducingAPI.AppFiles.DocumentTemplates.DeliveryConfirmation.Services
{
    public interface IDeliveryConfirmationDocumentService
    {
        Task<byte[]> GenerateDeliveryConfirmationAsync(DeliveryConfirmationTemplateDataDto data);
    }

    public class DeliveryConfirmationDocumentService(IQuestPdfService questPdfService) : IDeliveryConfirmationDocumentService
    {
        private readonly IQuestPdfService _questPdfService = questPdfService;

        public Task<byte[]> GenerateDeliveryConfirmationAsync(DeliveryConfirmationTemplateDataDto data)
        {
            var document = new DeliveryConfirmationPdfDocument(data);
            var pdfBytes = _questPdfService.GeneratePdf(document);
            return Task.FromResult(pdfBytes);
        }
    }
}