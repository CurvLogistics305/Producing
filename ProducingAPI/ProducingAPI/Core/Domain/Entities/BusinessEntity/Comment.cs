using ProducingAPI.Core.Domain.Entities.Global;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity
{
    public class Comment
    {
        [Key]
        public int CommentId { get; set; }

        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }

        public string Message { get; set; }

        public bool IsPrivate { get; set; }

        public DateTime? Posted { get; set; }
        public DateTime? Edited { get; set; }
    }
}
