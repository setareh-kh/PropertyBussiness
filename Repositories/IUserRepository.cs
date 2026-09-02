using PropertyBusiness.Dtos;
using PropertyBusiness.Models;

namespace PropertyBusiness.Repositories
{
    public interface IUserRepository
    {
       /// <summary>
       /// use this function to Add a user to database
       /// </summary>
       /// <param name="user"></param>
       /// <returns>User</returns>
        Task<User> AddAsync(User user);
        /// <summary>
        /// use this function to get user by email from database
        /// </summary>
        /// <param name="email"></param>
        /// <returns>User</returns>
        Task<User?> GetByEmailAsync(string email);
        /// <summary>
        /// use this function to get user by id from database
        /// </summary>
        /// <param name="id"></param>
        /// <returns>User?</returns>
        Task<User?> GetByIdAsync(int id);
        /// <summary>
        /// use this function to Update user in database
        /// </summary>
        /// <param name="user"></param>
        /// <returns>True ore False</returns>
       Task<bool> UpdateAsync(User user);
        /// <summary>
        /// use this function to remove the user from database by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>True ore False</returns>
        Task<bool> DeleteAsync(int id);
        /// <summary>
        ///  use this function to get all of users from database
        /// </summary>
        /// <returns></returns>
        Task<List<User>> GetAllAsync();

    }
}