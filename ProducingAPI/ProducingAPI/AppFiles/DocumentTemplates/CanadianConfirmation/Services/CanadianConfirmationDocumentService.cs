using ProducingAPI.AppFiles.DocumentTemplates.CanadianConfirmation.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.CanadianConfirmation.Templates;
using ProducingAPI.AppFiles.Services;

namespace ProducingAPI.AppFiles.DocumentTemplates.CanadianConfirmation.Services
{
    public interface ICanadianConfirmationDocumentService
    {
        Task<byte[]> GenerateCanadianConfirmationAsync(CanadianConfirmationTemplateDataDto data);
    }

    public class CanadianConfirmationDocumentService(IQuestPdfService questPdfService) : ICanadianConfirmationDocumentService
    {
        private readonly IQuestPdfService _questPdfService = questPdfService;

        public Task<byte[]> GenerateCanadianConfirmationAsync(CanadianConfirmationTemplateDataDto data)
        {
            var document = new CanadianConfirmationPdfDocument(data);
            var pdfBytes = _questPdfService.GeneratePdf(document);
            return Task.FromResult(pdfBytes);
        }
    }
}