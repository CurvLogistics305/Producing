using ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.Templates
{
    public class ShipperConfirmationPdfDocument(ShipperConfirmationTemplateDataDto data) : IDocument
    {
        private readonly ShipperConfirmationTemplateDataDto _data = data;

        private static readonly string Blue = "#0c3578";

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        // ---- Common cell helpers for items table ----

        private static IContainer ItemHeaderCell(IContainer c) =>
            c.Background(Blue)
             .PaddingVertical(3)
             .PaddingHorizontal(3)
             .BorderRight(0.5f)
             .BorderColor(Colors.White);

        private static IContainer ItemBodyCell(IContainer c) =>
            c.PaddingVertical(3)
             .PaddingHorizontal(3)
             .BorderBottom(0.5f)
             .BorderColor(Colors.Grey.Lighten2);

        // ---- Info grid cells (Ship Date / Invoice / etc.) ----

        private static IContainer InfoLabelCell(IContainer c) =>
            c.Background(Blue)
             .PaddingVertical(3)
             .PaddingHorizontal(4)
             .DefaultTextStyle(s => s.FontColor(Colors.White).SemiBold());

        private static IContainer InfoValueCell(IContainer c) =>
            c.BorderBottom(1)
             .BorderColor(Blue)
             .PaddingVertical(3)
             .PaddingHorizontal(4)
             .AlignLeft();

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

        // =========================================================
        // HEADER
        // =========================================================
        private void ComposeHeader(IContainer container)
        {
            container.Column(col =>
            {
                col.Item().Text("Shipper Confirmation")
                    .FontSize(16).Bold();

                col.Item().PaddingTop(6).Row(row =>
                {
                    row.RelativeItem(2).Row(left =>
                    {
                        left.RelativeItem().PaddingLeft(6).Column(c =>
                        {
                            c.Item().Text("Producing Inc.")
                                .FontSize(14)
                                .Bold();

                            c.Item().Text("10720 Caribbean Blvd. #400");
                            c.Item().Text("Cutler Bay , FL 33189");
                            c.Item().Text("(305) 401-6360 Fax (305) 242-2648");
                        });
                    });

                    row.RelativeItem(2)
                        .Border(1)
                        .BorderColor(Blue)
                        .Padding(6)
                        .Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                            });

                            table.Cell().Column(col =>
                            {
                                col.Item().Element(InfoLabelCell).Text("Ship Date");
                                col.Item().Element(InfoValueCell).Text(FormatDate(_data.ShipDate));
                            });

                            table.Cell().Column(col =>
                            {
                                col.Item().Element(InfoLabelCell).Text("Invoice No.");
                                col.Item().Element(InfoValueCell).Text(_data.InvoiceNumber ?? "");
                            });

                            table.Cell().Column(col =>
                            {
                                col.Item().Element(InfoLabelCell).Text("Arrival Date");
                                col.Item().Element(InfoValueCell).Text(FormatDate(_data.ArrivalDate));
                            });

                            table.Cell().Column(col =>
                            {
                                col.Item().Element(InfoLabelCell).Text("File No.");
                                col.Item().Element(InfoValueCell).Text(_data.FileNumber ?? "");
                            });

                            table.Cell().Column(col =>
                            {
                                col.Item().Element(InfoLabelCell).Text("Terms");
                                col.Item().Element(InfoValueCell).Text(!string.IsNullOrWhiteSpace(_data.Terms) ? $"PACA {_data.Terms}" : "");
                            });

                            table.Cell().Column(col =>
                            {
                                col.Item().Element(InfoLabelCell).Text("PO No.");
                                col.Item().Element(InfoValueCell).Text(_data.PoNumber ?? "");
                            });
                        });
                });
            });
        }

        // =========================================================
        // BODY
        // =========================================================
        private void ComposeBody(IContainer container)
        {
            container.Column(col =>
            {
                col.Spacing(8);

                col.Item().Element(ComposeVendorBillToSection);
                col.Item().Element(ComposeCommentsShipToSection);
                col.Item().Element(ComposeCarrierSection);
                col.Item().Element(ComposeItemsTable);
                col.Item().Element(ComposeTotalsRow);

                col.Item().PaddingTop(12).Border(1).BorderColor(Blue).Column(c =>
                {
                    c.Item().Height(50);
                });
            });
        }

        // ---------------- Vendor / Bill To ----------------
        private void ComposeVendorBillToSection(IContainer container)
        {
            container.Border(1).BorderColor(Blue).Column(col =>
            {
                col.Item().Row(row =>
                {
                    row.RelativeItem().Background(Blue).Padding(3)
                        .Text("Vendor").FontColor(Colors.White).Bold();
                    row.RelativeItem().Background(Blue).Padding(3)
                        .AlignLeft()
                        .Text("Bill To").FontColor(Colors.White).Bold();
                });

                col.Item().Row(row =>
                {
                    row.RelativeItem().Padding(4).Column(c =>
                    {
                        c.Item().Text(_data.VendorName ?? "").Bold();
                        if (!string.IsNullOrWhiteSpace(_data.VendorAddress))
                            c.Item().Text(_data.VendorAddress);
                    });

                    row.RelativeItem().Padding(4).Column(c =>
                    {
                        c.Item().Text(_data.BillToName ?? "").Bold();
                        if (!string.IsNullOrWhiteSpace(_data.BillToAddress))
                            c.Item().Text(_data.BillToAddress);
                    });
                });
            });
        }

        // ---------------- Comments / Ship To ----------------
        private void ComposeCommentsShipToSection(IContainer container)
        {
            container.Border(1).BorderColor(Blue).Column(col =>
            {
                col.Item().Row(row =>
                {
                    row.RelativeItem().Background(Blue).Padding(3)
                        .Text("Comments").FontColor(Colors.White).Bold();
                    row.RelativeItem().Background(Blue).Padding(3)
                        .Text("Ship To").FontColor(Colors.White).Bold();
                });

                col.Item().Row(row =>
                {
                    row.RelativeItem().MinHeight(60).Padding(4);

                    row.RelativeItem().MinHeight(60).Padding(4).Column(c =>
                    {
                        if (!string.IsNullOrWhiteSpace(_data.ShipToAddress))
                            c.Item().Text(_data.ShipToAddress);
                    });
                });
            });
        }

        // ---------------- Carrier section ----------------
        private void ComposeCarrierSection(IContainer container)
        {
            container.Border(1).BorderColor(Blue).Column(col =>
            {
                col.Item().Row(row =>
                {
                    row.RelativeItem().Background(Blue).Padding(3)
                        .AlignCenter().Text("Carrier").FontColor(Colors.White).Bold();
                    row.RelativeItem().Background(Blue).Padding(3)
                        .AlignCenter().Text("Vehicle#").FontColor(Colors.White).Bold();
                    row.RelativeItem().Background(Blue).Padding(3)
                        .AlignCenter().Text("Trailer#").FontColor(Colors.White).Bold();
                    row.RelativeItem().Background(Blue).Padding(3)
                        .AlignCenter().Text("Frt Billing").FontColor(Colors.White).Bold();
                    row.RelativeItem().Background(Blue).Padding(3)
                        .AlignCenter().Text("Time").FontColor(Colors.White).Bold();
                    row.RelativeItem().Background(Blue).Padding(3)
                        .AlignCenter().Text("Sales Person").FontColor(Colors.White).Bold();
                });

                col.Item().Row(row =>
                {
                    row.RelativeItem().Padding(3).AlignCenter().Text(_data.Carrier ?? "");
                    row.RelativeItem().Padding(3).AlignCenter().Text(_data.VehicleNumber ?? "");
                    row.RelativeItem().Padding(3).AlignCenter().Text(_data.TrailerNumber ?? "");
                    row.RelativeItem().Padding(3).AlignCenter().Text(_data.FreightBilling ?? "");
                    row.RelativeItem().Padding(3).AlignCenter().Text(_data.Time ?? "");
                    row.RelativeItem().Padding(3).AlignCenter().Text(_data.SalesPerson ?? "");
                });
            });
        }

        // ---------------- Items table ----------------
        private void ComposeItemsTable(IContainer container)
        {
            container.Border(1).BorderColor(Blue).Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(62);  // Pickup#
                    columns.ConstantColumn(35);  // QTY
                    columns.RelativeColumn();    // Description
                    columns.ConstantColumn(55);  // Label
                    columns.ConstantColumn(45);  // Prblm
                    columns.ConstantColumn(55);  // Contract
                    columns.ConstantColumn(68);  // Price
                    columns.ConstantColumn(40);  // Brkg
                    columns.ConstantColumn(72);  // Extension
                });

                table.Header(header =>
                {
                    header.Cell().Element(ItemHeaderCell).AlignCenter().Text("Pickup#").FontColor(Colors.White).SemiBold();
                    header.Cell().Element(ItemHeaderCell).AlignCenter().Text("QTY").FontColor(Colors.White).SemiBold();
                    header.Cell().Element(ItemHeaderCell).AlignCenter().Text("Description").FontColor(Colors.White).SemiBold();
                    header.Cell().Element(ItemHeaderCell).AlignCenter().Text("Label").FontColor(Colors.White).SemiBold();
                    header.Cell().Element(ItemHeaderCell).AlignCenter().Text("Prblm").FontColor(Colors.White).SemiBold();
                    header.Cell().Element(ItemHeaderCell).AlignCenter().Text("Contract").FontColor(Colors.White).SemiBold();
                    header.Cell().Element(ItemHeaderCell).AlignCenter().Text("Price").FontColor(Colors.White).SemiBold();
                    header.Cell().Element(ItemHeaderCell).AlignCenter().Text("Brkg").FontColor(Colors.White).SemiBold();
                    header.Cell().Element(ItemHeaderCell).AlignCenter().Text("Extension").FontColor(Colors.White).SemiBold();
                });

                foreach (var item in _data.Items)
                {
                    table.Cell().Element(ItemBodyCell).AlignCenter().Text(item.PickupNumber ?? "");
                    table.Cell().Element(ItemBodyCell).AlignCenter().Text(item.Quantity.ToString("N0"));
                    table.Cell().Element(ItemBodyCell).AlignCenter().Text(item.Description ?? "");
                    table.Cell().Element(ItemBodyCell).AlignCenter().Text(item.Label ?? "");
                    table.Cell().Element(ItemBodyCell).AlignCenter().Text(item.Problem ?? "");
                    table.Cell().Element(ItemBodyCell).AlignCenter().Text(item.Contract ?? "");

                    table.Cell().Element(ItemBodyCell).Row(r =>
                    {
                        r.ConstantItem(9).Text("$");
                        r.RelativeItem().AlignCenter().Text(
                            item.Price.ToString("N4", CultureInfo.InvariantCulture).TrimEnd('0').TrimEnd('.'));
                    });

                    table.Cell().Element(ItemBodyCell).Row(r =>
                    {
                        r.ConstantItem(9).Text(item.Brkg.HasValue && item.Brkg != 0 ? "$" : "");
                        r.RelativeItem().AlignCenter().Text(
                            item.Brkg.HasValue && item.Brkg != 0
                                ? item.Brkg.Value.ToString("N2", CultureInfo.InvariantCulture)
                                : "");
                    });

                    table.Cell().Element(ItemBodyCell).Row(r =>
                    {
                        r.ConstantItem(9).Text("$");
                        r.RelativeItem().AlignCenter().Text(
                            item.Extension.ToString("N2", CultureInfo.InvariantCulture));
                    });
                }
            });
        }

        // ---------------- Total row ----------------
        private void ComposeTotalsRow(IContainer container)
        {
            container.PaddingTop(4).Row(row =>
            {
                row.RelativeItem();

                row.ConstantItem(50)
                    .AlignRight()
                    .Text("Total")
                    .FontSize(11)
                    .Bold();

                row.ConstantItem(90)
                    .AlignRight()
                    .Text("$ " + _data.TotalAmount.ToString("N2", CultureInfo.InvariantCulture))
                    .FontSize(11)
                    .Bold();
            });
        }
    }
}
