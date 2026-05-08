using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes
{
    public class FragmentDistance
    {
        [Key]
        public int FragmentDistanceId { get; set; }
        public int Value { get; set; }
        public string Units { get; set; }
    }
}
