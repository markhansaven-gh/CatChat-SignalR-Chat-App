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
    public class ProfileController : ControllerBase
    {
        
        private readonly CatChatDbContext _context;
        private readonly IPasswordService _passwordService;

        public ProfileController(CatChatDbContext context, IPasswordService passwordService)
        {
            _context            = context;
            _passwordService    = passwordService;
        }

        // Create
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProfileDTO profileCreateDTO)
        {
            
            Console.WriteLine($"{profileCreateDTO.Email} -> {profileCreateDTO.FavoriteFoodId}");

            Profile newProfile = new Profile();

            newProfile.Id               = Guid.NewGuid();
            newProfile.Email            = profileCreateDTO.Email;
            newProfile.LoginAlias       = profileCreateDTO.LoginAlias;
            newProfile.Gender           = profileCreateDTO.Gender;
            newProfile.ProfilePicId     = profileCreateDTO.ProfilePicId;
            newProfile.FavoriteFoodId   = profileCreateDTO.FavoriteFoodId;
            newProfile.Saying           = profileCreateDTO.Saying;

            // Hash that password string:
            newProfile.LoginPassword    = _passwordService.HashPassword(newProfile, profileCreateDTO.LoginPasswordStr);

            await _context.Profiles.AddAsync(newProfile);

            await _context.SaveChangesAsync();

            ProfileResponseDTO profileResponseDTO = new ProfileResponseDTO() { 
                Email               = newProfile.Email,
                LoginAlias          = newProfile.LoginAlias,
                Gender              = newProfile.Gender,
                ProfilePicId        = newProfile.ProfilePicId,
                FavoriteFoodId      = newProfile.FavoriteFoodId,
                Saying              = newProfile.Saying
            };

            return Ok(profileResponseDTO);

        }

 

        // Read One
        [HttpGet("{id}")]
        public async Task<IActionResult> ReadOne(Guid id)
        {
            Profile? profile = await _context.Profiles.FirstOrDefaultAsync(p => p.Id == id);
        
            if (profile == null)
            {
                return NotFound();
            }

            ProfileResponseDTO profileResponseDTO = new ProfileResponseDTO() { 
                Email = profile.Email,
                LoginAlias = profile.LoginAlias,
                Gender = profile.Gender,
                ProfilePicId = profile.ProfilePicId
            };

            return Ok(profileResponseDTO);
        }

        // Read All
        [HttpGet]
        public async Task<IActionResult> ReadAll()
        {
            List<Profile> profiles = await _context.Profiles.ToListAsync();


            List<ProfileResponseDTO> profileResponseDTOList = 
                new List<ProfileResponseDTO>();
            foreach (Profile profile in profiles)
            {
                ProfileResponseDTO profileResponseDTO = new ProfileResponseDTO()
                {
                    Email           = profile.Email,
                    LoginAlias      = profile.LoginAlias,
                    Gender          = profile.Gender,
                    ProfilePicId    = profile.ProfilePicId    
                };

                profileResponseDTOList.Add(profileResponseDTO);
            }

            return Ok(profileResponseDTOList);
        }

        // Update
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ProfileDTO profUpdatedDTO)
        {
            Profile? profileToChange = await _context.Profiles.FirstOrDefaultAsync(p => p.Id == id);

            if (profileToChange == null)
            {
                return NotFound();
            }

            profileToChange.Email           = profUpdatedDTO.Email;
            profileToChange.LoginAlias      = profUpdatedDTO.LoginAlias;
            profileToChange.Gender          = profUpdatedDTO.Gender;
            profileToChange.ProfilePicId    = profUpdatedDTO.ProfilePicId;
        
            // Then password if necessary:
            profileToChange.LoginPassword   = _passwordService.HashPassword(profileToChange, profUpdatedDTO.LoginPasswordStr);

            await _context.SaveChangesAsync();

            ProfileResponseDTO profileResponseDTO = new ProfileResponseDTO()
            {
                Email = profUpdatedDTO.Email,
                LoginAlias = profUpdatedDTO.LoginAlias,
                Gender = profUpdatedDTO.Gender,
                ProfilePicId = profUpdatedDTO.ProfilePicId
            };

            return Ok(profileResponseDTO);

        }

        // Delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            Profile? profileToDelete = await _context.Profiles.FirstOrDefaultAsync(p => p.Id == id);

            if (profileToDelete == null)
            {
                return NotFound();
            }

            _context.Profiles.Remove(profileToDelete);

            await _context.SaveChangesAsync();

            return Ok();
        }

    }

}