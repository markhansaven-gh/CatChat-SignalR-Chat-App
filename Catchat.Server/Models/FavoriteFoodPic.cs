using System;
using System.ComponentModel.DataAnnotations;
using TypeGen.Core.TypeAnnotations;

namespace CatChat.Server.Models
{
    
	[ExportTsClass]
    public class FavoriteFoodPic { 
	
		[Key]
		public int Id { get; set; }							// Primary Key
		public int Index { get; set; }
	}

}