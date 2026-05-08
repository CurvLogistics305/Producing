namespace ProducingAPI.AppFiles.DocumentTemplates.FileJacket.DTOs
{
    public class FileJacketTemplateDataDto
    {
        // Top-Right Header
        public string InvoiceNumber { get; set; }
        public string FileNumber { get; set; }             // from UI only
        public string WorkOrderAdjDate { get; set; }       // last accessed with time

        // Sold To / Ship To
        public string SoldToName { get; set; }
        public string SoldToAddress { get; set; }
        public string ShipToName { get; set; }
        public string ShipToAddress { get; set; }          // from UI only

        // Transportation Grid
        public string TransportationCarrier { get; set; }  // Carrier.Name
        public string FreightBilling { get; set; }         // Transportation.FreightBilling  (value!)
        public string FreightRate { get; set; }            // Transportation.FreightPrice
        public string FreightType { get; set; }            // Transportation.FreightUOM
        public string ShipVia { get; set; }                // from UI
        public string PoNumber { get; set; } // CustomerPONumber

        public string VehicleId { get; set; }
        public string ShipDate { get; set; }
        public string TimeOut { get; set; }
        public string FreightMethod { get; set; }
        public string FreightTerms { get; set; }
        public string SalesPerson { get; set; }
        public string Terms { get; set; }

        // ================= CORE CHANGE =================
        public List<FileJacketVendorGroupDto> VendorGroups { get; set; } = new();

        // Items
        //public List<FileJacketItemDto> Items { get; set; } = new();

        // Totals (some manual)
        public string TotalRebateFreight { get; set; }
        public string TotalAmount { get; set; }
        public string GrandTotal { get; set; }
        public string GrandTotalAmount { get; set; }

        // Footer
        public string PrintedDate { get; set; }
    }

    public class FileJacketVendorGroupDto
    {
        public int? VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public string VendorAddress { get; set; } = string.Empty;

        public List<FileJacketItemDto> Items { get; set; } = new();

        // Keep strings (QuestPDF friendly)
        public string TotalQuantity { get; set; } = "0";
        public string TotalCost { get; set; } = "0.00";
        public string TotalSaleBkg { get; set; } = "0.00";
        public string NetProfit { get; set; } = "0.00";
    }

    public class FileJacketItemDto
    {
        public string PickupNumber { get; set; } = string.Empty;   // Pickup
        public decimal Quantity { get; set; }                      // QTY
        public string Description { get; set; } = string.Empty;    // Description

        public string Rpt { get; set; } = string.Empty;            // Rpt
        public string Cost { get; set; } = string.Empty;           // Cost (formatted)
        public string Price { get; set; } = string.Empty;          // Price (formatted)
        public string Bkg { get; set; } = string.Empty;            // BKG
        public string Inv { get; set; } = string.Empty;            // Inv
        public string PercentPB { get; set; } = string.Empty;      // %PB
        public string Contract { get; set; } = string.Empty;       // Contract

        public string TotalCost { get; set; } = string.Empty;      // Total Cost
        public string TotalSaleBkg { get; set; } = string.Empty;   // Total Sale/Bkg
        public string NetProfit { get; set; } = string.Empty;      // Net Profit
    }
}
