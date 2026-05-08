namespace ProducingAPI.AppFiles.DocumentTemplates.DeliveryConfirmation.DTOs
{
    public class DeliveryConfirmationItemDto
    {
        public string PickupNumber { get; set; } = string.Empty;
        public string Vendor { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string Description { get; set; } = string.Empty;
        public string STCountry { get; set; } = string.Empty;
        public string Contract { get; set; } = string.Empty;
        public decimal FOBPrice { get; set; }
        public decimal? Brkg { get; set; }
        public decimal? FreightRate { get; set; }
        public decimal? DelPrice { get; set; }
    }

    public class DeliveryConfirmationTemplateDataDto
    {
        // Header
        public string ShipDate { get; set; } = string.Empty;       // "Needs Source"
        public string InvoiceNo { get; set; } = string.Empty;      // Order.PONumber
        public string ArrivalDate { get; set; } = string.Empty;    // "Needs Source"
        public string FileNo { get; set; } = string.Empty;         // "Needs Source"
        public string Terms { get; set; } = string.Empty;          // "Needs Source"
        public string PoNumber { get; set; } = string.Empty;       // CustomerPONumber

        // Parties
        public string BillToName { get; set; } = string.Empty;
        public string BillToAddress { get; set; } = string.Empty;
        public string ShipToName { get; set; } = string.Empty;
        public string ShipToAddress { get; set; } = string.Empty;

        // --- Comments ---
        public string Comments { get; set; }

        // Transport / Logistics
        public string Carrier { get; set; } = string.Empty;
        public string VehicleNumber { get; set; } = string.Empty;
        public string TrailerNumber { get; set; } = string.Empty;
        public string FreightBilling { get; set; } = string.Empty;
        public string FreightRate { get; set; } = string.Empty;    // "Needs Source"
        public string Time { get; set; } = string.Empty;           // "Needs Source"
        public string SalesPerson { get; set; } = string.Empty;    // CreatedBy

        // Lines
        public List<DeliveryConfirmationItemDto> Items { get; set; } = new();

        // Footer / meta
        public string PrintedDate { get; set; } = string.Empty;    // DateTime.Now
    }
}
