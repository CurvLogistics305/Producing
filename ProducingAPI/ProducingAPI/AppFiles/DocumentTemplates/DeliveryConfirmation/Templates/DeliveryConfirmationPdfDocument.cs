using ProducingAPI.AppFiles.DocumentTemplates.DeliveryConfirmation.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ProducingAPI.AppFiles.DocumentTemplates.DeliveryConfirmation.Templates
{
    public class DeliveryConfirmationPdfDocument(DeliveryConfirmationTemplateDataDto data) : IDocument
    {
        private readonly DeliveryConfirmationTemplateDataDto _data = data;

        private static readonly string Blue = "#0c3578";

        private static readonly string[] Headers =
        [
            "Pickup#",
        "Vendor",
        "Qty",
        "Description",
        "ST/Cnty",
        "Contract",
        "FOB Price",
        "Brkg",
        "Frt Rate",
        "Del Price"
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
                page.DefaultTextStyle(TextStyle.Default.FontSize(9).FontFamily("Arial"));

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
                row.RelativeItem(3).Column(left =>
                {
                    left.Item().Text("FOB Good Delivery Confirmation")
                        .FontSize(16).Bold();

                    left.Item().PaddingTop(2).Text("Producing Inc.")
                        .FontSize(13).SemiBold();

                    left.Item().Text("10720 Caribbean Blvd. #400");
                    left.Item().Text("Cutler Bay , FL 33189");
                    left.Item().Text("(305) 401-6360 Fax (305) 242-2648");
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
                            .Text(t ?? "Needs Source");

                    H("Ship Date");
                    H("Invoice No.");
                    V(FormatDate(_data.ShipDate));
                    V(_data.InvoiceNo);

                    H("Arrival Date");
                    H("File No.");
                    V(FormatDate(_data.ArrivalDate));
                    V(_data.FileNo);

                    H("Terms");
                    H("PO No.");
                    V(_data.Terms);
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
                col.Item().PaddingTop(6).Border(1).BorderColor(Blue).Column(c =>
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
                                .AlignCenter().Text(t).FontColor(Colors.White).Bold();

                        void Value(string t) =>
                            table.Cell().Padding(3)
                                .AlignCenter().Text(t ?? "");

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
                        Value(_data.FreightRate);
                        Value(_data.Time);
                        Value(_data.SalesPerson);
                    });

                // -------- ITEMS TABLE (UNCHANGED) --------
                col.Item().PaddingTop(8).Border(1).BorderColor(Blue)
                    .Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(55);   // Pickup#
                            columns.RelativeColumn(2.5f); // Vendor (wider)
                            columns.ConstantColumn(35);   // Qty
                            columns.RelativeColumn(3.5f); // Description (wider)
                            columns.RelativeColumn(1.5f); // ST/Cnty (wider)
                            columns.ConstantColumn(55);   // Contract
                            columns.ConstantColumn(62);   // FOB Price (4 decimals)
                            columns.ConstantColumn(55);   // Brkg (2 decimals)
                            columns.ConstantColumn(55);   // Frt Rate (2 decimals)
                            columns.ConstantColumn(55);   // Del Price (2 decimals)
                        });

                        table.Header(header =>
                        {
                            foreach (var h in Headers)
                                header.Cell().Element(CellHeader)
                                    .AlignCenter().Text(h).FontColor(Colors.White).SemiBold();
                        });

                        foreach (var item in _data.Items)
                        {
                            var fobNum  = item.FOBPrice.ToString("N4", System.Globalization.CultureInfo.InvariantCulture)
                                              .TrimEnd('0').TrimEnd('.');
                            var brkgNum = item.Brkg?.ToString("N2", System.Globalization.CultureInfo.InvariantCulture);
                            var frtNum  = item.FreightRate?.ToString("N2", System.Globalization.CultureInfo.InvariantCulture);
                            var delNum  = item.DelPrice?.ToString("N2", System.Globalization.CultureInfo.InvariantCulture);

                            table.Cell().Element(CellBody).AlignCenter().Text(item.PickupNumber);
                            table.Cell().Element(CellBody).AlignCenter().Text(item.Vendor);
                            table.Cell().Element(CellBody).AlignCenter().Text(item.Quantity.ToString("N0"));
                            table.Cell().Element(CellBody).AlignCenter().Text(item.Description);
                            table.Cell().Element(CellBody).AlignCenter().Text(item.STCountry);
                            table.Cell().Element(CellBody).AlignCenter().Text(item.Contract);
                            MoneyCell(fobNum);
                            MoneyCell(brkgNum);
                            MoneyCell(frtNum);
                            MoneyCell(delNum);
                        }

                        void MoneyCell(string? numPart)
                        {
                            var cell = table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3);
                            if (string.IsNullOrEmpty(numPart)) { cell.Text(""); return; }
                            cell.Row(r =>
                            {
                                r.ConstantItem(9).Text("$");
                                r.RelativeItem().AlignCenter().Text(numPart);
                            });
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

    public class DeliveryConfirmationPdfDocumentOLD(DeliveryConfirmationTemplateDataDto data) : IDocument
    {
        private readonly DeliveryConfirmationTemplateDataDto _data = data;

        private static readonly string Blue = "#0c3578";

        private static readonly string[] Headers =
        [
            "Pickup#",
            "Vendor",
            "Qty",
            "Description",
            "ST/Cnty",
            "Contract",
            "FOB Price",
            "Brkg",
            "Frt Rate",
            "Del Price"
        ];

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(25);
                page.DefaultTextStyle(TextStyle.Default.FontSize(9).FontFamily("Arial"));

                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeBody);
            });
        }

        private void ComposeHeader(IContainer container)
        {
            container.Column(col =>
            {
                // Title Row
                col.Item().Row(row =>
                {
                    // Left: Title + Company Info
                    row.RelativeItem(3).Column(left =>
                    {
                        left.Item().Text("FOB Good Delivery Confirmation")
                            .FontSize(16)
                            .Bold()
                            .FontColor(Colors.Black);

                        left.Item().PaddingTop(2).Text("Producing Inc.")
                            .FontSize(13)
                            .SemiBold();

                        left.Item().Text("10720 Caribbean Blvd. #400");
                        left.Item().Text("Cutler Bay , FL 33189");
                        left.Item().Text("(305) 401-6360 Fax (305) 242-2648");
                    });

                    // Right: Info box
                    row.RelativeItem(2).Border(1)
                        .BorderColor(Blue)
                        .Padding(4)
                        .Column(right =>
                        {
                            InfoRow(right, "Ship Date", _data.ShipDate);
                            InfoRow(right, "Invoice No.", _data.InvoiceNo);
                            InfoRow(right, "Arrival Date", string.IsNullOrWhiteSpace(_data.ArrivalDate) ? "Needs Source" : _data.ArrivalDate);
                            InfoRow(right, "File No.", string.IsNullOrWhiteSpace(_data.FileNo) ? "Needs Source" : _data.FileNo);
                            InfoRow(right, "Terms", string.IsNullOrWhiteSpace(_data.Terms) ? "Needs Source" : _data.Terms);
                            InfoRow(right, "PO No.", _data.PoNumber);
                        });
                });
            });
        }

        private static void InfoRow(ColumnDescriptor col, string label, string value)
        {
            col.Item().Row(r =>
            {
                r.RelativeItem(1)
                    .Background(Blue)
                    .Padding(2)
                    .Text(label)
                    .FontColor(Colors.White)
                    .Bold();

                r.RelativeItem(1.2f)
                    .AlignRight()
                    .Padding(2)
                    .BorderLeft(1)
                    .Text(value)
                    .FontColor(Colors.Black);
            });
        }

        private void ComposeBody(IContainer container)
        {
            container.PaddingVertical(10).Column(col =>
            {
                // Bill To / Ship To
                col.Item().Row(row =>
                {
                    row.RelativeItem().Border(1).BorderColor(Blue).Padding(4).Column(c =>
                    {
                        c.Item().Background(Blue).Padding(3)
                            .Text("Bill To").FontColor(Colors.White).Bold();

                        c.Item().Text(_data.BillToName ?? string.Empty);
                        c.Item().Text(_data.BillToAddress ?? string.Empty);
                    });

                    row.ConstantItem(10);

                    row.RelativeItem().Border(1).BorderColor(Blue).Padding(4).Column(c =>
                    {
                        c.Item().Background(Blue).Padding(3)
                            .Text("Ship To").FontColor(Colors.White).Bold();

                        c.Item().Text(_data.ShipToName ?? string.Empty);
                        c.Item().Text(_data.ShipToAddress ?? string.Empty);
                    });
                });

                // Comments
                col.Item().PaddingTop(6).Border(1).BorderColor(Blue).Column(c =>
                {
                    c.Item().Background(Blue).Padding(3)
                        .Text("Comments").FontColor(Colors.White).Bold();
                    c.Item().Padding(5).Text(_data.Comments ?? "");
                });

                // Carrier Details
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

                // Items table
                col.Item().PaddingTop(8).Border(1).BorderColor(Blue)
                    .Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(60);  // Pickup#
                            columns.RelativeColumn(2);   // Vendor
                            columns.ConstantColumn(40);  // Qty
                            columns.RelativeColumn(3);   // Description
                            columns.ConstantColumn(60);  // ST/Cnty
                            columns.ConstantColumn(60);  // Contract
                            columns.ConstantColumn(60);  // FOB Price
                            columns.ConstantColumn(50);  // Brkg
                            columns.ConstantColumn(60);  // Frt Rate
                            columns.ConstantColumn(60);  // Del Price
                        });

                        // Header
                        table.Header(header =>
                        {
                            foreach (var h in Headers)
                            {
                                header.Cell().Element(CellHeader)
                                    .Text(h)
                                    .FontColor(Colors.White)
                                    .SemiBold();
                            }
                        });

                        // Body
                        foreach (var item in _data.Items)
                        {
                            table.Cell().Element(CellBody).Text(item.PickupNumber);
                            table.Cell().Element(CellBody).Text(item.Vendor);
                            table.Cell().Element(CellBody).AlignRight().Text(item.Quantity.ToString("N0"));
                            table.Cell().Element(CellBody).Text(item.Description);
                            table.Cell().Element(CellBody).Text(item.STCountry);
                            table.Cell().Element(CellBody).Text(item.Contract);
                            table.Cell().Element(CellBody).AlignRight().Text(item.FOBPrice.ToString("N4"));
                            table.Cell().Element(CellBody).AlignRight().Text(item.Brkg?.ToString("N4") ?? "");
                            table.Cell().Element(CellBody).AlignRight().Text(item.FreightRate?.ToString("N4") ?? "");
                            table.Cell().Element(CellBody).AlignRight().Text(item.DelPrice?.ToString("N4") ?? "");
                        }

                        static IContainer CellHeader(IContainer c) =>
                            c.Background(Blue)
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

                // Printed date bottom-right
                col.Item().PaddingTop(8).AlignRight().Text($"Printed: {_data.PrintedDate}")
                    .FontSize(9);
            });
        }
    }
}