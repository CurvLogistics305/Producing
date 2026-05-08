using ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditAch.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditAch.Templates
{
    public class CustomerCreditAchPdfDocument(CustomerCreditAchTemplateDataDto data) : IDocument
    {
        private readonly CustomerCreditAchTemplateDataDto _data = data;

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(35);
                page.DefaultTextStyle(
                    TextStyle.Default.FontFamily("Arial").FontSize(10)
                );

                page.Content().Column(col =>
                {
                    col.Spacing(10);

                    ComposeHeader(col);
                    ComposeCompanySection(col);
                    ComposeAccountType(col);
                    ComposeBankSection(col);
                    ComposeSeparator(col);
                    ComposeLegalText(col);
                    ComposeSignature(col);
                });
            });
        }

        // ------------------------------------------------------

        private void ComposeHeader(ColumnDescriptor col)
        {
            col.Item().AlignCenter().Text("Producing Inc.")
                .FontSize(14).Bold();

            col.Item().AlignCenter()
                .Text("10720 Caribbean Blvd #400\nCutler Bay, FL 33189")
                .FontSize(9);

            col.Item().PaddingTop(10).AlignCenter()
                .Text("Funds Transfer Authorization Agreement")
                .FontSize(12).Bold();
        }

        // ------------------------------------------------------

        private void ComposeCompanySection(ColumnDescriptor col)
        {
            col.Item().PaddingTop(15).Text(t =>
            {
                t.Span("Company Name: ").Bold();
                t.Span(_data.CompanyName ?? "");
            });

            col.Item().Text(t =>
            {
                t.Span("1099 Information (US only) – Social Security # or Tax ID: ").Bold();
                t.Span(_data.TaxIdOrEin ?? "");
            });

            col.Item().PaddingTop(10).Text(t =>
            {
                t.Span("Contact Name: ").Bold();
                t.Span(_data.ContactName ?? "");
            });

            col.Item().Row(r =>
            {
                r.RelativeItem().Text(t =>
                {
                    t.Span("Contact Phone #: ").Bold();
                    t.Span(_data.ContactPhone ?? "");
                });

                r.RelativeItem().Text(t =>
                {
                    t.Span("Contact Fax #: ").Bold();
                    t.Span(_data.ContactFax ?? "");
                });
            });
        }

        // ------------------------------------------------------

        private void ComposeAccountType(ColumnDescriptor col)
        {
            col.Item().PaddingTop(10).Text(t =>
            {
                t.Span("Account type (circle one): ").Bold();
                t.Span("CHECKING    SAVING    FACTOR").Bold();
            });

            col.Item().Text("*please attach notice of assignment for factoring company")
                .FontSize(9).Italic();
        }

        // ------------------------------------------------------

        private void ComposeBankSection(ColumnDescriptor col)
        {
            col.Item().PaddingTop(12).Text("Please fill out the required fields below:")
                .Bold();

            col.Item().PaddingTop(8).Text(t =>
            {
                t.Span("Name of Financial Institution: ").Bold();
                t.Span(_data.BankName ?? "");
            });

            col.Item().Text(t =>
            {
                t.Span("Address: ").Bold();
                t.Span(_data.BankAddress ?? "");
            });

            col.Item().Text(t =>
            {
                t.Span("Bank Routing # / Bank TR#: ").Bold();
                t.Span(_data.RoutingNumber ?? "");
            });

            col.Item().Text(t =>
            {
                t.Span("Account #: ").Bold();
                t.Span(_data.AccountNumber ?? "");
            });
        }

        // ------------------------------------------------------

        private void ComposeSeparator(ColumnDescriptor col)
        {
            col.Item().PaddingTop(15).AlignCenter()
                .Text("****************************************")
                .FontSize(9);
        }

        // ------------------------------------------------------

        private void ComposeLegalText(ColumnDescriptor col)
        {
            col.Item().PaddingTop(10).Text(
                "Neither party shall be liable for any failures or errors beyond its reasonable control, " +
                "including, without limitation, mechanical, electronic, or communication failure or errors. " +
                "Neither party shall be liable to the other for any special, incidental, exemplary, or " +
                "consequential damages arising from or resulting from any delay, omission, error, or failure " +
                "in the electronic transfer of funds."
            ).FontSize(9);

            col.Item().PaddingTop(8).Text(
                "This authority shall remain in effect until terminated upon (30) days written notice by the payee. " +
                "Notice of termination shall in no way affect debit/credit entries initiated before the actual receipt of the notice."
            ).FontSize(9);

            col.Item().PaddingTop(8).Text(
                "I authorize my payment(s) to be sent to the financial institution named above by signing this form."
            ).Bold().FontSize(9);
        }

        // ------------------------------------------------------

        private void ComposeSignature(ColumnDescriptor col)
        {
            col.Item().PaddingTop(25).Column(c =>
            {
                c.Spacing(12);

                c.Item().AlignCenter().Text(t =>
                {
                    t.Span("Authorized Signature: ");
                    t.Span("_______________________________");
                });

                c.Item().AlignCenter().Text(t =>
                {
                    t.Span("Title: ");
                    t.Span("_______________________________");
                });
            });

            col.Item().PaddingTop(12)
                .AlignCenter()
                .Text("VOIDED CHECK MUST BE ATTACHED TO PROCESS REQUEST")
                .Bold()
                .FontColor(Colors.Red.Medium);
        }
    }
}
