using ProducingAPI.AppFiles.DocumentTemplates.Passing.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace ProducingAPI.AppFiles.DocumentTemplates.Passing.Templates
{
    public class PassingPdfDocument(PassingTemplateDataDto data) : IDocument
    {
        private readonly PassingTemplateDataDto _data = data;

        private static readonly string Blue = "#0c3578";

        private static readonly string[] Handler =
            ["Ref#", "Qty", "Description", "ST/Cnty", "Label", "Contract", "Price", "Extension"];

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
                    col.Item().Text("Passing")
                        .FontSize(16).Bold();

                    col.Item().PaddingTop(2).Text("Producing Inc.")
                        .FontSize(13).SemiBold();

                    col.Item().Text("10720 Caribbean Blvd. #400");
                    col.Item().Text("Cutler Bay , FL 33189");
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

                    void H(string t) =>
                        table.Cell().Background(Blue).Padding(3)
                            .Text(t).FontColor(Colors.White).Bold();

                    void V(string t) =>
                        table.Cell().Padding(3)
                            .BorderBottom(1)
                            .BorderColor(Blue)
                            .Text(t ?? "-");

                    H("Ship Date");
                    H("Invoice No.");
                    V(FormatDate(_data.ShipDate));
                    V(_data.InvoiceNumber);

                    H("Arrival Date");
                    H("File No.");
                    V(FormatDate(_data.ArrivalDate));
                    V(_data.FileNumber);

                    H("Terms");
                    H("PO No.");
                    V(_data.Terms ?? "Net 21");
                    V(_data.PoNumber);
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
                            // cols.RelativeColumn(); // Frt Rate — hidden from document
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
                        // Header("Frt Rate"); // hidden from document
                        Header("Time");
                        Header("Sales Person");

                        Value(_data.Carrier);
                        Value(_data.VehicleNumber);
                        Value(_data.TrailerNumber);
                        Value(_data.FreightBilling);
                        // Value(_data.FreightRate); // hidden from document
                        Value(_data.Time);
                        Value(_data.SalesPerson);
                    });

                // -------- ITEMS TABLE --------
                col.Item().PaddingTop(8).Border(1).BorderColor(Blue)
                    .Table(table =>
                    {
                        // A4 content ≈ 545pt. Constants = 415pt → Description gets ~130pt
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(48);   // Ref#
                            columns.ConstantColumn(38);   // Qty
                            columns.RelativeColumn();     // Description — flexible
                            columns.ConstantColumn(63);   // ST/Cnty (fits "United States")
                            columns.ConstantColumn(53);   // Label
                            columns.ConstantColumn(63);   // Contract
                            columns.ConstantColumn(78);   // Price
                            columns.ConstantColumn(82);   // Extension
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
                                "$" + item.UnitPrice.ToString("N4", CultureInfo.InvariantCulture)
                                    .TrimEnd('0').TrimEnd('.'));

                            table.Cell().Element(CellBody).AlignCenter().Text(
                                "$" + item.Extension.ToString("N4", CultureInfo.InvariantCulture)
                                    .TrimEnd('0').TrimEnd('.'));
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

                // -------- BLANK FOOTER SECTION --------
                col.Item().PaddingTop(12).Border(1).BorderColor(Blue).Column(c =>
                {
                    c.Item().Background(Blue).Padding(3)
                        .Text("Confirmation").FontColor(Colors.White).Bold();

                    c.Item().Height(50); // intentionally blank
                });
            });
        }
    }
    public class PassingPdfDocumentOLD(PassingTemplateDataDto data) : IDocument
    {
        private readonly PassingTemplateDataDto _data = data;

        private static readonly string[] handler =
            ["Ref#", "Qty", "Description", "ST/Cnty", "Label", "Contract", "Price", "Extension"];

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
                // Left: Company Info
                row.RelativeItem(3).Column(col =>
                {
                    col.Item().Text("Passing")
                        .FontSize(16)
                        .Bold();

                    col.Item().PaddingTop(2).Text("Producing Inc.")
                        .FontSize(13)
                        .SemiBold();

                    col.Item().Text("10720 Caribbean Blvd. #400");
                    col.Item().Text("Cutler Bay , FL 33189");
                    col.Item().Text("(305) 401-6360 Fax (305) 242-2648");
                });

                // Right: Info box
                row.RelativeItem(2).Border(1)
                    .BorderColor(Colors.Blue.Medium)
                    .Padding(4)
                    .Column(col =>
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

                // Comments
                col.Item().PaddingTop(8).Border(1).BorderColor(Colors.Blue.Medium).Column(c =>
                {
                    c.Item().Background(Colors.Blue.Medium).Padding(3)
                        .Text("Comments").FontColor(Colors.White).Bold();
                    c.Item().Padding(5).Text(_data.Comments ?? "");
                });

                // Carrier Details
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

                // Items table
                col.Item().PaddingTop(8).Border(1).BorderColor(Colors.Blue.Medium)
                    .Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(45);
                            columns.ConstantColumn(45);
                            columns.RelativeColumn(3);
                            columns.ConstantColumn(60);
                            columns.ConstantColumn(60);
                            columns.ConstantColumn(60);
                            columns.ConstantColumn(60);
                            columns.ConstantColumn(70);
                        });

                        table.Header(header =>
                        {
                            foreach (var h in handler)
                                header.Cell().Element(CellHeader).Text(h).FontColor(Colors.White).SemiBold();
                        });

                        foreach (var item in _data.Items)
                        {
                            table.Cell().Element(CellBody).Text(item.RefNumber);
                            table.Cell().Element(CellBody).AlignRight().Text(item.Quantity.ToString("N0"));
                            table.Cell().Element(CellBody).Text(item.Description);
                            table.Cell().Element(CellBody).Text(item.STCountry);
                            table.Cell().Element(CellBody).Text(item.Label);
                            table.Cell().Element(CellBody).Text(item.Contract);
                            table.Cell().Element(CellBody).AlignRight().Text(item.UnitPrice.ToString("N4"));
                            table.Cell().Element(CellBody).AlignRight().Text(item.Extension.ToString("N2"));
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
            });
        }
    }
}
