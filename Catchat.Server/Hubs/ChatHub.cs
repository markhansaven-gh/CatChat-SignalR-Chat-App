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
    [Authorize] // Reject no good JWT tokens, part of the JWT package for ASP.NET Core for user login.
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

        public override async Task OnConnectedAsync()
        {
            string username = Context.User?.Identity?.Name ?? "AnonymousCat";

            LiveCat newCat = new LiveCat()
            {
                ConnectionId = Context.ConnectionId,
                Name = username,
                chatRoomImInsideId = null
            };

            _gameWorld.CatsOnline.TryAdd(Context.ConnectionId, newCat);

            Console.WriteLine($"newCat Connection Established: {newCat.ConnectionId} , {newCat.Name} , {newCat.chatRoomImInsideId}");

            _gameWorld.PrintWorldState($"newCat Connection Established!");

            await base.OnConnectedAsync();
        }

        public async Task JoinRoom(Guid chatRoomId)
        {
            if (_gameWorld.CatsOnline.TryGetValue(Context.ConnectionId, out var cat)) {
                cat.chatRoomImInsideId = chatRoomId;

                await Groups.AddToGroupAsync(Context.ConnectionId, chatRoomId.ToString());
                _gameWorld.AddCatToRoom(chatRoomId, cat);

                _gameWorld.PrintWorldState($"[➕ UPDATED] {cat.Name} joined Room {chatRoomId}");
            } else
            {
                throw new HubException("User session not found in global registry!");
            }
        }

        // 2. Called when a user exits a room or switches channels
        public async Task LeaveRoom(Guid chatRoomId)
        {
            if (_gameWorld.CatsOnline.TryGetValue(Context.ConnectionId, out var cat))
            {
                cat.chatRoomImInsideId = null;

                await Groups.RemoveFromGroupAsync(Context.ConnectionId, chatRoomId.ToString());
                _gameWorld.RemoveCat(chatRoomId,Context.ConnectionId);

                _gameWorld.PrintWorldState($"[➕ UPDATED] {cat.Name} left Room {chatRoomId}");
            } else
            {
                throw new HubException("User session not found in global registry!");
            }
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

            _gameWorld.PrintWorldState($"[🔌 DISCONNECTED] {catName} dropped their connection");

            await base.OnDisconnectedAsync(exception);
        }



        public async Task SendMessageToRoom(Guid chatRoomId, string messageText)
        {
            string username = Context.User?.Identity?.Name ?? "AnonymousCat";
            
            string? userIdClaim = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out Guid profileId))
            {
                throw new HubException("Invalid user context inside token payload.");
            }

            string? picIdClaim = Context.User?.FindFirst("profile_pic_id")?.Value;
            int profilePicId = int.TryParse(picIdClaim, out int picId) ? picId : 1;

            ChatMessage newMsg = new ChatMessage
            {
                Id           = Guid.NewGuid(),
                ChatRoomId   = chatRoomId,
                ProfileId    = profileId,
                ProfilePicId = profilePicId,
                DateTimeSent = DateTime.UtcNow,
                Message      = messageText
            };

            await _dbContext.ChatMessages.AddAsync(newMsg);
            await _dbContext.SaveChangesAsync();

            var broadcastPayload = new
            {
                messageId = newMsg.Id,
                chatRoomId = chatRoomId,
                sendingAlias = username,
                messageText = messageText,
                dateTimeSent = newMsg.DateTimeSent,
                profilePicId = profilePicId
            };


            await Clients.Group(chatRoomId.ToString()).SendAsync("ReceiveMessage", broadcastPayload);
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

        public async Task GetMessagesFromRoom(Guid roomId)
        {
            
        }

    }
}