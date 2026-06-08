using Microsoft.AspNetCore.Identity;
using CatChat.Server.DTOs;
using CatChat.Server.Models;

namespace CatChat.Server.Services
{
    public interface IPasswordService
    {
        string HashPassword(Profile profile, string password);

        bool VerifyPassword(
            Profile profile,
            string hashedPassword,
            string providedPassword
        );
    }

    public class PasswordService : IPasswordService
    {
        private readonly PasswordHasher<Profile> _passwordHasher;

        public PasswordService()
        {
            _passwordHasher = new PasswordHasher<Profile>();
        }

        public string HashPassword(Profile profile, string password)
        {
            return _passwordHasher.HashPassword(profile, password);
        }

        public bool VerifyPassword(
            Profile profile,
            string hashedPassword,
            string providedPassword)
        {
            PasswordVerificationResult result =
                _passwordHasher.VerifyHashedPassword(
                    profile,
                    hashedPassword,
                    providedPassword
                );

            return result == PasswordVerificationResult.Success;
        }
    }
}