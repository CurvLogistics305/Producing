using ProducingAPI.Core.Services.Entities.Services.Interfaces.Accounting;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Documents;
using ProducingAPI.Core.Services.FileHandler;
using ProducingAPI.Core.Services.Mail;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Accounting
{
    public class FileJacketNotificationService(
        IAccountingNotificationRecipientService recipientService,
        IDocumentInstanceService documentInstanceService,
        IFileService fileService,
        IMailService mailService,
        IOrderRepository orderRepository)
        : IFileJacketNotificationService
    {
        private readonly IAccountingNotificationRecipientService _recipientService = recipientService;
        private readonly IDocumentInstanceService _documentInstanceService = documentInstanceService;
        private readonly IFileService _fileService = fileService;
        private readonly IMailService _mailService = mailService;
        private readonly IOrderRepository _orderRepository = orderRepository;

        public async Task SendFileJacketAsync(int orderId, int documentInstanceId)
        {
            var recipients = await _recipientService.GetActiveEmailsAsync();
            if (recipients.Count == 0) return;

            var instance = await _documentInstanceService.GetAsync(documentInstanceId);
            if (instance?.FileId == null) return;

            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null) return;

            var base64 = await _fileService.ConvertFileToBase64(instance.FileId.Value);

            var poLabel = order.LegacyPO.HasValue
                ? $"#{order.LegacyPO}"
                : $"PO {order.PONumber}";

            await _mailService.SendEmailToManyAsync(
                toEmails: recipients,
                ccEmails: null,
                subject: $"File Jacket - Order {poLabel} -Producing Inc.",
                htmlContent: $"<p>Greetings,</p><p>Please find attached the File Jacket for Order {poLabel}.</p><p>Best Regards,<br/>Producing Inc.</p>",
                attachmentBase64Content: base64,
                attachmentName: $"FileJacket-Order-{poLabel.Replace("#", "")}.pdf"
            );
        }
    }
}
