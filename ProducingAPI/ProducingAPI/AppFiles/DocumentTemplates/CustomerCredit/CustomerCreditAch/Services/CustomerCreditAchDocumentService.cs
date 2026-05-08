using ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditAch.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditAch.Templates;
using ProducingAPI.AppFiles.Services;

namespace ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditAch.Services
{
    public interface ICustomerCreditAchDocumentService
    {
        Task<byte[]> GenerateCustomerCreditAchAsync(CustomerCreditAchTemplateDataDto data);
    }

    public class CustomerCreditAchDocumentService(IQuestPdfService questPdfService) : ICustomerCreditAchDocumentService
    {
        private readonly IQuestPdfService _questPdfService = questPdfService;

        public Task<byte[]> GenerateCustomerCreditAchAsync(CustomerCreditAchTemplateDataDto data)
        {
            try
            {

                var document = new CustomerCreditAchPdfDocument(data);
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