using CatChat.Server.Models;

namespace CatChat.Server.DTOs
{
    
    public class ProfileResponseDTO
    {
        
        public string Email { get; set; } = String.Empty;
        public string LoginAlias { get; set; } = String.Empty;
        public GenderSelect Gender { get; set; }
        public int ProfilePicId { get; set; }

        public int FavoriteFoodId { get; set; }

        public string Saying { get; set; } = String.Empty;

    }

}