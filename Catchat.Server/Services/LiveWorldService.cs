using System.Collections.Concurrent;

namespace CatChat.Server.Services
{
    public class LiveCat
    {
        public string ConnectionId { get; set; } = null!;
        public string Name { get; set; } = null!;
        public Guid? chatRoomImInsideId { get; set; } = null!;
    }

    public class LiveChatRoom
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PNGFilePath { get; set; } = string.Empty;
        public int MaxCatsAllowed { get; set; }
        public ConcurrentDictionary<string, LiveCat> CatsInRoom { get; set; } = new();
    }

    public class GameWorld
    {
        public ConcurrentDictionary<string, LiveCat> CatsOnline { get; set; } = new();
        public ConcurrentDictionary<Guid, LiveChatRoom> ActiveRooms { get; set; } = new();

        public void AddCatToRoom(Guid roomId, LiveCat newCat)
        {
            // Only add the cat if the room already exists in the permanent world
            if (ActiveRooms.TryGetValue(roomId, out var room))
            {
                room.CatsInRoom.TryAdd(newCat.ConnectionId, newCat);
            }
        }

        public void RemoveCat(Guid roomId, string connectionId)
        {
            if (ActiveRooms.TryGetValue(roomId, out var room))
            {
                room.CatsInRoom.TryRemove(connectionId, out _);
                // Room is no longer destroyed here. It lives forever!
            }
        }

        public void PrintWorldState(string? actionHeader)
        {
            Console.WriteLine("\n=========================================");
            Console.WriteLine(actionHeader);
            Console.WriteLine("--- CURRENT LIVE WORLD STATE ---");
            
            foreach (var room in ActiveRooms)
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