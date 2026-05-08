using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.Chat
{
    public class UserConnection
    {
        [Key]
        public string ConnectionId { get; set; }

        [Required]
        public string UserId { get; set; }
    }
}
