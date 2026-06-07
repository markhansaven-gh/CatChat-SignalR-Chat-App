using CatChat.Server.Models;

namespace CatChat.Server.DTOs
{
    
    public class ProfileDTO
    {
        
        public string Email { get; set; }
        public string LoginAlias { get; set; }
        public string LoginPasswordStr { get; set; }
        public GenderSelect Gender { get; set; }
        public int ProfilePicId { get; set; }

    }

}