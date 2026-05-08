using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ProducingAPI.AppFiles.DocumentTemplates.Invoice.DTOs;
using System.Globalization;


namespace ProducingAPI.AppFiles.DocumentTemplates.Invoice.Templates
{
    public class InvoicePdfDocument(InvoiceTemplateDataDto data) : IDocument
    {
        private readonly InvoiceTemplateDataDto _data = data;

        private static readonly string Blue = "#0c3578";

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        private static string FormatDate(string? raw) =>
            string.IsNullOrWhiteSpace(raw) || !DateTime.TryParse(raw, out var d) ? (raw ?? "") : d.ToString("MM/dd/yyyy");

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(25);
                page.DefaultTextStyle(TextStyle.Default.FontSize(10).FontFamily("Arial"));

                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeBody);
            });
        }

        // ========================= HEADER =========================

        private void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                // LEFT
                row.RelativeItem(3).Column(col =>
                {
                    col.Item().Text("Invoice")
                        .FontSize(16).Bold();

                    col.Item().PaddingTop(2).Text("Producing Inc.")
                        .FontSize(13).SemiBold();

                    col.Item().Text("10720 Caribbean Blvd. #400");
                    col.Item().Text("Cutler Bay, FL 33189");
                    col.Item().Text("(305) 401-6360 Fax (305) 242-2648");
                });

                // RIGHT – FIXED GRID
                row.RelativeItem(2).Border(1).BorderColor(Blue).Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn();
                        c.RelativeColumn();
                    });

                    void Header(string t) =>
                        table.Cell().Background(Blue).Padding(3)
                            .Text(t).FontColor(Colors.White).Bold();

                    void Value(string t) =>
                        table.Cell().Padding(3)
                            .BorderBottom(1)
                            .BorderColor(Blue)
                            .Text(t ?? "-");

                    Header("Ship Date");
                    Header("Invoice No.");
                    Value(FormatDate(_data.ShipDate));
                    Value(_data.InvoiceNumber);

                    Header("Arrival Date");
                    Header("File No.");
                    Value(FormatDate(_data.ArrivalDate));
                    Value(_data.FileNumber);

                    Header("Terms");
                    Header("PO No.");
                    Value(_data.Terms ?? "Net 21");
                    Value(_data.PoNumber);
                });
            });
        }

        // ========================= BODY =========================

        private void ComposeBody(IContainer container)
        {
            container.PaddingVertical(10).Column(col =>
            {
                // -------- BILL TO / SHIP TO --------
                col.Item().Row(row =>
                {
                    row.RelativeItem().Border(1).BorderColor(Blue).Padding(4).Column(c =>
                    {
                        c.Item().Background(Blue).Padding(3)
                            .Text("Bill To").FontColor(Colors.White).Bold();
                        c.Item().Text(_data.BillToName ?? "");
                        c.Item().Text(_data.BillToAddress ?? "");
                    });

                    row.ConstantItem(10);

                    row.RelativeItem().Border(1).BorderColor(Blue).Padding(4).Column(c =>
                    {
                        c.Item().Background(Blue).Padding(3)
                            .Text("Ship To").FontColor(Colors.White).Bold();
                        c.Item().Text(_data.ShipToName ?? "");
                        c.Item().Text(_data.ShipToAddress ?? "");
                    });
                });

                // -------- COMMENTS --------
                col.Item().PaddingTop(8).Border(1).BorderColor(Blue).Column(c =>
                {
                    c.Item().Background(Blue).Padding(3)
                        .Text("Comments").FontColor(Colors.White).Bold();
                    c.Item().Padding(5).Text(_data.Comments ?? "");
                });

                // -------- CARRIER (HEADERS + VALUES) --------
                col.Item().PaddingTop(8).Border(1).BorderColor(Blue)
                    .Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.RelativeColumn();
                            cols.RelativeColumn();
                            cols.RelativeColumn();
                            cols.RelativeColumn();
                            cols.RelativeColumn();
                            cols.RelativeColumn();
                            cols.RelativeColumn();
                        });

                        void H(string t) =>
                            table.Cell().Background(Blue).Padding(3)
                                .Text(t).FontColor(Colors.White).Bold();

                        void V(string t) =>
                            table.Cell().Padding(3).Text(t ?? "");

                        H("Carrier");
                        H("Vehicle#");
                        H("Trailer#");
                        H("Frt Billing");
                        H("Frt Rate");
                        H("Time");
                        H("Sales Person");

                        V(_data.Carrier);
                        V(_data.VehicleNumber);
                        V(_data.TrailerNumber);
                        V(_data.FreightBilling);
                        V(_data.FreightRate);
                        V(_data.Time);
                        V(_data.SalesPerson);
                    });

                // -------- ITEMS TABLE --------
                col.Item().PaddingTop(8).Border(1).BorderColor(Blue)
                    .Table(table =>
                    {
                        // A4 content width ≈ 545pt. Constants sum = 415pt → Description gets ~130pt
                        // (enough for ~25-char product names; Ref# wide enough to avoid wrapping)
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(48);   // Ref#     — was 28, increased to stop breaking
                            columns.ConstantColumn(38);   // Qty
                            columns.RelativeColumn();     // Description — flexible, gets ~130pt
                            columns.ConstantColumn(63);   // ST/Cnty  — fits "United States"
                            columns.ConstantColumn(53);   // Label
                            columns.ConstantColumn(63);   // Contract
                            columns.ConstantColumn(78);   // Price    — fits "$12,324.1234"
                            columns.ConstantColumn(82);   // Extension — fits "$99,999.9999"
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellHeader).AlignCenter().Text("Ref#").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(CellHeader).AlignCenter().Text("Qty").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(CellHeader).AlignCenter().Text("Description").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(CellHeader).AlignCenter().Text("ST/Cnty").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(CellHeader).AlignCenter().Text("Label").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(CellHeader).AlignCenter().Text("Contract").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(CellHeader).AlignCenter().Text("Price").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(CellHeader).AlignCenter().Text("Extension").FontColor(Colors.White).SemiBold();
                        });

                        foreach (var item in _data.Items)
                        {
                            table.Cell().Element(CellBody).AlignCenter().Text(item.RefNumber ?? "");
                            table.Cell().Element(CellBody).AlignCenter().Text(item.Quantity.ToString("N0"));
                            table.Cell().Element(CellBody).AlignCenter().Text(item.Description ?? "");
                            table.Cell().Element(CellBody).AlignCenter().Text(item.STCountry ?? "");
                            table.Cell().Element(CellBody).AlignCenter().Text(item.Label ?? "");
                            table.Cell().Element(CellBody).AlignCenter().Text(item.Contract ?? "");

                            table.Cell().Element(CellBody).AlignCenter().Text(
                                "$" + item.UnitPrice.ToString("N4", CultureInfo.InvariantCulture).TrimEnd('0').TrimEnd('.'));

                            table.Cell().Element(CellBody).AlignCenter().Text(
                                "$" + item.Extension.ToString("N4", CultureInfo.InvariantCulture).TrimEnd('0').TrimEnd('.'));
                        }

                        static IContainer CellHeader(IContainer c) =>
                            c.Background(Blue)
                             .Padding(3)
                             .BorderRight(1)
                             .BorderColor(Colors.White);

                        static IContainer CellBody(IContainer c) =>
                            c.Padding(3)
                             .BorderBottom(0.5f)
                             .BorderColor(Colors.Grey.Lighten2);
                    });

                // -------- TOTAL DUE --------
                col.Item().PaddingTop(10).AlignRight()
                    .Text("Total Due    $" + _data.TotalDue.ToString("N2", CultureInfo.InvariantCulture))
                    .FontSize(12).Bold();

                // -------- LEGAL / PACA BLOCK --------
                col.Item().PaddingTop(12).Border(1).BorderColor(Blue).Column(c =>
                {
                    c.Item().Padding(6).Text(
    @"The perishable agricultural commodities listed on this invoice are sold subject to the statutory trust authorized by section 5 (c) of the Perishable Agricultural
Commodities Act, 1930 (7 U.S.C. 499e(c)). The seller of these commodities retains a trust claim over these commodities, all inventories of food or other
products derived from these commodities, and any receivables or proceeds from the sale of these commodities until full payment is received. Any claims for
shortage, damage or condition will not be honored unless the problem is reported in writing to Seller within eight (8) hours of receipt of the product and a timely
USDA inspection is performed on the product. Interest shall accrue on any past-due account balance at the rate of 1.5% per month (18% per annum). In the
event collection action becomes necessary, Buyer agrees to pay all costs of collection, including attorneys' fees.")
                    .FontSize(8);

                    c.Item().PaddingTop(8).AlignCenter().Text("PLEASE REMIT PAYMENT TO:").Bold();
                    c.Item().AlignCenter().Text("Producing Inc");
                    c.Item().AlignCenter().Text("10720 Caribbean Blvd #400");
                    c.Item().AlignCenter().Text("Cutler Bay, FL 33189");
                });
            });
        }
    }

    public class InvoicePdfDocumentOLD(InvoiceTemplateDataDto data) : IDocument
    {
        private readonly InvoiceTemplateDataDto _data = data;

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(25);
                page.DefaultTextStyle(TextStyle.Default.FontSize(10).FontFamily("Arial"));
                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeBody);
                page.Footer().Element(ComposeFooter);
            });
        }

        private void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                // Left: Company info
                row.RelativeItem(3).Column(col =>
                {
                    col.Item().Text("Invoice")
                        .FontSize(16)
                        .Bold()
                        .FontColor(Colors.Blue.Medium);

                    col.Item().PaddingTop(2).Text("Producing Inc.")
                        .FontSize(13)
                        .SemiBold();

                    col.Item().Text("10720 Caribbean Blvd. #400");
                    col.Item().Text("Cutler Bay, FL 33189");
                    col.Item().Text("(305) 401-6360 Fax (305) 242-2648");
                });

                // Right: Info table
                row.RelativeItem(2).Border(1).BorderColor(Colors.Blue.Medium).Padding(4).Column(col =>
                {
                    InfoRow(col, "Ship Date", _data.ShipDate);
                    InfoRow(col, "Invoice No.", _data.InvoiceNumber);
                    InfoRow(col, "Arrival Date", _data.ArrivalDate ?? "-");
                    InfoRow(col, "File No.", _data.FileNumber ?? "-");
                    InfoRow(col, "Terms", _data.Terms ?? "Net 21");
                    InfoRow(col, "PO No.", _data.PoNumber ?? "-");
                });
            });
        }

        private static void InfoRow(ColumnDescriptor col, string label, string value)
        {
            col.Item().Row(r =>
            {
                r.RelativeItem(1).Background(Colors.Blue.Medium).Padding(2)
                    .Text(label).FontColor(Colors.White).Bold();
                r.RelativeItem(1.2f).AlignRight().Padding(2).BorderLeft(1)
                    .Text(value).FontColor(Colors.Black);
            });
        }

        private void ComposeBody(IContainer container)
        {
            container.PaddingVertical(10).Column(col =>
            {
                // Bill To / Ship To
                col.Item().Row(row =>
                {
                    row.RelativeItem().Border(1).BorderColor(Colors.Blue.Medium).Padding(4).Column(c =>
                    {
                        c.Item().Background(Colors.Blue.Medium).Padding(3)
                            .Text("Bill To").FontColor(Colors.White).Bold();
                        c.Item().Text(_data.BillToName ?? "");
                        c.Item().Text(_data.BillToAddress ?? "");
                    });

                    row.ConstantItem(10);

                    row.RelativeItem().Border(1).BorderColor(Colors.Blue.Medium).Padding(4).Column(c =>
                    {
                        c.Item().Background(Colors.Blue.Medium).Padding(3)
                            .Text("Ship To").FontColor(Colors.White).Bold();
                        c.Item().Text(_data.ShipToName ?? "");
                        c.Item().Text(_data.ShipToAddress ?? "");
                    });
                });

                // Comments section
                col.Item().PaddingTop(8).Border(1).BorderColor(Colors.Blue.Medium).Column(c =>
                {
                    c.Item().Background(Colors.Blue.Medium).Padding(3)
                        .Text("Comments").FontColor(Colors.White).Bold();
                    c.Item().Padding(5).Text(_data.Comments ?? "");
                });

                // Carrier details (optional row)
                col.Item().PaddingTop(8).Border(1).BorderColor(Colors.Blue.Medium).Column(c =>
                {
                    c.Item().Background(Colors.Blue.Medium).Padding(3)
                        .Text("Carrier Details").FontColor(Colors.White).Bold();

                    c.Item().Row(r =>
                    {
                        r.RelativeItem().Text($"Carrier: {_data.Carrier ?? ""}");
                        r.RelativeItem().Text($"Vehicle#: {_data.VehicleNumber ?? ""}");
                        r.RelativeItem().Text($"Trailer#: {_data.TrailerNumber ?? ""}");
                        r.RelativeItem().Text($"Frt Billing: {_data.FreightBilling ?? ""}");
                        r.RelativeItem().Text($"Frt Rate: {_data.FreightRate ?? ""}");
                        r.RelativeItem().Text($"Time: {_data.Time ?? ""}");
                        r.RelativeItem().Text($"Sales Person: {_data.SalesPerson ?? ""}");
                    });
                });

                // Items Table
                col.Item().PaddingTop(8).Border(1).BorderColor(Colors.Blue.Medium)
                    .Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(35);   // Ref#
                            columns.ConstantColumn(35);   // Qty
                            columns.RelativeColumn(3);    // Description
                            columns.ConstantColumn(50);   // ST/Cnty
                            columns.ConstantColumn(50);   // Label
                            columns.ConstantColumn(50);   // Contract
                            columns.ConstantColumn(60);   // Price
                            columns.ConstantColumn(60);   // Extension
                        });

                        // Header row
                        table.Header(header =>
                        {
                            var headers = new[] { "Reff#", "Qty", "Description", "ST/Cnty", "Label", "Contract", "Price", "Extension" };
                            foreach (var h in headers)
                                header.Cell().Element(CellHeader).Text(h).FontColor(Colors.White).SemiBold();
                        });

                        // Body
                        foreach (var item in _data.Items)
                        {
                            table.Cell().Element(CellBody).Text(item.RefNumber ?? "");
                            table.Cell().Element(CellBody).Text(item.Quantity.ToString());
                            table.Cell().Element(CellBody).Text(item.Description ?? "");
                            table.Cell().Element(CellBody).Text(item.STCountry ?? "");
                            table.Cell().Element(CellBody).Text(item.Label ?? "");
                            table.Cell().Element(CellBody).Text(item.Contract ?? "");
                            table.Cell().Element(CellBody).AlignRight().Text($"{item.UnitPrice:F2}");
                            table.Cell().Element(CellBody).AlignRight().Text($"{item.Extension:F2}");
                        }

                        static IContainer CellHeader(IContainer c) =>
                            c.Background(Colors.Blue.Medium)
                             .PaddingVertical(3)
                             .PaddingHorizontal(3)
                             .BorderRight(1)
                             .BorderColor(Colors.White);

                        static IContainer CellBody(IContainer c) =>
                            c.PaddingVertical(3)
                             .PaddingHorizontal(3)
                             .BorderBottom(0.5f)
                             .BorderColor(Colors.Grey.Lighten2);
                    });

                // Total Due
                col.Item().PaddingTop(10).AlignRight()
                    .Text($"Total Due: €{_data.TotalDue.ToString("F2", CultureInfo.InvariantCulture)}")
                    .FontSize(12)
                    .Bold();

                // Payment Note
                col.Item().PaddingTop(4)
                    .Text("PLEASE PAY FROM THIS DOCUMENT. THIS IS YOUR INVOICE.")
                    .FontSize(9)
                    .Bold();
            });
        }

        private void ComposeFooter(IContainer container)
        {
            container.PaddingTop(10).Column(col =>
            {
                col.Item().Padding(6).Text(
                    "The perishable agricultural commodities listed on this invoice are sold subject to the statutory trust authorized by section 5 (c) of the Perishable Agricultural Commodities Act, 1930 (7 U.S.C. 499e(c)). The seller of these commodities retains a trust claim over these commodities, all inventories of food or other products derived from these commodities, and any receivables or proceeds from the sale of these commodities until full payment is received. Any claims for shortage, damage or condition will not be honored unless the problem is reported in writing to Seller within eight (8) hours of receipt of the product and a timely USDA inspection is performed on the product. Interest shall accrue on any past-due account balance at the rate of 1.5% per month (18% per annum). In the event collection action becomes necessary, Buyer agrees to pay all costs of collection, including attorneys' fees."
                )
                .FontSize(8);

                col.Item().AlignCenter().PaddingTop(10).Text("PLEASE REMIT PAYMENT TO:").SemiBold();
                col.Item().AlignCenter().Text("Producing Inc.");
                col.Item().AlignCenter().Text("10720 Caribbean Blvd #400, Cutler Bay, FL 33189");
            });
        }
    }
}

