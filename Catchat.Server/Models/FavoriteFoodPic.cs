using System;
using System.ComponentModel.DataAnnotations;

namespace CatChat.Server.Models
{
    public class FavoriteFoodPic 
    { 
        [Key]
        public int Id { get; set; } // Primary Key
        
        [Required, MaxLength(255)]
        public string Name { get; set; } = string.Empty;
        
        [Required, MaxLength(255)]
        public string Description { get; set; } = string.Empty;
		[Required, MaxLength(255)]
		public string PNGFilePath { get; set; } = string.Empty;
    }
}