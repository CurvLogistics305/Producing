using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.Global;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents
{
    public class DocumentInstance : BaseEntity
    {
        [Key] 
        public int DocumentInstanceId { get; set; }

        //[Required] 
        public int? DocumentTemplateId { get; set; }

        [ForeignKey(nameof(DocumentTemplateId))]
        public DocumentTemplate? Template { get; set; } = default!;

        [Required, MaxLength(200)]
        public string Title { get; set; } = default!;              // “BOL #2623”

        // Data payload used for rendering (camelCase keys to match frontend)
        [Required] public string DataJson { get; set; } = default!;

        // Optional pre-rendered HTML snapshot (useful for immutable versioning)
        public string? RenderedHtml { get; set; }

        // If exported, link to file
        public Guid? FileId { get; set; }
        [ForeignKey(nameof(FileId))]
        public AppFile? File { get; set; }

        // Soft links to business context (nullable FKs)
        public int? OrderId { get; set; }
        public int? ShipmentId { get; set; }
        public int? CustomerId { get; set; }

        // CustomerCredit relation
        public int? CustomerCreditApplicationId { get; set; }

        // State
        [MaxLength(30)]
        public string Status { get; set; } = "Draft";             // Draft | Final | Canceled

        //Type
        public string? Mode { get; set; }

        // Author
        public string? UserId { get; set; }
        [ForeignKey(nameof(UserId))] public User? User { get; set; }

        public DateTime? LastAccessedAt { get; set; }
    }
}
