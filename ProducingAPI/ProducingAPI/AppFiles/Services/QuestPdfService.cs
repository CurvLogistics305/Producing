using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace ProducingAPI.AppFiles.Services
{
    public interface IQuestPdfService
    {
        byte[] GeneratePdf(IDocument document);
    }

    public class QuestPdfService : IQuestPdfService
    {
        public byte[] GeneratePdf(IDocument document)
        {
            using var stream = new MemoryStream();
            document.GeneratePdf(stream);
            return stream.ToArray();
        }
    }
}
