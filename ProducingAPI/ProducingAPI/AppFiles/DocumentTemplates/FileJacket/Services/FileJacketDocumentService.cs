using ProducingAPI.AppFiles.DocumentTemplates.FileJacket.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.FileJacket.Templates;
using ProducingAPI.AppFiles.Services;

namespace ProducingAPI.AppFiles.DocumentTemplates.FileJacket.Services
{
    public interface IFileJacketDocumentService
    {
        Task<byte[]> GenerateFileJacketAsync(FileJacketTemplateDataDto data);
    }

    public class FileJacketDocumentService(IQuestPdfService questPdfService) : IFileJacketDocumentService
    {
        private readonly IQuestPdfService _questPdfService = questPdfService;

        public Task<byte[]> GenerateFileJacketAsync(FileJacketTemplateDataDto data)
        {
            try
            {
                var document = new FileJacketPdfDocument(data);
                var pdfBytes = _questPdfService.GeneratePdf(document);
                return Task.FromResult(pdfBytes);
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
    }
}