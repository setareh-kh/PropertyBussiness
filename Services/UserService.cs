using System.Security.Cryptography;
using PropertyBusiness.Models;
using PropertyBusiness.Repositories;

namespace PropertyBusiness.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;
        public UserService(IUserRepository userRepository, IEmailService emailService)
        {
            _userRepository = userRepository;
            _emailService = emailService;

        }
        //Use Case: Register
        public async Task<User> RegisterAsync(string email)
        {
            var existingUser = await _userRepository.GetByEmailAsync(email);

            if (existingUser != null)
                throw new Exception("Email already exists.");

            var now = DateTime.UtcNow;

            var user = new User
            {
                Email = email,
                VerifyCode = GenerateCode(),
                ExpireCode = now.AddMinutes(3),
                UpdateCode = now,
                CreatedAt = now,
                IsEmailVerified = false
            };
            await _userRepository.AddAsync(user);
            await _emailService.SendVerificationEmailAsync(user.Email, user.VerifyCode);
            return user;
        }
        private string GenerateCode()
        {
            return RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        }
        //Use Case: Verify Email
        public async Task<bool> VerifyEmailAsync(int userId, string verifyCode)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return false;
            if (user.IsEmailVerified)
                return true;
            if (user.VerifyCode != verifyCode)
                return false;
            if (user.ExpireCode <= DateTime.UtcNow)
                return false;
            user.IsEmailVerified = true;
            await _userRepository.UpdateAsync(user);
            return true;
        }
        //Use Case: Select User Type
        public async Task<User> SelectUserTypeAsync(int userId, UserType type)
        {
            // Implementation for selecting user type
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new Exception("User not found.");

            user.Type = type;
            await _userRepository.UpdateAsync(user);
            return user;
        }
    }
}