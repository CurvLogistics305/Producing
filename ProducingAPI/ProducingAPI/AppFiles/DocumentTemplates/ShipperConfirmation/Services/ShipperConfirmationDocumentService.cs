using ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.Templates;
using ProducingAPI.AppFiles.Services;

namespace ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.Services
{
    public interface IShipperConfirmationDocumentService
    {
        Task<byte[]> GenerateShipperConfirmationAsync(ShipperConfirmationTemplateDataDto data);
    }

    public class ShipperConfirmationDocumentService(IQuestPdfService questPdfService) : IShipperConfirmationDocumentService
    {
        private readonly IQuestPdfService _questPdfService = questPdfService;

        public Task<byte[]> GenerateShipperConfirmationAsync(ShipperConfirmationTemplateDataDto data)
        {
            var document = new ShipperConfirmationPdfDocument(data);
            var pdfBytes = _questPdfService.GeneratePdf(document);
            return Task.FromResult(pdfBytes);
        }
    }
}