namespace ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.DTOs
{
    public class ShipperConfirmationTemplateDataDto
    {
        // Header
        public string ShipDate { get; set; } = "";
        public string InvoiceNumber { get; set; } = "";
        public string ArrivalDate { get; set; } = "";
        public string FileNumber { get; set; } = "";
        public string Terms { get; set; } = "";
        public string PoNumber { get; set; } = "";

        // Parties
        public int VendorCustomerId { get; set; }
        public string VendorName { get; set; } = "";
        public string VendorAddress { get; set; } = "";

        public string BillToName { get; set; } = "Producing Inc.";
        public string BillToAddress { get; set; } =
            "10720 Caribbean Blvd. #400\nCutler Bay, FL 33189";

        public string ShipToName { get; set; } = "";
        public string ShipToAddress { get; set; } = "";

        // Transportation
        public string Carrier { get; set; } = "";
        public string VehicleNumber { get; set; } = "";
        public string TrailerNumber { get; set; } = "";
        public string FreightBilling { get; set; } = "";
        public string Time { get; set; } = "";
        public string SalesPerson { get; set; } = "";

        // Items
        public List<ShipperConfirmationItemDto> Items { get; set; } = new();

        // Totals
        public decimal TotalAmount { get; set; }
    }

    public class ShipperConfirmationItemDto
    {
        public string PickupNumber { get; set; } = "";
        public decimal Quantity { get; set; }
        public string Description { get; set; } = "";
        public string Label { get; set; } = "";
        public string Problem { get; set; } = "";  // always empty for now
        public string Contract { get; set; } = "";
        public decimal Price { get; set; }
        public decimal? Brkg { get; set; }
        public decimal Extension { get; set; }
    }
}
