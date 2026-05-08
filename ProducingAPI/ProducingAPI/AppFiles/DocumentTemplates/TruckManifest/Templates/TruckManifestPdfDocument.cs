using ProducingAPI.AppFiles.DocumentTemplates.BillOfLading.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.TruckManifest.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ProducingAPI.AppFiles.DocumentTemplates.TruckManifest.Templates
{
    public class TruckManifestPdfDocument(TruckManifestTemplateDataDto data) : IDocument
    {
        private readonly TruckManifestTemplateDataDto _data = data;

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
                page.DefaultTextStyle(TextStyle.Default.FontSize(9).FontFamily("Arial"));

                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeBody);
            });
        }

        private void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                // -------- LEFT TITLE COLUMN --------
                row.RelativeItem(3).Column(col =>
                {
                    col.Item().Text("Truck Manifest")
                        .FontSize(18)
                        .Bold();

                    col.Item().PaddingTop(2).Text("Producing Inc.")
                        .FontSize(13)
                        .SemiBold();

                    col.Item().Text("10720 Caribbean Blvd. #400");
                    col.Item().Text("Cutler Bay , FL 33189");
                    col.Item().Text("(305) 401-6360 Fax (305) 242-2648");
                });

                // -------- RIGHT INFO BOX --------
                row.RelativeItem(2)
                    .Border(1)
                    .BorderColor(Blue)
                    .Padding(6)
                    .Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.RelativeColumn(1); // left col
                            cols.RelativeColumn(1); // right col
                        });

                        // --- ROW 1: Ship Date / Invoice No ---
                        table.Cell().Column(c =>
                        {
                            c.Item().Element(InfoCellLabel).Text("Ship Date");
                            c.Item().Element(InfoCellValue).Text(FormatDate(_data.ShipDate));
                        });
                        table.Cell().Column(c =>
                        {
                            c.Item().Element(InfoCellLabel).Text("Invoice No.");
                            c.Item().Element(InfoCellValue).Text(_data.InvoiceNumber);
                        });

                        // --- ROW 2: Recorder / Temp ---
                        table.Cell().Column(c =>
                        {
                            c.Item().Element(InfoCellLabel).Text("Recorder");
                            c.Item().Element(InfoCellValue).Text(_data.Recorder);
                        });
                        table.Cell().Column(c =>
                        {
                            c.Item().Element(InfoCellLabel).Text("Temp");
                            c.Item().Element(InfoCellValue).Text(_data.Temp);
                        });

                        // --- ROW 3: PO No / File No ---
                        table.Cell().Column(c =>
                        {
                            c.Item().Element(InfoCellLabel).Text("PO No.");
                            c.Item().Element(InfoCellValue).Text(_data.PoNumber);
                        });
                        table.Cell().Column(c =>
                        {
                            c.Item().Element(InfoCellLabel).Text("File No.");
                            c.Item().Element(InfoCellValue).Text(_data.FileNumber);
                        });
                    });
            });
        }

        private IContainer InfoCellLabel(IContainer c) =>
            c.Background(Blue)
             .PaddingVertical(3)
             .PaddingHorizontal(4)
             .DefaultTextStyle(s => s.FontColor(Colors.White).SemiBold());

        private IContainer InfoCellValue(IContainer c) =>
            c.BorderBottom(1)
             .BorderColor(Blue)
             .PaddingVertical(3)
             .PaddingHorizontal(4)
             .AlignLeft();

        private void ComposeBody(IContainer container)
        {
            container.Column(col =>
            {
                col.Spacing(8);

                // ===== BILL TO + SHIP TO =====
                col.Item().Row(row =>
                {
                    // BILL TO
                    row.RelativeItem().Element(Block =>
                        AddressBlock(Block, "Bill To", _data.BillTo));

                    row.ConstantItem(10);

                    // SHIP TO
                    row.RelativeItem().Element(Block =>
                        AddressBlock(Block, "Ship To", _data.ShipTo));
                });

                // ===== COMMENTS =====
                col.Item().Element(CommentsBlock);

                // ===== SUMMARY ROW (NO LABEL) =====
                col.Item().Element(CarrierSummaryRow);

                // ===== ITEMS TABLE =====
                col.Item().Element(ComposeItemsTable);

                // -------- BLANK FOOTER SECTION --------
                //col.Item().PaddingTop(12).Border(1).BorderColor(Blue).Column(c =>
                //{
                //    c.Item().Height(50); // intentionally blank
                //});
                col.Item().PaddingTop(10).Element(ComposeCarrierNotes);
            });
        }

        // =================== Address Block ===================

        private void AddressBlock(IContainer container, string title, AddressBlockDto dto)
        {
            container.Border(1).BorderColor(Blue).Padding(3).Column(col =>
            {
                col.Item().Background(Blue).Padding(3)
                    .Text(title).FontColor(Colors.White).Bold();

                col.Item().Text(dto.Name);
                if (!string.IsNullOrWhiteSpace(dto.Line1)) col.Item().Text(dto.Line1);
                if (!string.IsNullOrWhiteSpace(dto.Line2)) col.Item().Text(dto.Line2);
                if (!string.IsNullOrWhiteSpace(dto.CityStateZip)) col.Item().Text(dto.CityStateZip);
            });
        }

        // =================== Comments Block ===================

        private void CommentsBlock(IContainer container)
        {
            container.Border(1).BorderColor(Blue).Column(col =>
            {
                col.Item().Background(Blue).Padding(3)
                    .Text("Comments")
                    .FontColor(Colors.White).Bold();

                col.Item().Padding(6)
                    .MinHeight(40)              // more vertical space
                    .Text(_data.Comments ?? "");
            });
        }

        // =================== Summary Row ===================

        private void CarrierSummaryRow(IContainer container)
        {
            container.Border(1).BorderColor(Blue).Column(col =>
            {
                // HEADER ROW (blue)
                col.Item().Row(row =>
                {
                    HeaderSummaryCell(row, "Carrier");
                    HeaderSummaryCell(row, "Vehicle#");
                    HeaderSummaryCell(row, "Trailer#");
                    HeaderSummaryCell(row, "Frt Billing");
                    HeaderSummaryCell(row, "Frt Rate");
                    HeaderSummaryCell(row, "Arrival Date");
                    HeaderSummaryCell(row, "Pallets");
                    HeaderSummaryCell(row, "Wt");
                    HeaderSummaryCell(row, "Units");
                });

                // VALUE ROW (white)
                col.Item().Row(row =>
                {
                    SummaryCell(row, _data.Carrier);
                    SummaryCell(row, _data.VehicleNumber);
                    SummaryCell(row, _data.TrailerNumber);
                    SummaryCell(row, _data.FreightBilling);
                    SummaryCell(row, _data.FreightRate);
                    SummaryCell(row, FormatDate(_data.ArrivalDate));
                    SummaryCell(row, _data.PalletsSummary);
                    SummaryCell(row, _data.WeightSummary);
                    SummaryCell(row, _data.Units);
                });
            });
        }

        private void HeaderSummaryCell(RowDescriptor row, string label)
        {
            row.RelativeItem()
                .Background(Blue)
                .Padding(3)
                .Text(label)
                .FontColor(Colors.White)
                .Bold();
        }

        private void SummaryCell(RowDescriptor row, string value)
        {
            row.RelativeItem().Padding(3)
                .Text(value ?? "");
        }

        private void ComposeItemsTable(IContainer container)
        {
            container.Border(1).BorderColor(Blue).Padding(5).Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.ConstantColumn(58);   // Pickup#
                    cols.ConstantColumn(62);   // Wrhs Phone
                    cols.RelativeColumn(2);    // Address
                    cols.RelativeColumn(2);    // Vendor
                    cols.ConstantColumn(38);   // QTY
                    cols.RelativeColumn(2);    // Description (slightly narrower)
                    cols.ConstantColumn(45);   // Pallets
                    cols.ConstantColumn(45);   // Wt
                });

                // ===== HEADER =====
                table.Header(header =>
                {
                    header.Cell().Element(HeaderCell).AlignCenter().Text("Pickup#").FontColor(Colors.White).SemiBold();
                    header.Cell().Element(HeaderCell).AlignCenter().Text("Wrhs Phone").FontColor(Colors.White).SemiBold();
                    header.Cell().Element(HeaderCell).AlignCenter().Text("Address").FontColor(Colors.White).SemiBold();
                    header.Cell().Element(HeaderCell).AlignCenter().Text("Vendor").FontColor(Colors.White).SemiBold();
                    header.Cell().Element(HeaderCell).AlignCenter().Text("QTY").FontColor(Colors.White).SemiBold();
                    header.Cell().Element(HeaderCell).AlignCenter().Text("Description").FontColor(Colors.White).SemiBold();
                    header.Cell().Element(HeaderCell).AlignCenter().Text("Pallets").FontColor(Colors.White).SemiBold();
                    header.Cell().Element(HeaderCell).AlignCenter().Text("Wt").FontColor(Colors.White).SemiBold();
                });

                // ===== ROWS =====
                foreach (var item in _data.Items)
                {
                    table.Cell().Element(BodyCell).AlignCenter().Text(item.PickupNumber ?? "");
                    table.Cell().Element(BodyCell).AlignCenter().Text(item.WrhsPhone ?? "");
                    table.Cell().Element(BodyCell).AlignCenter().Text(item.Address ?? "");
                    table.Cell().Element(BodyCell).AlignCenter().Text(item.Vendor ?? "");
                    table.Cell().Element(BodyCell).AlignCenter().Text(item.Quantity.ToString("N0"));
                    table.Cell().Element(BodyCell).AlignCenter().Text(item.Description ?? "");
                    table.Cell().Element(BodyCell).AlignCenter().Text(item.Pallets.ToString("0.##"));
                    table.Cell().Element(BodyCell).AlignCenter().Text(item.Weight.ToString("N0"));
                }
            });
        }

        // ====== Common header/body cell helpers (like Shipper) ======

        private IContainer HeaderCell(IContainer c) =>
            c.Background(Blue)
             .PaddingVertical(3)
             .PaddingHorizontal(3)
             .BorderRight(0.5f)
             .BorderColor(Colors.White);

        private IContainer BodyCell(IContainer c) =>
            c.PaddingVertical(3)
             .PaddingHorizontal(3)
             .BorderBottom(0.5f)
             .BorderColor(Colors.Grey.Lighten2);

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

                // Signature block
                col.Item().PaddingTop(10).Column(section =>
                {
                    section.Item().Text("Carrier").Bold();

                    section.Item().Row(r =>
                    {
                        r.ConstantItem(45).Text("Name:").Bold();
                        r.RelativeItem(3)
                            .Text(_data.Carrier ?? "")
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
