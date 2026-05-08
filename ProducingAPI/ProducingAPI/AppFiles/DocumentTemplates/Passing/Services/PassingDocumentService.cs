using ProducingAPI.AppFiles.DocumentTemplates.Passing.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.Passing.Templates;
using ProducingAPI.AppFiles.Services;

namespace ProducingAPI.AppFiles.DocumentTemplates.Passing.Services
{
    public interface IPassingDocumentService
    {
        Task<byte[]> GeneratePassingAsync(PassingTemplateDataDto data);
    }

    public class PassingDocumentService(IQuestPdfService questPdfService) : IPassingDocumentService
    {
        private readonly IQuestPdfService _questPdfService = questPdfService;

        public Task<byte[]> GeneratePassingAsync(PassingTemplateDataDto data)
        {
            var document = new PassingPdfDocument(data);
            var pdfBytes = _questPdfService.GeneratePdf(document);
            return Task.FromResult(pdfBytes);
        }
    }
}
