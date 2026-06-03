using System;
using System.ComponentModel.DataAnnotations;
using TypeGen.Core.TypeAnnotations;

namespace CatChat.Server.Models
{

	[ExportTsClass]
	public class ProfilePic { 
	
		[Key]
		public int Id { get; set; }	// Primary Key
        public GenderSelect Gender { get; set; } = GenderSelect.Male;
		public int Index { get; set; }
	
	}

}