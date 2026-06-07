using CatChat.Server.Models;

namespace CatChat.Server.DTOs
{
    
    public class ProfileResponseDTO
    {
        
        public string Email { get; set; }
        public string LoginAlias { get; set; }
        public GenderSelect Gender { get; set; }
        public int ProfilePicId { get; set; }

    }

}