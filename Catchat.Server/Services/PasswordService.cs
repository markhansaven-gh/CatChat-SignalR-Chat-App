using Microsoft.AspNetCore.Identity;
using CatChat.Server.DTOs;

namespace CatChat.Server.Services
{

    public interface IPasswordService
    {
        string HashPassword(ProfileDTO profileDTO, string password);

        bool VerifyPassword(
            ProfileDTO profileDTO,
            string hashedPassword,
            string providedPassword
        );
    }


    public class PasswordService : IPasswordService
    {

        private readonly PasswordHasher<ProfileDTO> _passwordHasher;

        public PasswordService()
        {
            _passwordHasher = new PasswordHasher<ProfileDTO>();
        }


        public string HashPassword(ProfileDTO profileDTO, string password)
        {
            return _passwordHasher.HashPassword(profileDTO, password);
        }


        public bool VerifyPassword(
            ProfileDTO profileDTO,
            string hashedPassword,
            string providedPassword)
        {

            PasswordVerificationResult result =
                _passwordHasher.VerifyHashedPassword(
                    profileDTO,
                    hashedPassword,
                    providedPassword
                );

            return result == PasswordVerificationResult.Success;
        }

    }

}