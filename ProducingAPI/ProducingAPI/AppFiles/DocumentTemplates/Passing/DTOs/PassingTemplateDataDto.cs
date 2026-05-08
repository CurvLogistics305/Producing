namespace ProducingAPI.AppFiles.DocumentTemplates.Passing.DTOs
{
    public class PassingTemplateDataDto
    {
        public string? InvoiceNumber { get; set; }
        public string? FileNumber { get; set; }
        public string? PoNumber { get; set; }
        public string? Terms { get; set; }
        public string? ShipDate { get; set; }
        public string? ArrivalDate { get; set; }

        public string? BillToName { get; set; }
        public string? BillToAddress { get; set; }
        public string? ShipToName { get; set; }
        public string? ShipToAddress { get; set; }

        public string? Carrier { get; set; }
        public string? VehicleNumber { get; set; }
        public string? TrailerNumber { get; set; }
        public string? FreightBilling { get; set; }
        public string? FreightRate { get; set; }
        public string? Time { get; set; }
        public string? SalesPerson { get; set; }

        public List<PassingItemDto> Items { get; set; } = [];
        public string? Comments { get; set; }
    }

    public class PassingItemDto
    {
        public string? RefNumber { get; set; }
        public string? Description { get; set; }
        public string? Label { get; set; }
        public string? Contract { get; set; }
        public string? STCountry { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Extension { get; set; }
    }
}
