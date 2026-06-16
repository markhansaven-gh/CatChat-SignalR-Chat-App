using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CatChat.Server.Models { 

    public class ChatMessage { 
        
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();  // Primary Key
        
        public Guid ChatRoomId { get; set; }            // Relational Key
        
        public Guid ProfileId { get; set; }             // Foreign Key
        public int ProfilePicId { get; set; } 				// Foreign Key
        
        public DateTime DateTimeSent { get; set; } = DateTime.UtcNow;
        
        [Required]
        [MaxLength(1000)]
        public string Message { get; set; } = String.Empty;
        
    }

}