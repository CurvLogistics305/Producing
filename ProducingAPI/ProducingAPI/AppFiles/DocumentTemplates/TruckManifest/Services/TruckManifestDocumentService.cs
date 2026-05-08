using ProducingAPI.AppFiles.DocumentTemplates.TruckManifest.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.TruckManifest.Templates;
using ProducingAPI.AppFiles.Services;

namespace ProducingAPI.AppFiles.DocumentTemplates.TruckManifest.Services
{
    public interface ITruckManifestDocumentService
    {
        Task<byte[]> GenerateTruckManifestAsync(TruckManifestTemplateDataDto data);
    }

    public class TruckManifestDocumentService(IQuestPdfService questPdfService) : ITruckManifestDocumentService
    {
        private readonly IQuestPdfService _questPdfService = questPdfService;

        public Task<byte[]> GenerateTruckManifestAsync(TruckManifestTemplateDataDto data)
        {
            var document = new TruckManifestPdfDocument(data);
            var pdfBytes = _questPdfService.GeneratePdf(document);
            return Task.FromResult(pdfBytes);
        }
    }
}