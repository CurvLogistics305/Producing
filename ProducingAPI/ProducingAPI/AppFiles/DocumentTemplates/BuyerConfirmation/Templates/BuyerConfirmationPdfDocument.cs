using ProducingAPI.AppFiles.DocumentTemplates.BuyerConfirmation.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ProducingAPI.AppFiles.DocumentTemplates.BuyerConfirmation.Templates
{
    public class BuyerConfirmationPdfDocument(BuyerConfirmationTemplateDataDto data) : IDocument
    {
        private readonly BuyerConfirmationTemplateDataDto _data = data;

        private static readonly string Blue = "#0c3578";

        private static readonly string[] headers =
        [
            "Pickup#", "Vendor", "QTY", "Description",
        "ST/Cnty", "Label", "Contract", "Price", "Brkg"
        ];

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
                    col.Item().Text("Confirmation of Sale")
                        .FontSize(16).Bold();

                    col.Item().PaddingTop(2).Text("Producing Inc.")
                        .FontSize(13).SemiBold();

                    col.Item().Text("10720 Caribbean Blvd. #400");
                    col.Item().Text("Cutler Bay , FL 33189");
                    col.Item().Text("(305) 401-6360 Fax (305) 242-2648");
                });

                // RIGHT – FIXED GRID (TABLE)
                row.RelativeItem(2).Border(1).BorderColor(Blue).Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn();
                        c.RelativeColumn();
                    });

                    void HeaderCell(string t) =>
                        table.Cell()
                            .Background(Blue)
                            .Padding(3)
                            .Text(t)
                            .FontColor(Colors.White)
                            .Bold();

                    void ValueCell(string t) =>
                        table.Cell()
                            .Padding(3)
                            .BorderBottom(1)
                            .BorderColor(Blue)
                            .Text(t ?? "-");

                    HeaderCell("Ship Date");
                    HeaderCell("Invoice No.");
                    ValueCell(FormatDate(_data.ShipDate));
                    ValueCell(_data.InvoiceNumber);

                    HeaderCell("Arrival Date");
                    HeaderCell("File No.");
                    ValueCell(FormatDate(_data.ArrivalDate));
                    ValueCell(_data.FileNumber);

                    HeaderCell("Terms");
                    HeaderCell("PO No.");
                    ValueCell(_data.Terms ?? "Net 10");
                    ValueCell(_data.PoNumber);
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
                        c.Item().Text(_data.BillTo ?? "");
                    });

                    row.ConstantItem(10);

                    row.RelativeItem().Border(1).BorderColor(Blue).Padding(4).Column(c =>
                    {
                        c.Item().Background(Blue).Padding(3)
                            .Text("Ship To").FontColor(Colors.White).Bold();
                        c.Item().Text(_data.ShipTo ?? "");
                    });
                });

                // -------- COMMENTS --------
                col.Item().PaddingTop(8).Border(1).BorderColor(Blue).Column(c =>
                {
                    c.Item().Background(Blue).Padding(3)
                        .Text("Comments").FontColor(Colors.White).Bold();
                    c.Item().Padding(5).Text(_data.Comments ?? "");
                });

                // -------- CARRIER (HEADERS + VALUES, NO TITLE) --------
                col.Item().PaddingTop(8).Border(1).BorderColor(Blue)
                    .Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.RelativeColumn(); // Carrier
                            cols.RelativeColumn(); // Vehicle#
                            cols.RelativeColumn(); // Trailer#
                            cols.RelativeColumn(); // Frt Billing
                            cols.RelativeColumn(); // Frt Rate
                            cols.RelativeColumn(); // Time
                            cols.RelativeColumn(); // Sales Person
                        });

                        void Header(string t) =>
                            table.Cell().Background(Blue).Padding(3)
                                .Text(t).FontColor(Colors.White).Bold();

                        void Value(string t) =>
                            table.Cell().Padding(3)
                                .Text(t ?? "");

                        Header("Carrier");
                        Header("Vehicle#");
                        Header("Trailer#");
                        Header("Frt Billing");
                        Header("Frt Rate");
                        Header("Time");
                        Header("Sales Person");

                        Value(_data.Carrier);
                        Value(_data.VehicleNumber);
                        Value(_data.TrailerNumber);
                        Value(_data.FreightBilling);
                        Value(_data.FreightRate ?? "");
                        Value(_data.Time);
                        Value(_data.SalesPerson);
                    });

                // -------- ITEMS TABLE (UNCHANGED) --------
                col.Item().PaddingTop(8).Border(1).BorderColor(Blue)
                    .Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(60);
                            cols.RelativeColumn(2);
                            cols.ConstantColumn(40);
                            cols.RelativeColumn(3);
                            cols.ConstantColumn(60);
                            cols.ConstantColumn(60);
                            cols.ConstantColumn(60);
                            cols.ConstantColumn(60);
                            cols.ConstantColumn(50);
                        });

                        table.Header(header =>
                        {
                            foreach (var h in headers)
                                header.Cell().Element(HCell)
                                    .AlignCenter().Text(h).FontColor(Colors.White).SemiBold();
                        });

                        foreach (var item in _data.Items)
                        {
                            var priceStr = "$" + item.Price.ToString("N4", System.Globalization.CultureInfo.InvariantCulture)
                                .TrimEnd('0').TrimEnd('.');

                            table.Cell().Element(BCell).AlignCenter().Text(item.PickupNumber ?? "");
                            table.Cell().Element(BCell).AlignCenter().Text(item.Vendor ?? "");
                            table.Cell().Element(BCell).AlignCenter().Text(item.Quantity.ToString());
                            table.Cell().Element(BCell).AlignCenter().Text(item.Description ?? "");
                            table.Cell().Element(BCell).AlignCenter().Text(item.STCountry ?? "");
                            table.Cell().Element(BCell).AlignCenter().Text(item.Label ?? "");
                            table.Cell().Element(BCell).AlignCenter().Text(item.Contract ?? "");
                            table.Cell().Element(BCell).AlignCenter().Text(priceStr);
                            table.Cell().Element(BCell).AlignCenter().Text(item.Brkg ?? "");
                        }

                        static IContainer HCell(IContainer c) =>
                            c.Background(Blue).Padding(3)
                                .BorderRight(1).BorderColor(Colors.White);

                        static IContainer BCell(IContainer c) =>
                            c.Padding(3)
                                .BorderBottom(0.5f)
                                .BorderColor(Colors.Grey.Lighten2);
                    });

                // -------- BLANK CONFIRMATION SECTION --------
                col.Item().PaddingTop(10).Border(1).BorderColor(Blue).Column(c =>
                {
                    c.Item().Background(Blue).Padding(3)
                        .Text("Confirmation").FontColor(Colors.White).Bold();

                    c.Item().Height(50); // intentionally blank
                });
            });
        }
    }
    public class BuyerConfirmationPdfDocumentOLD(BuyerConfirmationTemplateDataDto data) : IDocument
    {
        private readonly BuyerConfirmationTemplateDataDto _data = data;

        private static readonly string Blue = "#0c3578";
        private static readonly string[] headers =
        [
            "Pickup#", "Vendor", "QTY", "Description",
            "ST/Cnty", "Label", "Contract", "Price", "Brkg"
        ];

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
            });
        }

        private void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                // LEFT
                row.RelativeItem(3).Column(col =>
                {
                    col.Item().Text("Confirmation of Sale")
                        .FontSize(16).Bold().FontColor(Colors.Black);

                    col.Item().PaddingTop(2).Text("Producing Inc.")
                        .FontSize(13).SemiBold();
                    col.Item().Text("10720 Caribbean Blvd. #400");
                    col.Item().Text("Cutler Bay , FL 33189");
                    col.Item().Text("(305) 401-6360 Fax (305) 242-2648");
                });

                // RIGHT BOX
                row.RelativeItem(2)
                    .Border(1).BorderColor(Blue).Padding(4).Column(col =>
                    {
                        Info(col, "Ship Date", _data.ShipDate);
                        Info(col, "Invoice No.", _data.InvoiceNumber);
                        Info(col, "Arrival Date", _data.ArrivalDate ?? "-");
                        Info(col, "File No.", _data.FileNumber ?? "-");
                        Info(col, "Terms", _data.Terms ?? "Net 10");
                        Info(col, "PO No.", _data.PoNumber ?? "-");
                    });
            });
        }

        private static void Info(ColumnDescriptor col, string label, string value)
        {
            col.Item().Row(r =>
            {
                r.RelativeItem(1)
                    .Background(Blue).Padding(2)
                    .Text(label).FontColor(Colors.White).Bold();

                r.RelativeItem(1.2f)
                    .AlignRight().Padding(2).BorderLeft(1)
                    .Text(value).FontColor(Colors.Black);
            });
        }

        private void ComposeBody(IContainer container)
        {
            container.PaddingVertical(10).Column(col =>
            {
                // BILL TO / SHIP TO
                col.Item().Row(row =>
                {
                    row.RelativeItem().Border(1).BorderColor(Blue)
                        .Padding(4).Column(c =>
                        {
                            c.Item().Background(Blue).Padding(3)
                                .Text("Bill To").FontColor(Colors.White).Bold();
                            c.Item().Text(_data.BillTo ?? "");
                        });

                    row.ConstantItem(10);

                    row.RelativeItem().Border(1).BorderColor(Blue)
                        .Padding(4).Column(c =>
                        {
                            c.Item().Background(Blue).Padding(3)
                                .Text("Ship To").FontColor(Colors.White).Bold();
                            c.Item().Text(_data.ShipTo ?? "");
                        });
                });

                // COMMENTS
                col.Item().PaddingTop(8).Border(1).BorderColor(Blue).Column(c =>
                {
                    c.Item().Background(Blue).Padding(3)
                        .Text("Comments").FontColor(Colors.White).Bold();
                    c.Item().Padding(5).Text(_data.Comments ?? "");
                });

                // CARRIER DETAILS
                col.Item().PaddingTop(8).Border(1).BorderColor(Blue).Column(c =>
                {
                    c.Item().Background(Blue).Padding(3)
                        .Text("Carrier Details").FontColor(Colors.White).Bold();

                    c.Item().Row(r =>
                    {
                        r.RelativeItem().Text($"Carrier: {_data.Carrier}");
                        r.RelativeItem().Text($"Vehicle#: {_data.VehicleNumber}");
                        r.RelativeItem().Text($"Trailer#: {_data.TrailerNumber}");
                        r.RelativeItem().Text($"Frt Billing: {_data.FreightBilling}");
                        r.RelativeItem().Text($"Frt Rate: {_data.FreightRate}");
                        r.RelativeItem().Text($"Time: {_data.Time}");
                        r.RelativeItem().Text($"Sales Person: {_data.SalesPerson}");
                    });
                });

                // ITEMS TABLE
                col.Item().PaddingTop(8).Border(1).BorderColor(Blue)
                    .Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(60);  // Pickup#
                            cols.RelativeColumn(2);  // Vendor
                            cols.ConstantColumn(40); // Qty
                            cols.RelativeColumn(3);  // Desc
                            cols.ConstantColumn(60); // ST/Cnty
                            cols.ConstantColumn(60); // Label
                            cols.ConstantColumn(60); // Contract
                            cols.ConstantColumn(60); // Price
                            cols.ConstantColumn(50); // Brkg
                        });

                        // Header
                        table.Header(header =>
                        {
                            foreach (var h in headers)
                                header.Cell().Element(H).Text(h)
                                    .FontColor(Colors.White).SemiBold();
                        });

                        // Rows
                        foreach (var item in _data.Items)
                        {
                            table.Cell().Element(B).Text(item.PickupNumber ?? "");
                            table.Cell().Element(B).Text(item.Vendor ?? "");
                            table.Cell().Element(B).AlignRight().Text(item.Quantity.ToString());
                            table.Cell().Element(B).Text(item.Description ?? "");
                            table.Cell().Element(B).Text(item.STCountry ?? "");
                            table.Cell().Element(B).Text(item.Label ?? "");
                            table.Cell().Element(B).Text(item.Contract ?? "");
                            table.Cell().Element(B).AlignRight().Text($"{item.Price:F4}");
                            table.Cell().Element(B).AlignRight().Text($"{item.Brkg ?? ""}");
                        }

                        static IContainer H(IContainer c) =>
                            c.Background(Blue).Padding(3).BorderRight(1).BorderColor(Colors.White);

                        static IContainer B(IContainer c) =>
                            c.Padding(3).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2);
                    });
            });
        }
    }
}
