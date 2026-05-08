using ProducingAPI.Core.Domain.Entities.Global;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace ProducingAPI.Core.Domain.Entities.Chat
{
    public class Message
    {
        [Key]
        public Guid MessageId { get; set; } = Guid.NewGuid();

        [Required]
        public string ChatRoomId { get; set; }
        [ForeignKey(nameof(ChatRoomId))]
        public ChatRoom ChatRoom { get; set; }

        [Required]
        public string SenderId { get; set; }
        [ForeignKey(nameof(SenderId))]
        public User Sender { get; set; }

        [Required, NotNull]
        public string MessageText { get; set; }

        public DateTime TimeStamp { get; set; } = DateTime.UtcNow;

        public ICollection<AppFile> Files { get; set; }
    }
}
