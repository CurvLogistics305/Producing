using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Invoice;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments;

namespace ProducingAPI.Infrastructure.Extensions.Helpers
{
    public class InvoiceHelper(PaymentHelper paymentHelper)//IInvoiceRepository invoiceRepository, 
    {
        //NOTE: A o ka vyn najsen a jo
        //private readonly IInvoiceRepository _invoiceRepository = invoiceRepository;
        private readonly PaymentHelper _paymentHelper = paymentHelper;

        public async Task<GetInvoiceDto> GetInvoiceDtoByEntityAsync(Invoice invoice)
        {
            var payments = await _paymentHelper.GetPaymentsByInvoiceId(invoice.InvoiceId);

            return new GetInvoiceDto
            {
                InvoiceId = invoice.InvoiceId,
                Status = invoice.Status,
                InvoiceNumber = invoice.InvoiceNumber,
                Amount = invoice.Amount,
                DeductionAmount = invoice.DeductionAmount,
                OrderId = invoice.OrderId,
                OrderCustomId = invoice.Order.CustomId,
                SalesCostWeight = invoice.SalesCostWeight,
                GrossNetPallet = invoice.GrossNetPallet,
                MarginProfitCartons = invoice.MarginProfitCartons,
                InvoiceDate = invoice.InvoiceDate,
                DueDate = invoice.DueDate,
                IsFullyPaid = invoice.IsFullyPaid,
                DocumentId = invoice.DocumentId,
                PaymentIds = [.. payments.Select(p => p.PaymentId)]
            };
        }

        public async Task<List<GetInvoiceDto>> GetAllInvoiceDtosAsync(IEnumerable<Invoice> invoices)
        {
            var invoiceDtos = new List<GetInvoiceDto>();

            foreach (var invoice in invoices)
            {
                var invoiceDto = await GetInvoiceDtoByEntityAsync(invoice);
                invoiceDtos.Add(invoiceDto);
            }

            return invoiceDtos;
        }

        public async Task<Invoice> CreateInvoiceEntityAsync(CreateInvoiceDto invoiceDto)
        {
            return new Invoice
            {
                Status = invoiceDto.Status,
                InvoiceNumber = invoiceDto.InvoiceNumber,
                Amount = invoiceDto.Amount,
                DeductionAmount = invoiceDto.DeductionAmount,
                OrderId = invoiceDto.OrderId,
                SalesCostWeight = invoiceDto.SalesCostWeight,
                GrossNetPallet = invoiceDto.GrossNetPallet,
                MarginProfitCartons = invoiceDto.MarginProfitCartons,
                InvoiceDate = invoiceDto.InvoiceDate,
                DueDate = invoiceDto.DueDate,
                IsFullyPaid = false, //Initial value
                DocumentId = invoiceDto.DocumentId
            };
        }

        public async Task UpdateInvoiceEntityAsync(Invoice invoice, UpdateInvoiceDto invoiceDto)
        {
            invoice.Status = invoiceDto.Status;
            invoice.InvoiceNumber = invoiceDto.InvoiceNumber;
            invoice.Amount = invoiceDto.Amount;
            invoice.DeductionAmount = invoiceDto.DeductionAmount;
            invoice.OrderId = invoiceDto.OrderId;
            invoice.SalesCostWeight = invoiceDto.SalesCostWeight;
            invoice.GrossNetPallet = invoiceDto.GrossNetPallet;
            invoice.MarginProfitCartons = invoiceDto.MarginProfitCartons;
            invoice.InvoiceDate = invoiceDto.InvoiceDate;
            invoice.DueDate = invoiceDto.DueDate;
            invoice.IsFullyPaid = invoiceDto.IsFullyPaid;
            invoice.DocumentId = invoiceDto.DocumentId;
        }
    }
}
