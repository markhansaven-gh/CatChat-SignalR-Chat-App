using Microsoft.AspNetCore.Mvc;
using CatChat.Server.Data;
using CatChat.Server.Models;
using CatChat.Server.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CatChat.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatRoomController : ControllerBase
    {
        private readonly CatChatDbContext _context;

        public ChatRoomController(CatChatDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ChatRoomDTO chatRoomDTO)
        {
            if (chatRoomDTO.PasswordToCreate != "admin")
            {
                return Unauthorized("You are not an administrator!");
            }

            ChatRoom? chatRoomExists = await _context.ChatRooms
                .FirstOrDefaultAsync(c => c.Name == chatRoomDTO.Name);

            if (chatRoomExists != null)
            {
                return Conflict($"Chat Room with name of '{chatRoomDTO.Name}' already exists! Can't create!");
            }

            // Map DTO values to the database Entity model
            ChatRoom newChatRoom = new ChatRoom()
            {
                Id = Guid.NewGuid(),
                Name = chatRoomDTO.Name,
                PNGFilePath = chatRoomDTO.PNGFilePath, // Fixed: Swapped Id for string path
                MaxCatsAllowed = chatRoomDTO.MaxCatsAllowed
            };

            await _context.ChatRooms.AddAsync(newChatRoom);
            await _context.SaveChangesAsync();

            // Map back to DTO for the return payload
            ChatRoomDTO chatRoomResponseDTO = new ChatRoomDTO()
            {
                Name = newChatRoom.Name,
                PNGFilePath = newChatRoom.PNGFilePath, // Fixed: Swapped Id for string path
                MaxCatsAllowed = newChatRoom.MaxCatsAllowed
            };
            
            return Ok(chatRoomResponseDTO);
        }
    }
}