using System;
using System.ComponentModel.DataAnnotations;
using TypeGen.Core.TypeAnnotations;

namespace CatChat.Server.Models { 

    [ExportTsClass]
    public class ChatRoomLobbyPic { 
	
		[Key]
		public int Id { get; set; }		// Primary Key
		
        [Required]
        [MaxLength(255)]
        public string Name { get; set; } = String.Empty; // <-- ADD THIS MISSING LINE

		public int Index { get; set; }
	
	}

}