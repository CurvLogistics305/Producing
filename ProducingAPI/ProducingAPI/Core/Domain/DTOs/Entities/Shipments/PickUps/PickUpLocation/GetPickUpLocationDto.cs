namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.PickUps.PickUpLocation
{
    public class GetPickUpLocationDto
    {
        public int PickUpLocationId { get; set; }
        public int GlobalShipLocationId { get; set; }
        public string Name { get; set; }

        public int LocationId { get; set; }

        public ICollection<int> ProductPickUpLocationIds { get; set; }
    }
}
