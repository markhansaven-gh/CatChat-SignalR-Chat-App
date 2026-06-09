using Microsoft.EntityFrameworkCore;
using CatChat.Server.Models;
using CatChat.Server.Data;
using Microsoft.AspNetCore.Mvc;
using CatChat.Server.DTOs;
using CatChat.Server.Services;

namespace CatChat.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly CatChatDbContext _context;
        private readonly IPasswordService _passwordService;
        private readonly ITokenService _tokenService; // Add service property

        // Inject ITokenService right into the constructor
        public AuthController(CatChatDbContext context, IPasswordService passwordService, ITokenService tokenService)
        {
            _context = context;
            _passwordService = passwordService;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO loginRequestDTO)
        {
            Profile? profile = await _context.Profiles.FirstOrDefaultAsync(p => p.LoginAlias == loginRequestDTO.LoginAlias);

            if (profile == null)
            {
                return Unauthorized("Invalid Alias or Password.");
            }

            bool isValidPassword = _passwordService.VerifyPassword(
                profile, 
                profile.LoginPassword, 
                loginRequestDTO.LoginPasswordStr
            );
            
            if (isValidPassword == false)
            {
                return Unauthorized("Invalid Alias or Password.");
            }

            string tokenString = _tokenService.CreateToken(profile);

            LoginResponseDTO loginResponseDTO = new LoginResponseDTO()
            {
                Id = profile.Id,
                LoginAlias = profile.LoginAlias,
                Email = profile.Email,
                Token = tokenString
            };

            return Ok(loginResponseDTO);
        }


        
    }
}