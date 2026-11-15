using Microsoft.AspNetCore.Identity;
using ProductApi.Dtos;
using ProductApi.Interfaces;
using ProductApi.Models;

namespace ProductApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly PasswordHasher<AppUser> _passwordHasher;
        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
            _passwordHasher = new PasswordHasher<AppUser>();
        }
        public async Task RegisterAsync(RegisterDto dto)
        {
            var existingUser = await _userRepository.GetByEmailAsync(dto.Email);
            if(existingUser != null)
            {
                throw new InvalidOperationException("Email is already registerd.");
            }
            var user = new AppUser
            {
                Email = dto.Email.Trim().ToLowerInvariant(),
                Role = "User"
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);
            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

        }

        

        public async Task<AppUser?> ValidateCredentialsAsync(LoginDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            var user = await _userRepository.GetByEmailAsync(email);
            if(user == null)
            {
                return null;
            }
            var result = _passwordHasher.VerifyHashedPassword(
                user, 
                user.PasswordHash, 
                dto.Password);
            if(result == PasswordVerificationResult.Failed)
            {
                return null;
            }
            return user;
        }
    }
}
