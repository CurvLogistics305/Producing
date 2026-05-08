using ProducingAPI.AppFiles.DocumentTemplates.CanadianConfirmation.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ProducingAPI.AppFiles.DocumentTemplates.CanadianConfirmation.Templates
{

    public class CanadianConfirmationPdfDocument(CanadianConfirmationTemplateDataDto data) : IDocument
    {
        private readonly CanadianConfirmationTemplateDataDto _data = data;

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(20);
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
            container
                .PaddingBottom(4)
                .Column(col =>
                {
                    col.Item().AlignCenter().Text("Canadian Confirmation of Sale")
                        .FontSize(14)
                        .SemiBold();

                    col.Item().LineHorizontal(1);
                });
        }

        // =========================================================
        // BODY
        // =========================================================
        private void ComposeBody(IContainer container)
        {
            container.Column(col =>
            {
                col.Spacing(6);

                col.Item().Element(SectionTop1To10);
                col.Item().Element(SectionItemsAndSummary);
                col.Item().Element(SectionFooter23To27);
            });
        }

        // =========================================================
        // SECTION 1–10 : TOP GRID (Vendor, Purchaser, Exporter, etc.)
        // =========================================================
        private void SectionTop1To10(IContainer container)
        {
            container
                .Border(1)
                .Column(col =>
                {
                    col.Spacing(0);

                    // Row 1: 1 Vendor | 2 Purchaser
                    col.Item().BorderBottom(1).Row(row =>
                    {
                        row.RelativeItem().BorderRight(1).Element(c =>
                            PartyBlock(c,
                                "1. Vendor",
                                _data.VendorName,
                                _data.VendorAddress));

                        row.RelativeItem().Element(c =>
                            PartyBlock(c,
                                "2. Purchaser",
                                _data.PurchaserName,
                                _data.PurchaserAddress));
                    });

                    // Row 2: 3 Exporter | 4 Consignee
                    col.Item().BorderBottom(1).Row(row =>
                    {
                        row.RelativeItem().BorderRight(1).Element(c =>
                            PartyBlock(c,
                                "3. Exporter",
                                _data.ExporterName,
                                _data.ExporterAddress));

                        row.RelativeItem().Element(c =>
                            PartyBlock(c,
                                "4. Consignee",
                                _data.ConsigneeName,
                                _data.ConsigneeAddress));
                    });

                    // Row 3: 5a Carrier | 5b Place of Direct Shipment
                    col.Item().BorderBottom(1).Row(row =>
                    {
                        row.RelativeItem().BorderRight(1).Element(c =>
                            LabeledValueBlock(c,
                                "5a. Carrier",
                                _data.CarrierName));

                        row.RelativeItem().Element(c =>
                            LabeledValueBlock(c,
                                "5b. Place of Direct Shipment to Canada",
                                _data.PlaceOfDirectShipmentToCanada));
                    });

                    // Row 4: 5c Conveyance | 6a Date Direct Shipment | 6b Date Purchased
                    col.Item().BorderBottom(1).Row(row =>
                    {
                        row.RelativeItem().BorderRight(1).Element(c =>
                            LabeledValueBlock(c,
                                "5c. Conveyance Identification No.",
                                _data.ConveyanceIdentificationNo));

                        row.RelativeItem().BorderRight(1).Element(c =>
                            LabeledValueBlock(c,
                                "6a. Date of Direct Shipment to Canada",
                                _data.DateDirectShipmentToCanada));

                        row.RelativeItem().Element(c =>
                            LabeledValueBlock(c,
                                "6b. Date Purchased",
                                _data.DatePurchased));
                    });

                    // Row 5: 5d Transportation mode | 7 Country of Transhipment
                    col.Item().BorderBottom(1).Row(row =>
                    {
                        // 5d Transportation: mode
                        row.RelativeItem().BorderRight(1).Element(c =>
                            c.Padding(3).Column(cc =>
                            {
                                cc.Item().Text("5d. Transportation: Give mode")
                                    .SemiBold().FontSize(8);
                                cc.Item().PaddingTop(4).AlignLeft()
                                    .Text(_data.TransportationMode ?? string.Empty)
                                    .Bold();
                            }));

                        // 7 Country of transhipment + arrow
                        row.RelativeItem().Element(c =>
                            c.Padding(3).Column(cc =>
                            {
                                cc.Item().Text("7. Country of Transhipment")
                                    .SemiBold().FontSize(8);

                                cc.Item().Row(r =>
                                {
                                    r.ConstantItem(12).AlignMiddle().Text("▶");
                                    r.RelativeItem().AlignMiddle()
                                        .Text(_data.CountryOfTranshipment ?? string.Empty);
                                });
                            }));
                    });

                    // Row 6: 8 How sold | 9 Sale made | 10 Currency
                    col.Item().Row(row =>
                    {
                        // small helper for checkboxes
                        string Check(string option) => IsHowSold(option) ? "X" : " ";

                        // 8 Check how sold
                        row.RelativeItem(2).BorderRight(1).Element(c =>
                            c.Padding(3).Column(cc =>
                            {
                                cc.Item().Text("8. Check how sold")
                                    .SemiBold().FontSize(8);

                                cc.Item().PaddingTop(2).Text(
                                    $"[ {Check("telephone")} ] telephone   " +
                                    $"[ {Check("Letter")} ] Letter   " +
                                    $"[ {Check("facsimile")} ] facsimile   " +
                                    $"[ {Check("in person")} ] in person   " +
                                    "[   ] other")
                                    .FontSize(8);
                            }));

                        // 9 Sale made
                        row.RelativeItem().BorderRight(1).Element(c =>
                            LabeledValueBlock(c,
                                "9. Sale made",
                                _data.SaleMade));

                        // 10 Currency of settlement
                        row.RelativeItem().Element(c =>
                            c.Padding(3).Column(cc =>
                            {
                                cc.Item().Text("10. Currency of Settlement")
                                    .SemiBold().FontSize(8);
                                cc.Item().PaddingTop(2)
                                    .Text(string.IsNullOrWhiteSpace(_data.CurrencyOfSettlement)
                                        ? "U.S. Dollars"
                                        : _data.CurrencyOfSettlement);
                            }));
                    });
                });
        }

        private bool IsHowSold(string value) =>
            !string.IsNullOrWhiteSpace(_data.HowSold) &&
            string.Equals(_data.HowSold.Trim(), value, StringComparison.OrdinalIgnoreCase);

        private static void PartyBlock(IContainer container, string label, string name, string address)
        {
            container.Padding(3).Column(col =>
            {
                col.Spacing(1);
                col.Item().Text(label).SemiBold().FontSize(8);

                if (!string.IsNullOrWhiteSpace(name))
                    col.Item().Text(name).Bold();

                if (!string.IsNullOrWhiteSpace(address))
                {
                    var lines = address.Split('\n');
                    foreach (var line in lines)
                        col.Item().Text(line);
                }
            });
        }

        private static void LabeledValueBlock(IContainer container, string label, string value)
        {
            container.Padding(3).Column(col =>
            {
                col.Spacing(1);
                col.Item().Text(label).SemiBold().FontSize(8);
                col.Item().PaddingTop(2).Text(value ?? string.Empty);
            });
        }

        // =========================================================
        // SECTION 11–22 : ITEMS TABLE + TOTALS + SPECIAL AGREEMENTS
        // =========================================================
        private void SectionItemsAndSummary(IContainer container)
        {
            container
                .Border(1)
                .Column(col =>
                {
                    col.Spacing(0);

                    // ---------- Items table (11–17)
                    col.Item().BorderBottom(1).Padding(3).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(65);   // 11 Harmonized
                            columns.RelativeColumn(3);    // 12 Specification
                            columns.ConstantColumn(65);   // 13 Country of Origin
                            columns.ConstantColumn(60);   // 14 Net Weight
                            columns.ConstantColumn(75);   // 15 No. pkgs
                            columns.ConstantColumn(75);   // 16 Price per pkg
                            columns.ConstantColumn(80);   // 17 Total cost
                        });

                        // header row
                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderCell).Text("11. Harmonized System");
                            header.Cell().Element(HeaderCell).Text("12. Specification of Commodities");
                            header.Cell().Element(HeaderCell).Text("13. Country of Origin by commodity");
                            header.Cell().Element(HeaderCell).Text("14. Net Weight");
                            header.Cell().Element(HeaderCell).Text("15. No. of Pkgs by commodity");
                            header.Cell().Element(HeaderCell).Text("16. Price per pkg");
                            header.Cell().Element(HeaderCell).Text("17. Total cost per commodity");
                        });

                        // data rows
                        foreach (var item in _data.Items)
                        {
                            table.Cell().Element(BodyCell).Text(item.HarmonizedCode ?? string.Empty);
                            table.Cell().Element(BodyCell).Text(item.Specification ?? string.Empty);
                            table.Cell().Element(BodyCell).Text(item.CountryOfOrigin ?? string.Empty);
                            table.Cell().Element(BodyCell).AlignRight().Text(item.NetWeight.ToString("N0"));
                            table.Cell().Element(BodyCell).AlignRight().Text(item.NumberOfPackages.ToString("N0"));
                            table.Cell().Element(BodyCell).AlignRight().Text(item.PricePerPackage.ToString("0.000"));
                            table.Cell().Element(BodyCell).AlignRight().Text(item.TotalCost.ToString("N2"));
                        }
                    });

                    // ---------- Row 18–21 : Purchaser order / invoice / weight / total cost
                    col.Item().BorderBottom(1).Row(row =>
                    {
                        // 18
                        row.RelativeItem().BorderRight(1).Element(c =>
                            c.Padding(3).Column(cc =>
                            {
                                cc.Item().Text("18. Purchaser's Order No.")
                                    .SemiBold().FontSize(8);
                                cc.Item().PaddingTop(2).Text(_data.PurchaserOrderNumber ?? string.Empty);
                            }));

                        // 19
                        row.RelativeItem().BorderRight(1).Element(c =>
                            c.Padding(3).Column(cc =>
                            {
                                cc.Item().Text("19. Commercial Invoice No.")
                                    .SemiBold().FontSize(8);
                                cc.Item().PaddingTop(2).Text(_data.CommercialInvoiceNumber ?? string.Empty);
                            }));

                        // 20 Total weight
                        row.RelativeItem().BorderRight(1).Element(c =>
                            c.Padding(3).Column(cc =>
                            {
                                cc.Item().Text("20. Total Weight")
                                    .SemiBold().FontSize(8);

                                cc.Item().Row(r =>
                                {
                                    r.RelativeItem().Text("Net:");
                                    r.ConstantItem(55).AlignRight()
                                        .Text(_data.TotalNetWeight.ToString("N0"));
                                });

                                cc.Item().Row(r =>
                                {
                                    r.RelativeItem().Text("Gross:");
                                    r.ConstantItem(55).AlignRight()
                                        .Text(_data.TotalGrossWeight.ToString("N0"));
                                });
                            }));

                        // 21 Total cost all commodities
                        row.RelativeItem().Element(c =>
                            c.Padding(3).Column(cc =>
                            {
                                cc.Item().Text("21. Total cost all commodities")
                                    .SemiBold().FontSize(8);
                                cc.Item().PaddingTop(6).AlignRight()
                                    .Text(_data.TotalCostAllCommodities.ToString("C2"))
                                    .FontSize(10).Bold();
                            }));
                    });

                    // ---------- 22 Special Agreements
                    col.Item().BorderBottom(1).Padding(3)
                        .Text("22. Special Agreements and related expenses")
                        .SemiBold().FontSize(8);

                    // Row: Pallets / Air Bags / Brokerage / Cooling / Ice
                    col.Item().BorderBottom(1).Padding(3).Row(row =>
                    {
                        row.RelativeItem().Text($"1.5 Pallets:  {_data.PalletsCharge:0.00}");
                        row.RelativeItem().Text($"Air Bags:  {_data.AirBagsCharge:0.00}");
                        row.RelativeItem().Text($"Brokerage:  {_data.Brokerage:0.00}");
                        row.RelativeItem().Text($"Cooling:  {_data.CoolingCharge:0.00}");
                        row.RelativeItem().Text($"Ice:  {_data.IceCharge:0.00}");
                    });

                    // Row: Misc / Gassing / Inspection / Tectrol / Recorder
                    col.Item().BorderBottom(1).Padding(3).Row(row =>
                    {
                        row.RelativeItem().Text($"Miscellaneous:  {_data.MiscellaneousCharge:0.00}");
                        row.RelativeItem().Text($"Gassing:  {_data.GassingCharge:0.00}");
                        row.RelativeItem().Text($"Inspection:  {_data.InspectionCharge:0.00}");
                        row.RelativeItem().Text($"Tectrol:  {_data.TectrolCharge:0.00}");
                        row.RelativeItem().Text($"Recorder:  {_data.RecorderCharge:0.00}");
                    });

                    // Row: CFIA / Brokerage to / Recorder#
                    col.Item().BorderBottom(1).Padding(3).Row(row =>
                    {
                        row.RelativeItem().Text($"CFIA or DRC#: {_data.CfiaOrDrcNumber}");
                        row.RelativeItem(2).AlignCenter()
                            .Text("Brokerage to be paid to: Producing Inc.");
                        row.RelativeItem().AlignRight()
                            .Text($"Recorder#: {_data.RecorderNumber}");
                    });

                    // Row: Inspect / Spinach statement
                    col.Item().Padding(3).Column(cc =>
                    {
                        cc.Item().Text("Inspect or Cmnt:");
                        cc.Item().Text(_data.InspectOrComment ?? string.Empty);

                        cc.Item().PaddingTop(3).Text("Spinach Statment:");
                        cc.Item().Text(_data.SpinachStatement ?? string.Empty);
                    });
                });
        }

        private static IContainer HeaderCell(IContainer c) =>
            c.BorderBottom(1)
             .PaddingVertical(3)
             .PaddingHorizontal(3)
             .DefaultTextStyle(TextStyle.Default.SemiBold().FontSize(8));

        private static IContainer BodyCell(IContainer c) =>
            c.PaddingVertical(3)
             .PaddingHorizontal(3)
             .BorderBottom(0.5f);

        // =========================================================
        // SECTION 23–27 : FOOTER / TRANSPORT CHARGES / SIGNATURES
        // =========================================================
        private void SectionFooter23To27(IContainer container)
        {
            container
                .Border(1)
                .Column(col =>
                {
                    col.Spacing(0);

                    // 23 Date of delivery (full-width row)
                    col.Item().BorderBottom(1).Padding(3).Column(c =>
                    {
                        c.Item().Text("23. Date of delivery if delivered sale")
                            .SemiBold().FontSize(8);
                        c.Item().PaddingTop(2)
                            .Text(_data.DateOfDeliveryIfDeliveredSale ?? string.Empty);
                    });

                    // helper for checkbox-like text
                    string Box(bool b) => b ? "[X]" : "[ ]";

                    // 24 Transportation charges FROM place of direct shipment
                    col.Item().BorderBottom(1).Padding(3).Row(row =>
                    {
                        row.RelativeItem(3).Column(c =>
                        {
                            c.Item().Text(
                                "24. Transportation charges, expenses and insurance from the place of direct shipment to Canada")
                                .SemiBold().FontSize(8);
                        });

                        row.ConstantItem(80).Column(c =>
                        {
                            c.Item().Text("Indicate amount").FontSize(8);
                            c.Item().AlignRight().Text(_data.TransportFromAmount.ToString("0.00"));
                        });

                        row.ConstantItem(90).Column(c =>
                        {
                            c.Item().Text($"{Box(_data.TransportFromIncludedIn21)} Included in field 21")
                                .FontSize(8);
                            c.Item().Text($"{Box(_data.TransportFromNotIncludedIn21)} Not included in field 21")
                                .FontSize(8);
                        });
                    });

                    // 25 Transportation charges TO place of direct shipment
                    col.Item().BorderBottom(1).Padding(3).Row(row =>
                    {
                        row.RelativeItem(3).Column(c =>
                        {
                            c.Item().Text(
                                "25. Transportation charges, expenses and insurance to the place of direct shipment to Canada")
                                .SemiBold().FontSize(8);
                        });

                        row.ConstantItem(80).Column(c =>
                        {
                            c.Item().Text("Indicate amount").FontSize(8);
                            c.Item().AlignRight().Text(_data.TransportToAmount.ToString("0.00"));
                        });

                        row.ConstantItem(90).Column(c =>
                        {
                            c.Item().Text($"{Box(_data.TransportToIncludedIn21)} Included in field 21")
                                .FontSize(8);
                            c.Item().Text($"{Box(_data.TransportToNotIncludedIn21)} Not included in field 21")
                                .FontSize(8);
                        });
                    });

                    // 26 Cross-over declaration row
                    col.Item().BorderBottom(1).Padding(3).Row(row =>
                    {
                        row.RelativeItem(3).Column(c =>
                        {
                            c.Item().Text("26. CROSS-OVER DECLARATION")
                                .SemiBold().FontSize(8);
                        });

                        row.ConstantItem(80).Column(c =>
                        {
                            c.Item().Text("Amount").FontSize(8);
                            c.Item().AlignRight().Text(_data.CrossOverAmount.ToString("0.00"));
                        });

                        row.ConstantItem(90).Column(c =>
                        {
                            c.Item().Text($"{Box(_data.CrossOverIncludedIn21)} Broker to Dealer")
                                .FontSize(8);
                            c.Item().Text($"{Box(_data.CrossOverNotIncludedIn21)} Dealer to Broker")
                                .FontSize(8);
                        });
                    });

                    // 27 Signatures + date
                    col.Item().BorderBottom(1).Padding(3).Row(row =>
                    {
                        // Purchaser / Agent
                        row.RelativeItem().BorderRight(1).Column(c =>
                        {
                            c.Item().Text("27. Purchaser or Agent").SemiBold().FontSize(8);
                            c.Item().Text("Signature & date").FontSize(8);
                            c.Item().PaddingTop(8).Text("______________________________");
                            c.Item().PaddingTop(3).Text("Representing:");
                            c.Item().Text(_data.Representing ?? string.Empty).Bold();
                        });

                        // Vendor / Agent
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Vendor or Agent").SemiBold().FontSize(8);
                            c.Item().Text("Signature & date").FontSize(8);
                            c.Item().PaddingTop(8).Text("______________________________");
                            c.Item().PaddingTop(3).Row(r =>
                            {
                                r.RelativeItem().Text("Date:");
                                r.ConstantItem(60).AlignRight()
                                    .Text(DateTime.Now.ToString("MM/dd/yy"));
                            });
                        });
                    });

                    // Legal / declaration text (short paraphrase)
                    col.Item().Padding(4).Element(root =>
                    {
                        root
                            .DefaultTextStyle(TextStyle.Default.FontSize(7).LineHeight(1.1f))
                            .Text(text =>
                            {
                                text.Span(
                                    "The signer hereby certifies that the signer is authorized by the purchaser or the vendor named above " +
                                    "to sign the authenticate the same on the purchaser's or vendor's behalf. It is understood, unless " +
                                    "otherwise stated herein, that this sale is made in contemplation of the subject to, and that all items " +
                                    "described hereby are found, at shipping point to be conformity with, the "
                                );

                                text.Span("Canada Agricultural Products").Underline();
                                text.Span(", the ");

                                text.Span("Canadian Food and Drugs Act").Underline();
                                text.Span(", the ");

                                text.Span("Plant Quarantine Act").Underline();
                                text.Span(" and their respective regulations.");
                            });
                    });

                });
        }
    }
}
