using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers
{
    public class Mode
    {
        [Key]
        public int ModeId { get; set; }
        public string ModeCode { get; set; }
        public bool Deleted { get; set; }
    }
}
