using CatChat.Server.Models;

namespace CatChat.Server.DTOs
{
    
    public class ProfileDTO
    {
        
        public string Email { get; set; } = String.Empty;
        public string LoginAlias { get; set; } = String.Empty;
        public string LoginPasswordStr { get; set; } = String.Empty;
        public GenderSelect Gender { get; set; }
        public int ProfilePicId { get; set; } // Foreign Key

        public int FavoriteFoodId { get; set; } // Foreign Key

        public string Saying { get; set; } = String.Empty;

    }

}