//public void Compose(IDocumentContainer container)
//{
//    container.Page(page =>
//    {
//        page.Size(PageSizes.A4);
//        page.Margin(40);
//        page.DefaultTextStyle(x => x.FontSize(11));
//        page.Content().Column(col =>
//        {
//            // Header
//            col.Item().Text($"Invoice #{_data.InvoiceNumber}")
//                .FontSize(18).SemiBold().AlignCenter();

//            col.Item().Text($"Customer: {_data.CustomerName}");
//            col.Item().Text($"Address: {_data.CustomerAddress}");
//            col.Item().Text($"Ship Date: {_data.ShipDate}");
//            col.Item().LineHorizontal(1).LineColor(Colors.Grey.Medium);

//            // Table header
//            col.Item().Row(row =>
//            {
//                row.ConstantItem(60).Text("Qty").Bold();
//                row.RelativeItem(3).Text("Description").Bold();
//                row.RelativeItem().Text("Unit Price").Bold().AlignRight();
//                row.RelativeItem().Text("Total").Bold().AlignRight();
//            });

//            // Table body
//            foreach (var item in _data.Items)
//            {
//                col.Item().Row(row =>
//                {
//                    row.ConstantItem(60).Text(item.Quantity.ToString());
//                    row.RelativeItem(3).Text(item.Description);
//                    row.RelativeItem().Text($"{item.UnitPrice:F2}").AlignRight();
//                    row.RelativeItem().Text($"{item.Quantity * item.UnitPrice:F2}").AlignRight();
//                });
//            }

//            // Total
//            col.Item().LineHorizontal(1).LineColor(Colors.Grey.Medium);
//            col.Item().AlignRight().Text($"Total: €{_data.TotalAmount:F2}")
//                .FontSize(14).SemiBold();
//        });
//    });
//}
