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
            // Pull the raw string key out of configuration and convert it to bytes
            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        }

        public string CreateToken(Profile profile)
        {
            // Claims are facts about the user embedded securely inside the token payload
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, profile.Id.ToString()),
                new Claim(ClaimTypes.Name, profile.LoginAlias),
                new Claim(ClaimTypes.Email, profile.Email)
            };

            // Sign the token using our secret key and the secure SHA-512 cryptographic algorithm
            var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha512Signature);

            // Describe what goes inside the token envelope
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(7), // Token lasts 7 days before requiring relogin
                SigningCredentials = creds,
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            // Serialize the token object into a clean, portable encrypted string
            return tokenHandler.WriteToken(token);
        }
    }
}