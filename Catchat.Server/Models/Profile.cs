using System;
using System.ComponentModel.DataAnnotations;
using TypeGen.Core.TypeAnnotations;

namespace CatChat.Server.Models { 

	[ExportTsEnum]
    public enum GenderSelect { Male, Female }

	[ExportTsClass]
	public class Profile { 
		
		[Key]
		public Guid Id { get; set; } = Guid.NewGuid();		// Primary Key
		
		[Required]
		[MaxLength(255)]
		public string LoginAlias { get; set; } = String.Empty;
		
		[Required]
		[MaxLength(255)]
		public string LoginPassword { get; set; } = String.Empty;
		
		[Required]
		[MaxLength(255)]
		public string Email { get; set; } = String.Empty;
		
		public GenderSelect Gender { get; set; } = GenderSelect.Male;
		
		public int ProfilePicId { get; set; } 				// Relational Key
		public int FavoriteFoodId { get; set; } 			// Relational Key
		
	}
	
}