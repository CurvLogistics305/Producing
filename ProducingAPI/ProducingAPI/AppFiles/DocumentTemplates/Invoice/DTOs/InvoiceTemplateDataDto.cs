namespace ProducingAPI.AppFiles.DocumentTemplates.Invoice.DTOs
{
    public class InvoiceItemDto
    {
        public string RefNumber { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string Description { get; set; } = string.Empty;
        public string STCountry { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string Contract { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public decimal Extension { get; set; }
    }

    public class InvoiceTemplateDataDto
    {
        // Header
        public string InvoiceNumber { get; set; } = string.Empty;
        public string FileNumber { get; set; } = string.Empty;
        public string PoNumber { get; set; } = string.Empty;
        public string Terms { get; set; } = string.Empty;
        public string ShipDate { get; set; } = string.Empty;
        public string ArrivalDate { get; set; } = string.Empty;

        // Parties
        public string BillToName { get; set; } = string.Empty;
        public string BillToAddress { get; set; } = string.Empty;
        public string ShipToName { get; set; } = string.Empty;
        public string ShipToAddress { get; set; } = string.Empty;

        // Transport / Logistics
        public string Carrier { get; set; } = string.Empty;
        public string VehicleNumber { get; set; } = string.Empty;
        public string TrailerNumber { get; set; } = string.Empty;
        public string FreightBilling { get; set; } = string.Empty;
        public string FreightRate { get; set; } = string.Empty;
        public string Time { get; set; } = string.Empty;
        public string SalesPerson { get; set; } = string.Empty;

        // Body
        public List<InvoiceItemDto> Items { get; set; } = new();

        // Footer
        public string Comments { get; set; } = string.Empty;
        public string LegalNotes { get; set; } = string.Empty;

        // Totals
        public decimal TotalDue { get; set; }
    }
}
