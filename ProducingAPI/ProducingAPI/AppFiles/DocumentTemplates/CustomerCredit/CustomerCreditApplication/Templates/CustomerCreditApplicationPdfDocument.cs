using ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditApplication.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditApplication.Templates
{
    public class CustomerCreditApplicationPdfDocument(CustomerCreditApplicationTemplateDataDto data) : IDocument
    {
        private readonly CustomerCreditApplicationTemplateDataDto _data = data;

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(
                    TextStyle.Default.FontSize(10).FontFamily("Arial")
                );

                page.Content().Column(col =>
                {
                    col.Spacing(12);

                    ComposeHeader(col);
                    ComposeBusinessInfo(col);
                    ComposeOwnersAndBank(col);
                    ComposeSuppliers(col);
                    ComposeFooter(col);
                });
            });
        }

        /* ---------------- HEADER ---------------- */

        private void ComposeHeader(ColumnDescriptor col)
        {
            col.Item().Row(row =>
            {
                // LEFT: Logo placeholder
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("Producing Inc.")
                        .FontSize(14)
                        .Bold();

                    c.Item().PaddingTop(8)
                        .Text($"Company Name: {_data.CompanyName}")
                        .Bold();
                });

                // RIGHT: Title + Date
                row.RelativeItem().AlignRight().Column(c =>
                {
                    c.Item().Text("Credit Application")
                        .FontSize(18)
                        .Bold();

                    c.Item().PaddingTop(4)
                        .Text($"Date: {_data.ApplicationDate:MM/dd/yyyy}")
                        .FontSize(10);
                });
            });

            col.Item()
                .PaddingTop(10)
                .LineHorizontal(1);
        }

        /* ------------- BUSINESS INFO ------------- */

        private void ComposeBusinessInfo(ColumnDescriptor col)
        {
            col.Item().Text($"Address: {_data.BusinessAddress}").Bold();
            col.Item().Text($"City/State/Zip: {_data.City}, {_data.State} {_data.ZipCode}").Bold();

            col.Item().Row(r =>
            {
                r.RelativeItem().Text($"Phone #: {_data.PhoneNumber}").Bold();
                r.RelativeItem().Text($"Fax #: {_data.FaxNumber}").Bold();
            });

            col.Item().Text($"EIN: {_data.EIN}").Bold();

            col.Item().PaddingTop(6).Text("Please check the appropriate:").Bold();

            col.Item().Text(
                "___ Proprietorship    ___ Partnership    ___ Corporation    ___ Limited Liability"
            );

            col.Item().PaddingTop(6)
                .Text($"If a subsidiary, please list the Parent Company: {_data.ParentCompany}");

            col.Item().Row(r =>
            {
                r.RelativeItem().Text($"Year Established: {_data.YearEstablished}").Bold();
                r.RelativeItem().Text($"Type of Business: {_data.TypeOfBusiness}").Bold();
            });

            col.Item().Row(r =>
            {
                r.RelativeItem().Text($"Est. Monthly Purchases: ${_data.EstimatedMonthlyPurchases:N2}").Bold();
                r.RelativeItem().Text($"Credit Amount Requested: ${_data.CreditAmountRequested:N2}").Bold();
            });

            col.Item().Row(r =>
            {
                r.RelativeItem().Text($"Accounts Payable Contact: {_data.AccountsPayableContact}").Bold();
                r.RelativeItem().Text($"Email Invoices To: {_data.InvoiceEmail}").Bold();
            });
        }

        /* ----------- OWNERS & BANK INFO ----------- */

        private void ComposeOwnersAndBank(ColumnDescriptor col)
        {
            col.Item().PaddingTop(16).Row(row =>
            {
                // LEFT COLUMN — OWNERS
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("OWNERS / PARTNERS / OFFICERS")
                        .Bold();

                    c.Item().PaddingTop(8).Text($"Owner’s Name: {_data.OwnerName}");
                    c.Item().Text($"Partner’s Name: {_data.Partner1Name}");
                    c.Item().Text($"Partner’s Name: {_data.Partner2Name}");
                    c.Item().Text($"President: {_data.President}");
                    c.Item().Text($"Vice-President: {_data.VicePresident}");
                    c.Item().Text($"Controller: {_data.Controller}");
                    c.Item().Text($"A/P Supervisor: {_data.APSupervisor}");
                });

                row.ConstantItem(24);

                // RIGHT COLUMN — BANK
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("BANK REFERENCE")
                        .Bold();

                    c.Item().PaddingTop(8).Text($"Name: {_data.BankName}");
                    c.Item().Text($"Address: {_data.BankAddress}");
                    c.Item().Text($"City: {_data.BankCity}");
                    c.Item().Text($"State: {_data.BankState}");
                    c.Item().Text($"Phone #: {_data.BankPhone}");
                    c.Item().Text($"Contact Person: {_data.BankContactPerson}");
                    c.Item().Text($"Account #: {_data.BankAccountNumber}");
                });
            });
        }

        /* ------------- SUPPLIERS ----------------- */

        private void ComposeSuppliers(ColumnDescriptor col)
        {
            col.Item().PaddingTop(15)
                .Text("SUPPLIER REFERENCES")
                .Bold();

            var suppliers = _data.SupplierReferences.Take(4).ToList();

            for (int i = 0; i < suppliers.Count; i += 2)
            {
                col.Item().PaddingTop(8).Row(row =>
                {
                    // LEFT supplier
                    row.RelativeItem().Column(c =>
                    {
                        var s = suppliers[i];
                        c.Item().Text($"Name: {s.SupplierName}");
                        c.Item().Text($"Address: {s.SupplierAddress}");
                        c.Item().Text($"City: {s.City}    State: {s.State}");
                    });

                    // GAP
                    row.ConstantItem(30);

                    // RIGHT supplier (if exists)
                    if (i + 1 < suppliers.Count)
                    {
                        row.RelativeItem().Column(c =>
                        {
                            var s = suppliers[i + 1];
                            c.Item().Text($"Name: {s.SupplierName}");
                            c.Item().Text($"Address: {s.SupplierAddress}");
                            c.Item().Text($"City: {s.City}    State: {s.State}");
                        });
                    }
                });
            }
        }

        /* ---------------- FOOTER ----------------- */

        private void ComposeFooter(ColumnDescriptor col)
        {
            col.Item().PageBreak();

            // Header repeat
            ComposeHeader(col);

            col.Item().PaddingTop(20)
                .AlignCenter()
                .Text("CREDIT TERMS")
                .Bold();

            col.Item().PaddingTop(8)
                .AlignCenter()
                .Text(
                    "Credit terms for all customers are net 10 days from the invoice date. " +
                    "P.A.C.A. Regulations are enforced per guidelines set forth by the P.A.C.A."
                )
                .Bold();

            col.Item().PaddingTop(30)
                .AlignCenter()
                .Text("AUTHORIZED SIGNATURE")
                .Bold();

            col.Item().PaddingTop(18).Column(c =>
            {
                c.Spacing(18);

                c.Item().Row(r =>
                {
                    r.ConstantItem(70)
                        .PaddingTop(6)
                        .Text("Name:");

                    r.RelativeItem()
                        .PaddingTop(12)
                        .LineHorizontal(1);
                });

                c.Item().Row(r =>
                {
                    r.ConstantItem(70)
                        .PaddingTop(6)
                        .Text("Title:");

                    r.RelativeItem()
                        .PaddingTop(12)
                        .LineHorizontal(1);
                });

                c.Item().Row(r =>
                {
                    r.ConstantItem(70)
                        .PaddingTop(6)
                        .Text("Signature:");

                    r.RelativeItem()
                        .PaddingTop(12)
                        .LineHorizontal(1);
                });
            });
        }
    }
}
