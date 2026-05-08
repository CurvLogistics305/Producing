using ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditApplication.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditApplication.Templates;
using ProducingAPI.AppFiles.Services;

namespace ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditApplication.Services
{
    public interface ICustomerCreditApplicationDocumentService
    {
        Task<byte[]> GenerateCustomerCreditApplicationAsync(CustomerCreditApplicationTemplateDataDto data);
    }

    public class CustomerCreditApplicationDocumentService(IQuestPdfService questPdfService) : ICustomerCreditApplicationDocumentService
    {
        private readonly IQuestPdfService _questPdfService = questPdfService;

        public Task<byte[]> GenerateCustomerCreditApplicationAsync(CustomerCreditApplicationTemplateDataDto data)
        {
            try
            {

                var document = new CustomerCreditApplicationPdfDocument(data);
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