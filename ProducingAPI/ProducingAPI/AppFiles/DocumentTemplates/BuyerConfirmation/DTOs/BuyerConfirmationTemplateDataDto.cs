namespace ProducingAPI.AppFiles.DocumentTemplates.BuyerConfirmation.DTOs
{
    public class BuyerConfirmationTemplateDataDto
    {
        public string ShipDate { get; set; }
        public string InvoiceNumber { get; set; }
        public string ArrivalDate { get; set; }
        public string FileNumber { get; set; }
        public string Terms { get; set; }
        public string PoNumber { get; set; }

        public string BillTo { get; set; }
        public string ShipTo { get; set; }
        public string Comments { get; set; }

        // Transportation
        public string Carrier { get; set; }
        public string VehicleNumber { get; set; }
        public string TrailerNumber { get; set; }
        public string FreightBilling { get; set; }
        public string FreightRate { get; set; } = "";
        public string Time { get; set; }
        public string SalesPerson { get; set; }

        public List<BuyerConfirmationItemDto> Items { get; set; } = [];
    }

    public class BuyerConfirmationItemDto
    {
        public string PickupNumber { get; set; }
        public string Vendor { get; set; }
        public int Quantity { get; set; }
        public string Description { get; set; }
        public string STCountry { get; set; }
        public string Label { get; set; }
        public string Contract { get; set; }
        public decimal Price { get; set; }
        public string Brkg { get; set; }
    }
}
