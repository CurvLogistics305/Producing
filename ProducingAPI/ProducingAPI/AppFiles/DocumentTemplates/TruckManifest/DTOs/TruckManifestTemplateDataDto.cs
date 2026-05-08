using ProducingAPI.AppFiles.DocumentTemplates.BillOfLading.DTOs;

namespace ProducingAPI.AppFiles.DocumentTemplates.TruckManifest.DTOs
{
    public class TruckManifestTemplateDataDto
    {
        // Header
        public string ShipDate { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public string FileNumber { get; set; } = string.Empty;
        public string PoNumber { get; set; } = string.Empty;
        public string ArrivalDate { get; set; } 
        public string Recorder { get; set; } = string.Empty;
        public string Temp { get; set; } = string.Empty;

        // Parties
        public AddressBlockDto BillTo { get; set; } = new();
        public AddressBlockDto ShipTo { get; set; } = new();

        // Carrier / summary row
        public string Carrier { get; set; } = string.Empty;
        public string VehicleNumber { get; set; } = string.Empty;
        public string TrailerNumber { get; set; } = string.Empty;
        public string FreightBilling { get; set; } = string.Empty;
        public string FreightRate { get; set; } = string.Empty;
        public string PalletsSummary { get; set; }
        public string WeightSummary { get; set; } = string.Empty;
        public string Units { get; set; } = string.Empty;

        // Comments
        public string Comments { get; set; } = string.Empty;

        // Line items
        public List<TruckManifestItemDto> Items { get; set; } = new();
    }

    public class TruckManifestItemDto
    {
        public string PickupNumber { get; set; } = "";
        public string WrhsPhone { get; set; } = "";
        public string Address { get; set; } = "";      // left blank for now until clarified
        public string Vendor { get; set; } = "";

        public decimal Quantity { get; set; }
        public string Description { get; set; } = "";
        public double Pallets { get; set; }            // double, per your entity
        public decimal Weight { get; set; }
    }
}
