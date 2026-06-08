using CatChat.Server.Models;

namespace CatChat.Server.DTOs
{
    
    public class LoginResponseDTO
    {

        public Guid Id { get; set; }
        public string LoginAlias { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty; 
    }

}