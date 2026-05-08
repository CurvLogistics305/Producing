using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Tags
{
    public class Tag
    {
        [Key]
        public int TagId { get; set; }
        public string TagName { get; set; }
        public string TagDescription { get; set; }
        public string Type { get; set; }
        public string Scope { get; set; }
        public bool IsEnabled { get; set; }
    }
}
