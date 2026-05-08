using ProducingAPI.AppFiles.DocumentTemplates.FileJacket.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace ProducingAPI.AppFiles.DocumentTemplates.FileJacket.Templates
{
    public class FileJacketPdfDocument(FileJacketTemplateDataDto data) : IDocument
    {
        private readonly FileJacketTemplateDataDto _data = data;
        private static readonly string BorderGray = "#BFBFBF";
        private static readonly string HeaderGray = "#E6E6E6";

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(25);
                page.DefaultTextStyle(TextStyle.Default.FontSize(9).FontFamily("Arial"));

                page.Header().Element(c => ComposeHeader(c));
                page.Content().Element(c => ComposeBody(c));
                page.Footer().Element(c => ComposeFooter(c));
            });
        }

        #region Shared helpers

        private IContainer CellHeader(IContainer c) =>
            c.Background(HeaderGray)
             .Border(1)
             .BorderColor(BorderGray)
             .PaddingVertical(3)
             .PaddingHorizontal(3);

        private IContainer CellBody(IContainer c) =>
            c.PaddingVertical(3)
             .PaddingHorizontal(3)
             .BorderBottom(0.5f)
             .BorderColor(BorderGray);

        /// <summary>
        /// Renders a monetary cell with left-aligned "$" and right-aligned number.
        /// Applies CellBody styling automatically.
        /// </summary>
        private void MoneyBodyCell(IContainer c, string? val, bool semiBold = false)
        {
            if (string.IsNullOrWhiteSpace(val))
            {
                CellBody(c).Text("");
                return;
            }
            CellBody(c).Row(r =>
            {
                r.ConstantItem(7).AlignBottom().Text("$").FontSize(7.5f).FontColor(Colors.Grey.Darken1);
                r.RelativeItem().AlignRight().Text(val);
            });
        }

        /// <summary>
        /// Renders a standalone monetary cell (for TotalsSection) with "$" left + number right.
        /// </summary>
        private static void MoneyCell(IContainer c, string? val)
        {
            if (string.IsNullOrWhiteSpace(val)) { c.Text(""); return; }
            c.Row(r =>
            {
                r.ConstantItem(8).AlignBottom().Text("$").FontSize(7.5f).FontColor(Colors.Grey.Darken1);
                r.RelativeItem().AlignRight().Text(val);
            });
        }

        private static decimal Parse(string? v) =>
            decimal.TryParse((v ?? "").Replace(",", ""), NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? d : 0;

        private static string Fmt(decimal v) => v.ToString("#,##0.00", CultureInfo.InvariantCulture);

        #endregion

        #region Header

        private void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem(2).Column(col =>
                {
                    col.Item().Text("File Jacket")
                        .FontSize(18)
                        .Bold();
                });

                row.RelativeItem(2)
                    .Border(1)
                    .BorderColor(BorderGray)
                    .Padding(6)
                    .Column(col =>
                    {
                        HeaderRow(col, "Invoice No.", _data.InvoiceNumber);
                        HeaderRow(col, "File No.", _data.FileNumber);
                        HeaderRow(col, "Work Order/Adj Date", _data.WorkOrderAdjDate);
                    });
            });
        }

        private static void HeaderRow(ColumnDescriptor col, string label, string? value)
        {
            col.Item().Row(r =>
            {
                r.RelativeItem(1).Text(label).SemiBold();
                r.RelativeItem(1).AlignRight().Text(value ?? string.Empty);
            });
        }

        #endregion

        #region Body

        private void ComposeBody(IContainer container)
        {
            container.Column(col =>
            {
                col.Spacing(10);

                col.Item().Element(c => SoldToShipToSection(c));
                col.Item().Element(c => TransportationSection(c));
                col.Item().Element(c => ItemsTableSection(c));
                col.Item().Element(c => TotalsSection(c));
            });
        }

        // ---- SOLD TO / SHIP TO ----

        private void SoldToShipToSection(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem()
                    .Border(1)
                    .BorderColor(BorderGray)
                    .Padding(6)
                    .Column(c =>
                    {
                        c.Item().Text("Sold To").Bold();
                        c.Item().Text(_data.SoldToName);
                        c.Item().Text(_data.SoldToAddress);
                    });

                row.ConstantItem(12);

                row.RelativeItem()
                    .Border(1)
                    .BorderColor(BorderGray)
                    .Padding(6)
                    .Column(c =>
                    {
                        c.Item().Text("Ship To").Bold();
                        c.Item().Text(_data.ShipToName);
                        c.Item().Text(_data.ShipToAddress);
                    });
            });
        }

        // ---- TRANSPORTATION ----

        private void TransportationSection(IContainer container)
        {
            IContainer Cell(IContainer c) =>
                c.Border(1)
                 .BorderColor(BorderGray)
                 .PaddingVertical(4)
                 .PaddingHorizontal(6);

            container.Column(col =>
            {
                col.Item().Element(c =>
                {
                    c.Table(top =>
                    {
                        top.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.3f);
                            columns.RelativeColumn(1.3f);
                            columns.ConstantColumn(60);
                            columns.ConstantColumn(70);
                            columns.RelativeColumn(1.6f);
                            columns.ConstantColumn(85);
                        });

                        top.Cell().Element(x => Cell(x)).Text("Transportation Carrier").SemiBold();
                        top.Cell().Element(x => Cell(x)).Text("Freight Billing").SemiBold();
                        top.Cell().Element(x => Cell(x)).AlignCenter().Text("Freight Rate").SemiBold();
                        top.Cell().Element(x => Cell(x)).AlignCenter().Text("Freight Type").SemiBold();
                        top.Cell().Element(x => Cell(x)).Text("Ship Via").SemiBold();
                        top.Cell().Element(x => Cell(x)).Text("PO Number").SemiBold();

                        top.Cell().Element(x => Cell(x)).Text(_data.TransportationCarrier);
                        top.Cell().Element(x => Cell(x)).Text(_data.FreightBilling);
                        top.Cell().Element(x => Cell(x)).Text(_data.FreightRate);
                        top.Cell().Element(x => Cell(x)).Text(_data.FreightType);
                        top.Cell().Element(x => Cell(x)).Text(_data.ShipVia);
                        top.Cell().Element(x => Cell(x)).Text(_data.PoNumber);
                    });
                });

                col.Item().Element(c =>
                {
                    c.Table(bottom =>
                    {
                        bottom.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.3f);
                            columns.RelativeColumn(1.3f);
                            columns.ConstantColumn(60);
                            columns.ConstantColumn(70);
                            columns.RelativeColumn(1.6f);
                            columns.ConstantColumn(85);
                            columns.ConstantColumn(70);
                        });

                        bottom.Cell().Element(x => Cell(x)).Text("Vehicle ID#").SemiBold();
                        bottom.Cell().Element(x => Cell(x)).Text("Ship Date").SemiBold();
                        bottom.Cell().Element(x => Cell(x)).Text("Time Out").SemiBold();
                        bottom.Cell().Element(x => Cell(x)).Text("Freight Method").SemiBold();
                        bottom.Cell().Element(x => Cell(x)).Text("Freight Terms").SemiBold();
                        bottom.Cell().Element(x => Cell(x)).Text("Salesperson").SemiBold();
                        bottom.Cell().Element(x => Cell(x)).Text("Terms").SemiBold();

                        bottom.Cell().Element(x => Cell(x)).Text(_data.VehicleId);
                        bottom.Cell().Element(x => Cell(x)).Text(_data.ShipDate);
                        bottom.Cell().Element(x => Cell(x)).Text(_data.TimeOut);
                        bottom.Cell().Element(x => Cell(x)).Text(_data.FreightMethod);
                        bottom.Cell().Element(x => Cell(x)).Text(_data.FreightTerms);
                        bottom.Cell().Element(x => Cell(x)).Text(_data.SalesPerson);
                        bottom.Cell().Element(x => Cell(x)).Text(_data.Terms);
                    });
                });
            });
        }

        // ---- ITEMS TABLE ----

        private void ItemsTableSection(IContainer container)
        {
            container.Element(c =>
            {
                c.Border(1)
                 .BorderColor(BorderGray)
                 .Padding(4)
                 .Column(col =>
                 {
                     foreach (var group in _data.VendorGroups)
                     {
                         // Vendor header
                         col.Item().PaddingVertical(4).Text(group.VendorName).Bold();

                         if (!string.IsNullOrWhiteSpace(group.VendorAddress))
                             col.Item().Text(group.VendorAddress).FontSize(8);

                         col.Item().PaddingBottom(4);

                         // Table per vendor
                         col.Item().Table(table =>
                         {
                             // ── Column widths ──────────────────────────────────────────────
                             // Reduced fixed cols to give Description (~80 pt on A4-25pt margin)
                             table.ColumnsDefinition(columns =>
                             {
                                 columns.ConstantColumn(44);   // Pickup
                                 columns.ConstantColumn(35);   // QTY
                                 columns.RelativeColumn();     // Description (auto — takes remaining)
                                 columns.ConstantColumn(22);   // Rpt
                                 columns.ConstantColumn(54);   // Cost  ($ prefix needs space)
                                 columns.ConstantColumn(54);   // Price ($ prefix needs space)
                                 columns.ConstantColumn(22);   // BKG
                                 columns.ConstantColumn(22);   // Inv
                                 columns.ConstantColumn(24);   // %PB
                                 columns.ConstantColumn(40);   // Contract
                                 columns.ConstantColumn(57);   // Total Cost
                                 columns.ConstantColumn(57);   // Total Sale/Bkg
                                 columns.ConstantColumn(57);   // Net Profit
                             });

                             // Headers
                             table.Header(header =>
                             {
                                 header.Cell().Element(CellHeader).Text("Pickup").SemiBold();
                                 header.Cell().Element(CellHeader).AlignCenter().Text("QTY").SemiBold();
                                 header.Cell().Element(CellHeader).Text("Description").SemiBold();
                                 header.Cell().Element(CellHeader).AlignCenter().Text("Rpt").SemiBold();
                                 header.Cell().Element(CellHeader).AlignRight().Text("Cost").SemiBold();
                                 header.Cell().Element(CellHeader).AlignRight().Text("Price").SemiBold();
                                 header.Cell().Element(CellHeader).AlignCenter().Text("BKG").SemiBold();
                                 header.Cell().Element(CellHeader).AlignCenter().Text("Inv").SemiBold();
                                 header.Cell().Element(CellHeader).AlignCenter().Text("%PB").SemiBold();
                                 header.Cell().Element(CellHeader).AlignCenter().Text("Contract").SemiBold();
                                 header.Cell().Element(CellHeader).AlignRight().Text("Total Cost").SemiBold();
                                 header.Cell().Element(CellHeader).AlignRight().Text("Total Sale/Bkg").SemiBold();
                                 header.Cell().Element(CellHeader).AlignRight().Text("Net Profit").SemiBold();
                             });

                             // Item rows
                             foreach (var item in group.Items)
                             {
                                 table.Cell().Element(CellBody).Text(item.PickupNumber);
                                 table.Cell().Element(CellBody).AlignCenter().Text(item.Quantity.ToString("N0"));
                                 table.Cell().Element(CellBody).Text(item.Description);
                                 table.Cell().Element(CellBody).AlignCenter().Text(item.Rpt);
                                 table.Cell().Element(c => MoneyBodyCell(c, item.Cost));
                                 table.Cell().Element(c => MoneyBodyCell(c, item.Price));
                                 table.Cell().Element(CellBody).AlignCenter().Text(item.Bkg);
                                 table.Cell().Element(CellBody).AlignCenter().Text(item.Inv);
                                 table.Cell().Element(CellBody).AlignCenter().Text(item.PercentPB ?? "");
                                 table.Cell().Element(CellBody).AlignCenter().Text(item.Contract);
                                 table.Cell().Element(c => MoneyBodyCell(c, item.TotalCost));
                                 table.Cell().Element(c => MoneyBodyCell(c, item.TotalSaleBkg));
                                 table.Cell().Element(c => MoneyBodyCell(c, item.NetProfit));
                             }

                             // Subtotal row
                             table.Cell().ColumnSpan(2);
                             table.Cell().Element(CellBody).Text("Total Amount").SemiBold();
                             table.Cell(); // Rpt
                             table.Cell(); // Cost
                             table.Cell(); // Price
                             table.Cell(); // BKG
                             table.Cell(); // Inv
                             table.Cell(); // %PB
                             table.Cell(); // Contract
                             table.Cell().Element(c => MoneyBodyCell(c, group.TotalCost));
                             table.Cell().Element(c => MoneyBodyCell(c, group.TotalSaleBkg));
                             table.Cell().Element(c => MoneyBodyCell(c, group.NetProfit));
                         });

                         col.Item().PaddingBottom(8);
                     }
                 });
            });
        }

        // ---- TOTALS ----

        private void TotalsSection(IContainer container)
        {
            var totalCost   = _data.VendorGroups.Sum(v => Parse(v.TotalCost));
            var totalSale   = _data.VendorGroups.Sum(v => Parse(v.TotalSaleBkg));
            var totalProfit = _data.VendorGroups.Sum(v => Parse(v.NetProfit));

            container.Border(1)
                     .BorderColor(BorderGray)
                     .Padding(6)
                     .Table(table =>
                     {
                         // Label | $ value | spacer | "Total Amount" label | $cost | $sale | $profit
                         table.ColumnsDefinition(cols =>
                         {
                             cols.RelativeColumn();      // row label
                             cols.ConstantColumn(70);    // row $ value
                             cols.ConstantColumn(12);    // spacer
                             cols.RelativeColumn();      // "Total Amount" / "Grand Total Amount"
                             cols.ConstantColumn(57);    // Total Cost  (matches items table)
                             cols.ConstantColumn(57);    // Total Sale/Bkg
                             cols.ConstantColumn(57);    // Net Profit
                         });

                         // Row 1 — Total Rebate / Freight
                         table.Cell().PaddingVertical(3).Text("Total Rebate / Freight").SemiBold();
                         table.Cell().PaddingVertical(3).Element(c => MoneyCell(c, Fmt(Parse(_data.TotalRebateFreight))));
                         table.Cell(); // spacer
                         table.Cell().PaddingVertical(3).AlignRight().Text("Total Amount").SemiBold();
                         table.Cell().PaddingVertical(3).Element(c => MoneyCell(c, Fmt(totalCost)));
                         table.Cell().PaddingVertical(3).Element(c => MoneyCell(c, Fmt(totalSale)));
                         table.Cell().PaddingVertical(3).Element(c => MoneyCell(c, Fmt(totalProfit)));

                         // Row 2 — Grand Total
                         table.Cell().PaddingVertical(3).Text("Grand Total").SemiBold();
                         table.Cell().PaddingVertical(3).Element(c => MoneyCell(c, Fmt(Parse(_data.GrandTotal))));
                         table.Cell(); // spacer
                         table.Cell().PaddingVertical(3).AlignRight().Text("Grand Total Amount").SemiBold();
                         table.Cell().PaddingVertical(3).Element(c => MoneyCell(c, Fmt(totalCost)));
                         table.Cell().PaddingVertical(3).Element(c => MoneyCell(c, Fmt(totalSale)));
                         table.Cell().PaddingVertical(3).Element(c => MoneyCell(c, Fmt(totalProfit)));
                     });
        }

        #endregion

        #region Footer

        private void ComposeFooter(IContainer container)
        {
            container.Row(row =>
            {
                row.AutoItem()
                   .PaddingLeft(2)
                   .Row(r =>
                   {
                       r.AutoItem().Text("Printed").FontSize(8).SemiBold();
                       r.ConstantItem(8);
                       r.AutoItem().Text(_data.PrintedDate ?? "").FontSize(8);
                   });

                row.RelativeItem()
                   .AlignRight()
                   .Text("Total \"Sale/Bkg\" will include Split Brokerage. Net Profit includes Rebate.")
                   .FontSize(8);
            });
        }

        #endregion
    }
}
