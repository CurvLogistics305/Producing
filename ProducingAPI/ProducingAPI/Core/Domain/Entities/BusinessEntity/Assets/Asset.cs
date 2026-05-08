using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Vehicle;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets
{
    public class Asset
    {
        [Key]
        public int AssetId { get; set; }

        [Required]
        public string Name { get; set; }

        public string CustomId { get; set; }   // Assuming the id is a GUID
        public string VIN { get; set; }
        public string Description { get; set; }
        public string AssetNumber { get; set; }

        public int ShipmentId { get; set; }

        [ForeignKey("ShipmentId")]
        public Shipment Shipment { get; set; }

        public int AssetTypeId { get; set; }
        public string AssetType { get; set; }

        public int LicenseId { get; set; }

        [ForeignKey("LicenseId")]
        public License License { get; set; }

        public int EquipmentId { get; set; }

        [ForeignKey("EquipmentId")]
        public Equipment Equipment { get; set; }

        public int AccountId { get; set; }

        [ForeignKey("AccountId")]
        public Account Account { get; set; }

        public string AvailabilityStatus { get; set; }

        public int MovementStatusId { get; set; }

        [ForeignKey("MovementStatusId")]
        public MovementStatus MovementStatus { get; set; }

        public string Ownership { get; set; }

        public int VehicleInfoId { get; set; }

        [ForeignKey("VehicleInfoId")]
        public VehicleInfo VehicleInfo { get; set; }

        public string Provider { get; set; }

        public int TrackingId { get; set; }

        [ForeignKey("TrackingId")]
        public Tracking Tracking { get; set; }

        public string Mode { get; set; }
        public string MMSI { get; set; }
        public string IMO { get; set; }
        public string VesselName { get; set; }
        public string MBL { get; set; }
        public string ContainerNumber { get; set; }

        public ICollection<Device> Devices { get; set; }
    }
}
