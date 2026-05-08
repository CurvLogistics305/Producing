using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.DTOs.Requests.Chat;
using ProducingAPI.Core.Domain.Entities.Chat;
using ProducingAPI.Infrastructure.Database;

namespace ProducingAPI.Controllers.Chat
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController(ApplicationDbContext context) : ControllerBase
    {
        private readonly ApplicationDbContext _context = context;

        [HttpGet("rooms")]
        public async Task<IActionResult> GetAllChatRooms([FromQuery] string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return BadRequest("userId is required");

            var chatRooms = await _context.ChatRooms
                .Include(cr => cr.ChatRoomUsers)
                .Where(cr => cr.ChatRoomUsers.Any(cru => cru.UserId == userId))
                .ToListAsync();

            return Ok(chatRooms);
        }

        [HttpGet("rooms/{chatRoomId}/messages")]
        public async Task<IActionResult> GetChatRoomMessages(string chatRoomId)
        {
            var messages = await _context.Messages
                .Include(m => m.Files)
                .Where(m => m.ChatRoomId == chatRoomId)
                .OrderBy(m => m.TimeStamp)
                .ToListAsync();

            return Ok(messages);
        }

        [HttpPost("rooms")]
        public async Task<IActionResult> CreateChatRoom([FromBody] CreateChatRoomRequest request)
        {
            if (request == null || request.UserIds == null || !request.UserIds.Any())
                return BadRequest("Invalid request data");

            // Check if a room already exists for these users (match IsGroup to avoid DMs returning group rooms)
            var existingRoom = await _context.ChatRoomUsers
                .Where(cru => cru.ChatRoom.IsGroup == request.IsGroup &&
                              request.UserIds.All(uid => cru.ChatRoom.ChatRoomUsers.Any(cru2 => cru2.UserId == uid)))
                .Select(cru => cru.ChatRoom)
                .FirstOrDefaultAsync();

            if (existingRoom != null)
                return Ok(existingRoom);

            var chatRoom = new ChatRoom
            {
                ChatRoomId = Guid.NewGuid().ToString(),
                RoomName = request.RoomName,
                IsGroup = request.IsGroup
            };

            _context.ChatRooms.Add(chatRoom);

            try
            {
                foreach (var userId in request.UserIds)
                {
                    _context.ChatRoomUsers.Add(new ChatRoomUser
                    {
                        ChatRoomId = chatRoom.ChatRoomId,
                        UserId = userId
                    });
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }

            return Ok(chatRoom);
        }

        [HttpGet("rooms/{chatRoomId}")]
        public async Task<IActionResult> GetChatRoom(string chatRoomId)
        {
            var chatRoom = await _context.ChatRooms
                .Include(cr => cr.ChatRoomUsers)
                .FirstOrDefaultAsync(cr => cr.ChatRoomId == chatRoomId);

            if (chatRoom == null)
                return NotFound();

            return Ok(chatRoom);
        }

        [HttpPost("rooms/{chatRoomId}/add-users")]
        public async Task<IActionResult> AddUsersToChatRoom(string chatRoomId, [FromBody] AddUsersRequest request)
        {
            if (string.IsNullOrEmpty(chatRoomId) || request == null || request.UserIds == null || !request.UserIds.Any())
                return BadRequest("Invalid request data");

            var chatRoom = await _context.ChatRooms.FindAsync(chatRoomId);
            if (chatRoom == null)
                return NotFound();

            foreach (var userId in request.UserIds)
            {
                if (!await _context.ChatRoomUsers.AnyAsync(cru => cru.ChatRoomId == chatRoomId && cru.UserId == userId))
                {
                    _context.ChatRoomUsers.Add(new ChatRoomUser
                    {
                        ChatRoomId = chatRoomId,
                        UserId = userId
                    });
                }
            }

            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
