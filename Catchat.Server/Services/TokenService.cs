using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CatChat.Server.Models;
using Microsoft.IdentityModel.Tokens;

namespace CatChat.Server.Services
{
    public interface ITokenService
    {
        string CreateToken(Profile profile);
    }

    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;
        private readonly SymmetricSecurityKey _key;

        public TokenService(IConfiguration config)
        {
            _config = config;
            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        }

        public string CreateToken(Profile profile)
        {


            // We need to store this as well into the JWT token!! -> profile.ProfilePicId, it's a GUID!

            // Claims are facts about the user embedded securely inside the token payload
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, profile.Id.ToString()),
                new Claim(ClaimTypes.Name, profile.LoginAlias),
                new Claim(ClaimTypes.Email, profile.Email),
                new Claim("profile_pic_id", profile.ProfilePicId.ToString())
            };

            var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(7), 
                SigningCredentials = creds,
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}