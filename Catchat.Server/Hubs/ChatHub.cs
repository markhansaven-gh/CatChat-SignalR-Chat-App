using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using CatChat.Server.Data;
using CatChat.Server.Models;
using System.Security.Claims;

namespace CatChat.Server.Hubs
{
    [Authorize] // Guard stands at the door: rejects anyone missing a valid JWT token
    public class ChatHub : Hub
    {
        private readonly CatChatDbContext _context;

        public ChatHub(CatChatDbContext context)
        {
            _context = context;
        }

        // 1. Called by the Angular frontend as soon as a user clicks into a room
        public async Task JoinRoom(Guid chatRoomId)
        {
            // Places this specific client connection into an isolated channel named after the room's unique GUID
            await Groups.AddToGroupAsync(Context.ConnectionId, chatRoomId.ToString());
        }

        // 2. Called when a user exits a room or switches channels
        public async Task LeaveRoom(Guid chatRoomId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, chatRoomId.ToString());
        }

        // 3. The primary engine method for sending and persisting live messages
        public async Task SendMessageToRoom(Guid chatRoomId, string messageText)
        {
            // Pull the username from the token's standard Name claim
            string username = Context.User?.Identity?.Name ?? "AnonymousCat";
            
            // Extract the unique Guid string from the token claims
            string? userIdClaim = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out Guid profileId))
            {
                throw new HubException("Invalid user context inside token payload.");
            }

            // Create the entity matching your database schema
            ChatMessage newMsg = new ChatMessage
            {
                Id           = Guid.NewGuid(),
                ChatRoomId   = chatRoomId,
                ProfileId    = profileId,
                DateTimeSent = DateTime.UtcNow,
                Message      = messageText
            };

            // Persist directly to SQL Server for data history
            await _context.ChatMessages.AddAsync(newMsg);
            await _context.SaveChangesAsync();

            // Broadcast out across the websocket channel EXCLUSIVELY to cats listening in this specific room
            await Clients.Group(chatRoomId.ToString()).SendAsync(
                "ReceiveMessage", 
                username, 
                messageText, 
                newMsg.DateTimeSent, 
                chatRoomId
            );
        }
    }
}