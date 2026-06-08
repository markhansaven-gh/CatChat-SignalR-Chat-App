using System.ComponentModel.DataAnnotations;

namespace CatChat.Server.DTOs
{
    public class ChatRoomDTO
    {
        [Required(ErrorMessage = "Chat room name is required.")]
        [StringLength(255, MinimumLength = 1, ErrorMessage = "Name must be between 1 and 255 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(255, MinimumLength = 1, ErrorMessage = "Invalid PNGFilePath!")]
        public string PNGFilePath { get; set; } = String.Empty;

        [Required]
        [Range(1, 100, ErrorMessage = "Max cats allowed must be between 1 and 100.")]
        public int MaxCatsAllowed { get; set; }

        public string PasswordToCreate { get; set; } = String.Empty;
    }
}