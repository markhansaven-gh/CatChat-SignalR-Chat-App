// CatChat.Server.DTOs/ChatRoomLiveDTO.cs
namespace CatChat.Server.DTOs
{
    public class ChatRoomLiveDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PNGFilePath { get; set; } = string.Empty;
        public int MaxCatsAllowed { get; set; }
        public int CurrentCount { get; set; } // This is what the frontend needs!
    }
}