using PropertyBusiness.Dtos;
using PropertyBusiness.Models;

namespace PropertyBusiness.Repositories
{
    public interface IPersonRepository
    {
        /// <summary>
        /// use this function to Add a person to database
        /// </summary>
        /// <param name="addPersonDto"></param>
        /// <returns>Person</returns>
         Task<Person> AddAsync(Person person);
        /// <summary>
        /// use this function to get person by id from database
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Person</returns>
        Task<Person?> GetByIdAsync(int id);
        /// <summary>
        /// use this function to get person by userid from database
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<Person?> GetByUserIdAsync(int userId);
        /// <summary>
        /// use this function to Update person in database
        /// </summary>
        /// <param name="id"></param>
        /// <param name="updatePersonDto"></param>
        /// <returns>bool</returns>
        Task<bool> UpdateAsync(int id, UpdatePersonDto updatePersonDto);
        /// <summary>
        /// use this function to remove the person from database by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>bool</returns>
        Task<bool> DeleteAsync(int id);
        /// <summary>
        /// use this function to get all of persons from database
        /// </summary>
        /// <returns>List<Person></returns>
        Task<List<Person>?> GetAllAsync();
    }
}

