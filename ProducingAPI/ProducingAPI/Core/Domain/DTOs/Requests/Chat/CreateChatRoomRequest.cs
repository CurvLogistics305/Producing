namespace ProducingAPI.Core.Domain.DTOs.Requests.Chat
{
    public class CreateChatRoomRequest
    {
        public string RoomName { get; set; }
        public List<string> UserIds { get; set; }
        public bool IsGroup { get; set; } = false;
    }
}
