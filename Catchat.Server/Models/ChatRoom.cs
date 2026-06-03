using System;
using System.ComponentModel.DataAnnotations;
using TypeGen.Core.TypeAnnotations;

namespace CatChat.Server.Models { 

	[ExportTsClass]
    public class ChatRoom { 
	
		[Key]
		public Guid Id { get; set; } 						// Primary Key
		
		[Required]
		[MaxLength(255)]
		public string Name { get; set; } = String.Empty;
		
		public int ChatRoomLobbyPicId { get; set; } 			// Relational Key
		public int MaxCatsAllowed { get; set; }
		
	}

}