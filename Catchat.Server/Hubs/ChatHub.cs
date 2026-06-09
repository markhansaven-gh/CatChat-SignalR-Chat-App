using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using CatChat.Server.Data;
using CatChat.Server.Models;
using System.Security.Claims;
using CatChat.Server.Services;
using CatChat.Server.DTOs;
using System.Collections.Concurrent;

namespace CatChat.Server.Hubs
{
    [Authorize] // Guard stands at the door: rejects anyone missing a valid JWT token
    public class ChatHub : Hub
    {
        private readonly CatChatDbContext _dbContext;
        private readonly GameWorld _gameWorld;

        public ChatHub(CatChatDbContext dbContext, GameWorld gameWorld)
        {
            _dbContext    = dbContext;
            _gameWorld    = gameWorld;
        }

        public class HubChatRoomDTO
        {
            public Guid Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string PNGFilePath { get; set; } = string.Empty;
            public int MaxCatsAllowed { get; set; }
            public ConcurrentDictionary<string, LiveCat> CatsInRoom { get; set; } = new();
        }

        // 1. Called by the Angular frontend as soon as a user clicks into a room
        public async Task JoinRoom(Guid chatRoomId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, chatRoomId.ToString());

            LiveCat newCat = new LiveCat
            {
                ConnectionId = Context.ConnectionId,
                Name = Context.User?.Identity?.Name ?? "AnonymousCat" // Typo fixed here!
            };

            _gameWorld.AddCatToRoom(chatRoomId, newCat);
            
            PrintWorldState($"[➕ ADDED] {newCat.Name} joined Room {chatRoomId}");
        }

        // 2. Called when a user exits a room or switches channels
        public async Task LeaveRoom(Guid chatRoomId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, chatRoomId.ToString());

            // Try to find the cat's name before we remove them so we can print it
            string catName = "Unknown Cat";
            if (_gameWorld.ActiveRooms.TryGetValue(chatRoomId, out var room) && 
                room.CatsInRoom.TryGetValue(Context.ConnectionId, out var leavingCat))
            {
                catName = leavingCat.Name;
            }

            _gameWorld.RemoveCat(chatRoomId, Context.ConnectionId);

            PrintWorldState($"[➖ REMOVED] {catName} left Room {chatRoomId}");
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            string catName = "Unknown Cat";

            // Sweep all permanent rooms to find the disconnecting cat and remove them
            foreach (var room in _gameWorld.ActiveRooms.Values)
            {
                if (room.CatsInRoom.TryRemove(Context.ConnectionId, out var disconnectedCat))
                {
                    catName = disconnectedCat.Name;
                }
            }

            PrintWorldState($"[🔌 DISCONNECTED] {catName} dropped their connection");

            await base.OnDisconnectedAsync(exception);
        }

        // 3. The primary engine method for sending and persisting live messages
        public async Task SendMessageToRoom(Guid chatRoomId, string messageText)
        {
            string username = Context.User?.Identity?.Name ?? "AnonymousCat";
            
            string? userIdClaim = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out Guid profileId))
            {
                throw new HubException("Invalid user context inside token payload.");
            }

            ChatMessage newMsg = new ChatMessage
            {
                Id           = Guid.NewGuid(),
                ChatRoomId   = chatRoomId,
                ProfileId    = profileId,
                DateTimeSent = DateTime.UtcNow,
                Message      = messageText
            };

            await _dbContext.ChatMessages.AddAsync(newMsg);
            await _dbContext.SaveChangesAsync();

            await Clients.Group(chatRoomId.ToString()).SendAsync(
                "ReceiveMessage", 
                username, 
                messageText, 
                newMsg.DateTimeSent, 
                chatRoomId
            );
        }

        public async Task<List<ChatRoomLiveDTO>> GetAvailableRooms()
        {

            KeyValuePair<Guid, Services.LiveChatRoom>[] gwChatRoomsDict = _gameWorld.ActiveRooms.ToArray();

            List<ChatRoomLiveDTO> chatRoomLiveDTOList = new List<ChatRoomLiveDTO>();
            
            foreach (KeyValuePair<Guid, Services.LiveChatRoom> gwChatRoomFromDict in gwChatRoomsDict)
            {
                Guid chatRoomGuid                   = gwChatRoomFromDict.Key;
                Services.LiveChatRoom chatRoomData = gwChatRoomFromDict.Value;

                ChatRoomLiveDTO chatRoomLiveDTO = new ChatRoomLiveDTO
                {
                    Id = chatRoomGuid,
                    Name = chatRoomData.Name,
                    PNGFilePath = chatRoomData.PNGFilePath,
                    MaxCatsAllowed = chatRoomData.MaxCatsAllowed,
                    CurrentCount = chatRoomData.CatsInRoom.Count
                };

                chatRoomLiveDTOList.Add(chatRoomLiveDTO);
            }

            return chatRoomLiveDTOList;
        }

        // --- HELPER METHOD TO VISUALIZE RAM STATE ---
        private void PrintWorldState(string actionHeader)
        {
            Console.WriteLine("\n=========================================");
            Console.WriteLine(actionHeader);
            Console.WriteLine("--- CURRENT LIVE WORLD STATE ---");
            
            foreach (var room in _gameWorld.ActiveRooms)
            {
                Console.WriteLine($"Room: {room.Key} | Total Cats: {room.Value.CatsInRoom.Count}");
                foreach (var cat in room.Value.CatsInRoom.Values)
                {
                    Console.WriteLine($"   -> {cat.Name} (ConnID: {cat.ConnectionId})");
                }
            }
            Console.WriteLine("=========================================\n");
        }
    }
}