using System;
using System.ComponentModel.DataAnnotations;
using TypeGen.Core.TypeAnnotations;

namespace CatChat.Server.Models { 

	[ExportTsClass]
	public class ChatMessage { 
		
		[Key]
		public Guid Id { get; set; } = Guid.NewGuid();	// Primary Key
		
		public Guid ChatRoomId { get; set; }			// Relational Key
		
		public Guid ProfileId { get; set; } 			// Relational Key
		
		public DateTime DateTimeSent { get; set; } = DateTime.UtcNow;
		
		[Required]
		[MaxLength(1000)]
		public string Message { get; set; } = String.Empty;
		
	}

}