using ProducingAPI.Core.Domain.Entities.Global;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.Base
{
    public abstract class BaseEntity
    {
        public DateTime CreatedDate { get; set; }
        public DateTime LastUpdatedOn { get; set; }

        public string CreatedById { get; set; }
        public string UpdatedById { get; set; }

        [ForeignKey(nameof(CreatedById))]
        public User CreatedBy { get; set; }

        [ForeignKey(nameof(UpdatedById))]
        public User UpdatedBy { get; set; }
    }
}
