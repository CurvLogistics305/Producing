namespace ProducingAPI.Core.Domain.DTOs.Entities.Asset
{
    public class GetAssetDto
    {
        public int AssetId { get; set; }
        public string Name { get; set; }
        public string CustomId { get; set; }
        public string VIN { get; set; }
        public string Description { get; set; }
        public string AssetNumber { get; set; }

        // Foreign keys for related entities
        public int ShipmentId { get; set; }
        public int AssetTypeId { get; set; }
        public int LicenseId { get; set; }
        public int EquipmentId { get; set; }
        public int AccountId { get; set; }
        public int MovementStatusId { get; set; }
        public int VehicleInfoId { get; set; }
        public int TrackingId { get; set; }

        public string AvailabilityStatus { get; set; }
        public string Ownership { get; set; }
        public string Provider { get; set; }
        public string Mode { get; set; }
        public string MMSI { get; set; }
        public string IMO { get; set; }
        public string VesselName { get; set; }
        public string MBL { get; set; }
        public string ContainerNumber { get; set; }

        public ICollection<Guid> DeviceIds { get; set; }
    }
}
