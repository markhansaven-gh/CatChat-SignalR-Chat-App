using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using CatChat.Server.Data;
using CatChat.Server.DTOs;

namespace CatChat.Server.Controllers
{
    [Authorize] // Locks the door: requires a valid JWT Bearer token header
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private readonly CatChatDbContext _context;

        public MessagesController(CatChatDbContext context)
        {
            _context = context;
        }

        // GET: api/messages/room/00000000-0000-0000-0000-000000000000
        [HttpGet("room/{chatRoomId}")]
        public async Task<IActionResult> GetRoomHistory(Guid chatRoomId)
        {
            // Fetch messages for this room, pull the latest 50, and explicitly join the Profiles table
            var history = await _context.ChatMessages
                .Where(m => m.ChatRoomId == chatRoomId)
                .OrderByDescending(m => m.DateTimeSent)
                .Take(50)
                .Reverse()
                .Join(_context.Profiles,
                    message => message.ProfileId, // True Foreign Key
                    profile => profile.Id,        // Primary Key
                    (message, profile) => new MessageResponseDTO
                    {
                        MessageId = message.Id,
                        SendingAlias = profile.LoginAlias,
                        MessageText = message.Message,
                        DateTimeSent = message.DateTimeSent
                    })
                .ToListAsync();

            return Ok(history);
        }
    }
}