using Microsoft.AspNetCore.SignalR;
using ProducingAPI.Core.Domain.DTOs.Files;
using ProducingAPI.Core.Domain.Entities.Chat;
using ProducingAPI.Core.Services.FileHandler;
using ProducingAPI.Infrastructure.Database;

namespace ProducingAPI.Hubs
{
    public class ChatHub(ApplicationDbContext context, IFileService fileService) : Hub
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IFileService _fileService = fileService;

        public async Task SendMessage(string chatRoomId, string userId, string message, List<UploadedFile> attachments)
        {
            var chatMessage = new Message
            {
                MessageId = Guid.NewGuid(),
                ChatRoomId = chatRoomId,
                SenderId = userId,
                MessageText = message,
                TimeStamp = DateTime.UtcNow,
                Files = []
            };

            if (attachments != null && attachments.Count > 0)
            {
                foreach (var file in attachments)
                {
                    var bytes = Convert.FromBase64String(file.Base64.Split(',')[1]); // Split to remove the data type prefix
                    using var stream = new MemoryStream(bytes);

                    var formFile = new FormFile(stream, 0, bytes.Length, file.Name, file.Name)
                    {
                        Headers = new HeaderDictionary(),
                        ContentType = file.Type
                    };

                    var appFile = await _fileService.UploadFile(formFile, "Messages", userId); // Pass type and identifier
                    chatMessage.Files.Add(appFile);
                }
            }

            _context.Messages.Add(chatMessage);
            await _context.SaveChangesAsync();

            await Clients.Group(chatRoomId).SendAsync("ReceiveMessage",
                chatMessage.MessageId,
                chatMessage.SenderId,
                chatMessage.MessageText,
                chatMessage.TimeStamp,
                chatMessage.ChatRoomId,
                chatMessage.Files);
        }

        public async Task JoinRoom(string chatRoomId)
        {
            if (string.IsNullOrEmpty(chatRoomId))
                throw new ArgumentException("ChatRoomId cannot be null or empty", nameof(chatRoomId));

            await Groups.AddToGroupAsync(Context.ConnectionId, chatRoomId);
        }

        public async Task LeaveRoom(string chatRoomId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, chatRoomId);
        }
    }
}

//V1
//public async Task SendMessage(string chatRoomId, string userId, string message, List<UploadedFile> attachments)
//{
//    var chatMessage = new Message
//    {
//        MessageId = Guid.NewGuid(),
//        ChatRoomId = chatRoomId,
//        SenderId = userId,
//        MessageText = message,
//        TimeStamp = DateTime.UtcNow,
//        Files = new List<AppFile>()
//    };

//    if (attachments != null && attachments.Count > 0)
//    {
//        foreach (var file in attachments)
//        {
//            var bytes = Convert.FromBase64String(file.Base64.Split(',')[1]); // Split to remove the data type prefix
//            using var stream = new MemoryStream(bytes);

//            var formFile = new FormFile(stream, 0, bytes.Length, file.Name, file.Name)
//            {
//                Headers = new HeaderDictionary(),
//                ContentType = file.Type
//            };

//            var appFile = await _fileService.UploadFile(formFile);
//            chatMessage.Files.Add(appFile);
//        }
//    }

//    _context.Messages.Add(chatMessage);
//    await _context.SaveChangesAsync();

//    await Clients.Group(chatRoomId).SendAsync("ReceiveMessage",
//        chatMessage.MessageId,
//        chatMessage.SenderId,
//        chatMessage.MessageText,
//        chatMessage.TimeStamp,
//        chatMessage.ChatRoomId,
//        chatMessage.Files);
//}