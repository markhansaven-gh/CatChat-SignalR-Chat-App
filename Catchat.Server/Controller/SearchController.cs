

using Microsoft.AspNetCore.Mvc;
using CatChat.Server.Models;
using CatChat.Server.DTOs;
using CatChat.Server.Data;
using Microsoft.EntityFrameworkCore;

namespace CatChat.Server.Controllers
{
    
        [ApiController]
        [Route("api/[controller]")]
        public class SearchAliasController : ControllerBase { 

            private readonly CatChatDbContext _context; 

            public SearchAliasController(CatChatDbContext context)
            {
                _context = context;
            }

            // Read One By LoginAlias
            [HttpGet("{loginalias}")]
            public async Task<IActionResult> ReadByLoginAlias(string loginalias)
            {
                Profile? profile = await _context.Profiles.FirstOrDefaultAsync(p => p.LoginAlias == loginalias);

                if (profile == null)
                {
                    return NotFound();
                }

                ProfileResponseDTO profileResponseDTO = new ProfileResponseDTO()
                {
                    Email = profile.Email,
                    LoginAlias = profile.LoginAlias,
                    Gender = profile.Gender, 
                    ProfilePicId = profile.ProfilePicId
                };

                return Ok(profileResponseDTO);
            }

        }

}

