using ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.Global
{
    public class AppFile
    {
        public Guid FileId { get; set; } = Guid.NewGuid();
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string ContentType { get; set; }
        public long Size { get; set; }
        public DateTime UploadedOn { get; set; }

        // New fields
        public string Type { get; set; } // E.g., "Messages", "Orders"

        //UserId
        public string UserId { get; set; } // E.g., ChatRoomId, OrderId
        [ForeignKey("UserId")]
        public User User { get; set; }

        public int? DocumentId { get; set; } // Optional FK to associate with a Document
        [ForeignKey("DocumentId")]
        public Document Document { get; set; } // Navigation property back to Document
    }
}
//NOTE: Shto kudo qe tvyn
//public ICollection<AppFile> Files { get; set; }