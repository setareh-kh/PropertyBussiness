using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PropertyBusiness.Dtos;
using PropertyBusiness.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace PropertyBusiness.Repositories
{
    public class UserRepository:IUserRepository
    {
        private readonly SqlContext _sqlContext;
    
        public UserRepository(SqlContext context)
        {
            _sqlContext = context;
        }
        public async Task<User> AddAsync(string email)
        {
            User user = new User
            {
                Email = email,
                VerifyCode = GenerateCode(),
                ExpireCode = DateTime.UtcNow.AddMinutes(3),
                CreatedAt = DateTime.UtcNow
            };
            await _sqlContext.Users.AddAsync(user);
            await _sqlContext.SaveChangesAsync();
            return user;
        }
        public async Task<User?> GetByEmailAsync(string email)
        {
            User? user = await _sqlContext.Users.FirstOrDefaultAsync(u => u.Email == email);
            return user;
        }
        public async Task<User?> GetByIdAsync(int id)
        {
            User? user = await _sqlContext.Users.FirstOrDefaultAsync(u => u.Id == id);
            return user;
        }

        public async Task<bool> UpdateAsync(string email, string newEmail)
        {
            User? user = await GetByEmailAsync(email);
            if (user != null)
            {
                user.Email = newEmail;
                await _sqlContext.SaveChangesAsync();
                return true;
            }
            else return false;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            User? user = await _sqlContext.Users.FindAsync(id);
            if (user != null)
            {
                _sqlContext.Remove(user);
                await _sqlContext.SaveChangesAsync();
                return true;
            }
            else return false;
        }
        public async Task<List<User>> GetAllAsync()
        {
            var users = await _sqlContext.Users.ToListAsync();
            return users;
        }
        private async Task<bool> VerificationAsync(int id, string verifyCode)
        {
            return await _sqlContext.Users.AnyAsync
                                (u => u.Id == id &&
                                u.VerifyCode == verifyCode &&
                                u.ExpireCode > DateTime.UtcNow);

        }
        private async Task<User?> UpdateVerifyCodeAsync(string email)
        {
            var user = await GetByEmailAsync(email);

            if (user == null)
                return null;

            user.VerifyCode = GenerateCode();
            user.ExpireCode = DateTime.UtcNow.AddMinutes(3);
            user.UpdateCode=DateTime.UtcNow;

            await _sqlContext.SaveChangesAsync();

            return user;
        }

        private string GenerateCode()
        {
            return RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        }


    }
}