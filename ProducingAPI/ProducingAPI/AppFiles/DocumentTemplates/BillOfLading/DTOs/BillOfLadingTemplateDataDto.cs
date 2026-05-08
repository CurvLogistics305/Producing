namespace ProducingAPI.AppFiles.DocumentTemplates.BillOfLading.DTOs
{
    public class BillOfLadingTemplateDataDto
    {
        // --- Header ---
        public string ShipDate { get; set; }
        public string ArrivalDate { get; set; }
        public string InvoiceNo { get; set; }
        public string Temp { get; set; }
        public string Terms { get; set; } = "Net 21"; // Default value
        public string PoNo { get; set; } //Refers to LegacyPO

        // --- Bill To / Ship To ---
        public AddressBlockDto BillTo { get; set; }
        public AddressBlockDto ShipTo { get; set; }

        // --- Comments ---
        public string Comments { get; set; }

        // --- Carrier Row --- // Transportation
        public string CarrierName { get; set; }
        public string VehicleNo { get; set; }
        public string TrailerNo { get; set; }
        public string FreightBilling { get; set; }
        public string FreightRate { get; set; }
        public string SalesPerson { get; set; } = "SALES1"; // Default value

        public string Time { get; set; }

        // --- Line Items ---
        public List<BillOfLadingItemDto> Items { get; set; }

        // --- Footer / Signatures ---
        public string DriverName { get; set; }
        public string DriverSignature { get; set; }
    }

    public class BillOfLadingItemDto
    {
        public decimal Qty { get; set; }
        public string Description { get; set; }
        public string Uom { get; set; }
        public string STCountry { get; set; }
        public string Label { get; set; }
        public string PickupNumber { get; set; }
        public decimal Pallets { get; set; }
        public decimal Weight { get; set; }
    }

    public class AddressBlockDto
    {
        public string Name { get; set; } = "";
        public string Line1 { get; set; } = "";
        public string Line2 { get; set; } = "";
        public string CityStateZip { get; set; } = "";
        public string Phone { get; set; } = "";
    }
}
