using PropertyBusiness.Dtos;
using PropertyBusiness.Models;

namespace PropertyBusiness.Repositories
{
    public interface IOfficeRepository
    {
        /// <summary>
        /// use this function to Add a Office to database
        /// </summary>
        /// <param name="addOfficeDto"></param>
        /// <returns>Office</returns>
        Task<Office> AddAsync(AddOfficeDto addOfficeDto);
        /// <summary>
        /// use this function to get office by id from database
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Office or null</returns>
        Task<Office?> GetByIdAsync(int id);
        /// <summary>
        /// use this function to Update office in database
        /// </summary>
        /// <param name="id"></param>
        /// <param name="updateOfficeDto"></param>
        /// <returns>bool</returns>
        Task<bool> UpdateAsync(int id, UpdateOfficeDto updateOfficeDto);
        /// <summary>
        /// use this function to remove the office from database by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns> bool </returns>
        Task<bool> DeleteAsync(int id);
        /// <summary>
        /// use this function to get all of offices from database
        /// </summary>
        /// <returns>List<Office></returns>
        Task<List<Office>?> GetAllAsync();
        

    }
}