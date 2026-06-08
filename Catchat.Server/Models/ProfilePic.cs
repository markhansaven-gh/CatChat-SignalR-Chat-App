using System;
using System.ComponentModel.DataAnnotations;
using TypeGen.Core.TypeAnnotations;

namespace CatChat.Server.Models
{

	public class ProfilePic { 
	
		[Key]
		public int Id { get; set; }	// Primary Key
        public GenderSelect Gender { get; set; } = GenderSelect.Male;
		
		[Required, MaxLength(255)]
		public string PNGFilePath { get; set; } = String.Empty;
	
	}

}