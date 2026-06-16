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
        private readonly CatChatDbContext _dbContext;

        public MessagesController(CatChatDbContext catChatDbContext)
        {
            _dbContext = catChatDbContext;
        }

        // [HttpPost("room/SendMessage")]                              //  Guid catId, Guid chatRoomId
        // public async Task<IActionResult> SendNewMessage([FromBody] NewMessageDTO newMessageDTO)
        // {
        //     Console.WriteLine("Send message to backend here");

        //     return Ok();
        // }

        // GET: api/messages/room/00000000-0000-0000-0000-000000000000
        [HttpGet("room/{chatRoomId}")]
        public async Task<IActionResult> GetChatRoomMessages(Guid chatRoomId)
        {
            Console.WriteLine("Get Chat Messages Here...");

            List<MessageResponseDTO>? messageResponseDTOs = await _dbContext.ChatMessages
                .Where(m => m.ChatRoomId == chatRoomId)
                .OrderByDescending(m => m.DateTimeSent)
                .Take(50)
                .Reverse()
                .Join(_dbContext.Profiles,
                    message => message.ProfileId, // True Foreign Key
                    profile => profile.Id,        // Primary Key
                    (message, profile) => new MessageResponseDTO
                    {
                        MessageId = message.Id,
                        ChatRoomId = message.ChatRoomId,
                        SendingAlias = profile.LoginAlias,
                        MessageText = message.Message,
                        DateTimeSent = message.DateTimeSent
                    })
                .ToListAsync();

            Console.WriteLine($"Messages found ->: {messageResponseDTOs.Count}");

            foreach (MessageResponseDTO messageResponseDTO in messageResponseDTOs)
            {
                Console.WriteLine($"Message: {messageResponseDTO.MessageText} -> Sent: {messageResponseDTO.DateTimeSent}");
            }

            return Ok(messageResponseDTOs);
        }
    }
}