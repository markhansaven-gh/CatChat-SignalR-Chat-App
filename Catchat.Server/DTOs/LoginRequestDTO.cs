using CatChat.Server.Models;

namespace CatChat.Server.DTOs
{
    
    public class LoginRequestDTO
    {
        
        public string LoginAlias { get; set; } = String.Empty;
        public string LoginPasswordStr { get; set; } = String.Empty;

    }

}