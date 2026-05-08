using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.Chat
{
    public class ChatRoom
    {
        [Key]
        public string ChatRoomId { get; set; }

        [Required]
        public string RoomName { get; set; }

        public bool IsGroup { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Message> Messages { get; set; } = new List<Message>();

        public ICollection<ChatRoomUser> ChatRoomUsers { get; set; } = new List<ChatRoomUser>();
    }
}
