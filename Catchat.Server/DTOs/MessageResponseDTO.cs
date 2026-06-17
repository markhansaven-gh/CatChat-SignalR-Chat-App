using System;

namespace CatChat.Server.DTOs
{
    public class MessageResponseDTO
    {
        public Guid MessageId { get; set; }
        public Guid ChatRoomId { get; set; }
        public string SendingAlias { get; set; } = string.Empty;
        public string MessageText { get; set; } = string.Empty;
        public DateTime DateTimeSent { get; set; }
        public int ProfilePicId { get; set; }
    }
}