using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Invoice;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;
using ProducingAPI.Core.Services.Entities.LookUps.Orders;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Documents;
using ProducingAPI.Infrastructure.Extensions.Helpers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Payments
{
    public class InvoiceService(
            IInvoiceRepository invoiceRepository,
            IOrderLookupService orderLookupService,
            IDocumentService documentService,
            PaymentHelper paymentHelper,
            InvoiceHelper invoiceHelper) : IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepository = invoiceRepository;
        private readonly IOrderLookupService _orderLookUpService = orderLookupService;
        private readonly IDocumentService _documentService = documentService;
        //NOTE: A o ka vyn najsen a jo
        private readonly PaymentHelper _paymentHelper = paymentHelper;
        private readonly InvoiceHelper _invoiceHelper = invoiceHelper;

        public async Task<GetInvoiceDto> GetInvoiceByIdAsync(int invoiceId)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(invoiceId) ?? throw new Exception("Invoice not found");
            return await _invoiceHelper.GetInvoiceDtoByEntityAsync(invoice);
        }

        public async Task<List<GetInvoiceDto>> GetAllInvoicesAsync()
        {
            var invoices = await _invoiceRepository.GetAllAsync();
            return await _invoiceHelper.GetAllInvoiceDtosAsync(invoices);
        }

        public async Task<int> CreateInvoiceAsync(CreateInvoiceDto invoiceDto)
        {
            _ = await _orderLookUpService.GetOrderDtoByIdAsync(invoiceDto.OrderId) ??
                 throw new Exception("Order not found");

            _ = await _documentService.GetDocumentByIdAsync(invoiceDto.DocumentId) ??
                 throw new Exception("Document not found");

            var invoice = await _invoiceHelper.CreateInvoiceEntityAsync(invoiceDto);
            //var invoice = new Invoice
            //{
            //    Status = invoiceDto.Status,
            //    InvoiceNumber = invoiceDto.InvoiceNumber,
            //    Amount = invoiceDto.Amount,
            //    DeductionAmount = invoiceDto.DeductionAmount,
            //    OrderId = invoiceDto.OrderId,
            //    SalesCostWeight = invoiceDto.SalesCostWeight,
            //    GrossNetPallet = invoiceDto.GrossNetPallet,
            //    MarginProfitCartons = invoiceDto.MarginProfitCartons,
            //    InvoiceDate = invoiceDto.InvoiceDate,
            //    DueDate = invoiceDto.DueDate,
            //    IsFullyPaid = false, //Initial value when created
            //    DocumentId = invoiceDto.DocumentId
            //};

            await _invoiceRepository.AddAsync(invoice);

            return invoice.InvoiceId;
        }

        public async Task UpdateInvoiceAsync(int invoiceId, UpdateInvoiceDto invoiceDto)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(invoiceId) ??
                throw new Exception("Invoice not found");

            _ = await _orderLookUpService.GetOrderDtoByIdAsync(invoiceDto.OrderId) ??
                 throw new Exception("Order not found");

            _ = await _documentService.GetDocumentByIdAsync(invoiceDto.DocumentId) ??
                 throw new Exception("Document not found");

            //invoice.Status = invoiceDto.Status;
            //invoice.InvoiceNumber = invoiceDto.InvoiceNumber;
            //invoice.Amount = invoiceDto.Amount;
            //invoice.DeductionAmount = invoiceDto.DeductionAmount;
            //invoice.OrderId = invoiceDto.OrderId;
            //invoice.SalesCostWeight = invoiceDto.SalesCostWeight;
            //invoice.GrossNetPallet = invoiceDto.GrossNetPallet;
            //invoice.MarginProfitCartons = invoiceDto.MarginProfitCartons;
            //invoice.InvoiceDate = invoiceDto.InvoiceDate;
            //invoice.DueDate = invoiceDto.DueDate;
            //invoice.IsFullyPaid = invoiceDto.IsFullyPaid;
            //invoice.DocumentId = invoiceDto.DocumentId;
            await _invoiceHelper.UpdateInvoiceEntityAsync(invoice, invoiceDto);
            await _invoiceRepository.UpdateAsync(invoice);
        }

        public async Task DeleteInvoiceAsync(int invoiceId)
        {
            await _invoiceRepository.DeleteAsync(invoiceId);
        }
    }
}

//public async Task<GetInvoiceDto> GetInvoiceByIdAsync(int invoiceId)
//{
//    var invoice = await _invoiceRepository.GetByIdAsync(invoiceId) ??
//        throw new Exception("Invoice not found");

//    var paymentIds = await _paymentService.GetPaymentIdsByInvoiceId(invoiceId);

//    return new GetInvoiceDto
//    {
//        InvoiceId = invoice.InvoiceId,
//        Status = invoice.Status,
//        InvoiceNumber = invoice.InvoiceNumber,
//        Amount = invoice.Amount,
//        DeductionAmount = invoice.DeductionAmount,
//        OrderId = invoice.OrderId,
//        OrderCustomId = invoice.Order.CustomId,
//        SalesCostWeight = invoice.SalesCostWeight,
//        GrossNetPallet = invoice.GrossNetPallet,
//        MarginProfitCartons = invoice.MarginProfitCartons,
//        InvoiceDate = invoice.InvoiceDate,
//        DueDate = invoice.DueDate,
//        IsFullyPaid = invoice.IsFullyPaid,
//        DocumentId = invoice.DocumentId,
//        PaymentIds = paymentIds
//    };
//}

//public async Task<List<GetInvoiceDto>> GetAllInvoicesAsync()
//{
//    var invoices = await _invoiceRepository.GetAllAsync();

//    var invoiceDtos = new List<GetInvoiceDto>();

//    foreach (var invoice in invoices)
//    {
//        var paymentIds = await _paymentService.GetPaymentIdsByInvoiceId(invoice.InvoiceId);

//        invoiceDtos.Add(new GetInvoiceDto
//        {
//            InvoiceId = invoice.InvoiceId,
//            Status = invoice.Status,
//            InvoiceNumber = invoice.InvoiceNumber,
//            Amount = invoice.Amount,
//            DeductionAmount = invoice.DeductionAmount,
//            OrderId = invoice.OrderId,
//            OrderCustomId = invoice.Order.CustomId,
//            SalesCostWeight = invoice.SalesCostWeight,
//            GrossNetPallet = invoice.GrossNetPallet,
//            MarginProfitCartons = invoice.MarginProfitCartons,
//            InvoiceDate = invoice.InvoiceDate,
//            DueDate = invoice.DueDate,
//            IsFullyPaid = invoice.IsFullyPaid,
//            DocumentId = invoice.DocumentId,
//            PaymentIds = paymentIds
//        });
//    }

//    return invoiceDtos;
//}