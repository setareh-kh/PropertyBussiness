using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PropertyBusiness.Dtos;
using PropertyBusiness.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace PropertyBusiness.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly SqlContext _sqlContext;

        public UserRepository(SqlContext context)
        {
            _sqlContext = context;
        }
        public async Task<User> AddAsync(User user)
        {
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

        public async Task<bool> UpdateAsync(User user)
        {
            await _sqlContext.SaveChangesAsync();
            return true;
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



    }
}