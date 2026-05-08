using HTMLQuestPDF.Extensions;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ProducingAPI.AppFiles.Services
{
    public class HtmlToPdfDocumentWrapper(string html) : IDocument
    {
        private readonly string _html = html ?? string.Empty;

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container
                .Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Content()
                        .PaddingVertical(10)
                        .Column(column =>
                        {
                            column.Item().Element(ComposeHtmlContent);
                        });
                });
        }

        private void ComposeHtmlContent(IContainer container)
        {
            container
                .MinHeight(100)
                .Background(Colors.White)
                .Padding(5)
                .HTML(x => x.SetHtml(_html));
        }
    }
}
