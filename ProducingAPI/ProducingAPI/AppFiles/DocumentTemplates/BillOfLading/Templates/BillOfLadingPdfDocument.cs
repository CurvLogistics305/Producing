using ProducingAPI.AppFiles.DocumentTemplates.BillOfLading.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ProducingAPI.AppFiles.DocumentTemplates.BillOfLading.Templates
{

    public class BillOfLadingPdfDocument(BillOfLadingTemplateDataDto data) : IDocument
    {
        private readonly BillOfLadingTemplateDataDto _data = data;

        private static readonly string Blue = "#0c3578";
        private static readonly string Gray = "#F3F3F3";

        private static readonly string[] handler =
            ["QTY", "Description", "UOM", "ST/Cnty", "Label", "Pickup#", "Pallets", "Wt"];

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
                // LEFT – Company info
                row.RelativeItem(3).Column(col =>
                {
                    col.Item().Text("Bill of Lading")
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

                    void HeaderCell(string text) =>
                        table.Cell()
                            .Background(Blue)
                            .Padding(3)
                            .Text(text)
                            .FontColor(Colors.White)
                            .Bold();

                    void ValueCell(string text) =>
                        table.Cell()
                            .Padding(3)
                            .BorderBottom(1)
                            .BorderColor(Blue)
                            .Text(text ?? "-");

                    HeaderCell("Ship Date");
                    HeaderCell("Invoice No.");
                    ValueCell(FormatDate(_data.ShipDate));
                    ValueCell(_data.InvoiceNo);

                    HeaderCell("Arrival Date");
                    HeaderCell("Temp");
                    ValueCell(FormatDate(_data.ArrivalDate));
                    ValueCell(_data.Temp ?? "");

                    HeaderCell("Terms");
                    HeaderCell("PO No.");
                    ValueCell(_data.Terms ?? "Net 21");
                    ValueCell(_data.PoNo);
                });
            });
        }

        // ========================= BODY =========================

        private void ComposeBody(IContainer container)
        {
            container.PaddingVertical(10).Column(col =>
            {
                // -------- Bill To / Ship To --------
                col.Item().Row(row =>
                {
                    row.RelativeItem().Border(1).BorderColor(Blue).Padding(3).Column(c =>
                    {
                        c.Item().Background(Blue).Padding(3)
                            .Text("Bill To").FontColor(Colors.White).Bold();

                        c.Item().Text(_data.BillTo.Name ?? "");
                        c.Item().Text(_data.BillTo.Line1);
                        if (!string.IsNullOrWhiteSpace(_data.BillTo.Line2))
                            c.Item().Text(_data.BillTo.Line2);
                        c.Item().Text(_data.BillTo.CityStateZip);
                        if (!string.IsNullOrWhiteSpace(_data.BillTo.Phone))
                            c.Item().Text($"Tel: {_data.BillTo.Phone}");
                    });

                    row.ConstantItem(10);

                    row.RelativeItem().Border(1).BorderColor(Blue).Padding(3).Column(c =>
                    {
                        c.Item().Background(Blue).Padding(3)
                            .Text("Ship To").FontColor(Colors.White).Bold();

                        c.Item().Text(_data.ShipTo.Name ?? "");
                        c.Item().Text(_data.ShipTo.Line1);
                        if (!string.IsNullOrWhiteSpace(_data.ShipTo.Line2))
                            c.Item().Text(_data.ShipTo.Line2);
                        c.Item().Text(_data.ShipTo.CityStateZip);
                        if (!string.IsNullOrWhiteSpace(_data.ShipTo.Phone))
                            c.Item().Text($"Tel: {_data.ShipTo.Phone}");
                    });
                });

                // -------- Comments --------
                col.Item().PaddingTop(6).Border(1).BorderColor(Blue).Column(c =>
                {
                    c.Item().Background(Blue).Padding(3)
                        .Text("Comments").FontColor(Colors.White).Bold();
                    c.Item().Padding(5).Text(_data.Comments ?? "");
                });

                // -------- Carrier Details (FIXED TABLE) --------
                col.Item().PaddingTop(6).Border(1).BorderColor(Blue).Column(c =>
                {
                    //c.Item().Background(Blue).Padding(3)
                    //    .Text("Carrier Details").FontColor(Colors.White).Bold();

                    c.Item().Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.RelativeColumn(); // Carrier
                            cols.RelativeColumn(); // Vehicle#
                            cols.RelativeColumn(); // Trailer#
                            cols.RelativeColumn(); // Frt Billing
                            // cols.RelativeColumn(); // Frt Rate — hidden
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
                        // Header("Frt Rate"); // hidden
                        Header("Time");
                        Header("Sales Person");

                        Value(_data.CarrierName);
                        Value(_data.VehicleNo);
                        Value(_data.TrailerNo);
                        Value(_data.FreightBilling);
                        // Value(_data.FreightRate); // hidden
                        Value(_data.Time);
                        Value(_data.SalesPerson);
                    });
                });

                // -------- Items Table (UNCHANGED – already correct) --------
                col.Item().PaddingTop(6).Border(1).BorderColor(Blue)
                    .Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(40);
                            columns.RelativeColumn(3);
                            columns.ConstantColumn(60);
                            columns.ConstantColumn(60);
                            columns.ConstantColumn(60);
                            columns.ConstantColumn(60);
                            columns.ConstantColumn(50);
                            columns.ConstantColumn(60);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellHeader).AlignCenter().Text("QTY").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(CellHeader).Text("Description").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(CellHeader).AlignCenter().Text("UOM").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(CellHeader).AlignCenter().Text("ST/Cnty").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(CellHeader).AlignCenter().Text("Label").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(CellHeader).AlignCenter().Text("Pickup#").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(CellHeader).AlignRight().Text("Pallets").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(CellHeader).AlignRight().Text("Wt").FontColor(Colors.White).SemiBold();
                        });

                        foreach (var item in _data.Items)
                        {
                            table.Cell().Element(CellBody).AlignCenter().Text(item.Qty.ToString("N0"));
                            table.Cell().Element(CellBody).Text(item.Description ?? "");
                            table.Cell().Element(CellBody).AlignCenter().Text(item.Uom ?? "");
                            table.Cell().Element(CellBody).AlignCenter().Text(item.STCountry ?? "");
                            table.Cell().Element(CellBody).AlignCenter().Text(item.Label ?? "");
                            table.Cell().Element(CellBody).AlignCenter().Text(item.PickupNumber ?? "");
                            table.Cell().Element(CellBody).AlignRight().Text(item.Pallets.ToString("N0"));
                            table.Cell().Element(CellBody).AlignRight().Text($"{item.Weight:N0}");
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

                col.Item().PaddingTop(10).Element(ComposeCarrierNotes);
            });
        }

        // ========================= FOOTER =========================

        private void ComposeCarrierNotes(IContainer container)
        {
            container.Border(1).BorderColor(Colors.Grey.Medium).Padding(6).Column(col =>
            {
                col.Item().Text(
                    "Carrier is agent certifies that the TRU equipment furnished for loading this shipment is in compliance with California TRU regulations."
                );

                col.Item().PaddingTop(3).Text("1. Where used in this Bill of Lading, the term Carrier means the person, firm, or corporation operating the motor vehicle and in possession of the property under this contract, and the execution of this contract by the Carrier shall bind jointly, and severally the said person, firm or corporation owning or operating the motor vehicle. The Carrier assumes full responsibility for any and all loss, damage or delay to the property while in its possession and until delivery to the Consignee except when the loss, damage, or delay is caused by an act of God, act of public enemy or by an act of omission on the shipper or consignee.");

                col.Item().PaddingTop(3).Text("2. The Carrier agrees to transport the property under the protective service at the temperature specified between the origin and destination shown herein and deliver same to the consignee in good condition at the delivery time specified, if any. In the event the Carrier fails to transport and deliver the property, then Carrier agrees to pay the owner of the property in invoice value of said product at origin resulting from such failure.");

                col.Item().PaddingTop(3).Text("3. It is further agreed that the Carrier represents that the delivery can be performed without violating any local, state, or federal traffic or safety laws and regulations, and it has complied and will comply with all laws and regulations of local, state, and federal authorities which could affect this transportation or agreement.");

                col.Item().PaddingTop(3).Text("4. The Carrier warrants and represents to shipper and consignee, or other owner of the shipment, that the motor vehicle described in this contract is covered by a valid effective insurance policy, in at least the amounts prescribed by the federal government. It is further represented that this shipment is covered by a presently effective cargo insurance policy in at least the amount of $25,000 and that additional coverage will be obtained to cover the actual value of said shipment.");

                col.Item().PaddingTop(3).Text("5. All parties acknowledge that the Truck Broker, for compensation received from the shipper, has acted as the Carrier’s agent. It is acknowledged that the shipper or consignee has relied on the Truck Broker in securing adequate and satisfactory transportation services, and that the Truck Broker agrees to indemnify and hold harmless the shipper or consignee or other owner of the property transported from any loss due to the Carrier’s negligence, act of omission, or any failure to fully perform and comply with the terms of this agreement.");

                // Signature and certification section
                col.Item().PaddingTop(10).Column(section =>
                {
                    section.Item().Text("Carrier").Bold();

                    section.Item().Row(r =>
                    {
                        r.ConstantItem(45).Text("Name:").Bold();
                        r.RelativeItem(3).Text(_data.CarrierName ?? "")
                            .Underline()
                            .FontSize(10);

                        r.ConstantItem(60).Text("Truck Lic:").Bold();
                        r.RelativeItem(2).Text("______________");

                        r.ConstantItem(65).Text("Trailer Lic:").Bold();
                        r.RelativeItem(2).Text("______________");
                    });

                    section.Item()
                        .Element(e => e.PaddingLeft(45))
                        .Text("(Print Name)")
                        .FontSize(9);

                    section.Item().PaddingTop(6).Text("Drivers").Bold();

                    section.Item().Row(r =>
                    {
                        r.ConstantItem(65).Text("Signature:").Bold();
                        r.RelativeItem(3).Text("__________________________");

                        r.ConstantItem(35).Text("Date:").Bold();
                        r.RelativeItem(1.5f).Text("______________");

                        r.ConstantItem(55).Text("Time Out:").Bold();
                        r.RelativeItem(1.5f).Text("______________");
                    });

                    section.Item()
                        .Element(e => e.PaddingTop(2).PaddingLeft(65))
                        .Text("Received above in good shipping condition and verified count.")
                        .Italic()
                        .FontSize(8);
                });
            });
        }
    }
}
