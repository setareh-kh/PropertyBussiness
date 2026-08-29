using PropertyBusiness.Dtos;
using PropertyBusiness.Models;

namespace PropertyBusiness.Repositories
{
 public interface IProvinceRepository
 {
    /// <summary>
    /// use this function to Add a Province to database
    /// </summary>
    /// <param name="title"></param>
    /// <returns> Province</returns>
    Task<Province> AddAsync(String title);
    /// <summary>
    /// use this function to get all of Provinces from database
    /// </summary>
    /// <returns>List<Province></returns>
    Task<List<Province>?> GetAllAsync();
    /// <summary>
    /// use this function to get Province by id from database
    /// </summary>
    /// <param name="id"></param>
    /// <returns>Province or null</returns>
    Task<Province?> GetByIdAsync(int id);
    /// <summary>
    /// use this function to Update Province in database
    /// </summary>
    /// <param name="id"></param>
    /// <param name="newTitle"></param>
    /// <returns>boolean</returns>
    Task<bool> UpdateAsync(int id, string newTitle);
    /// <summary>
    /// use this function to remove the Province from database by id
    /// </summary>
    /// <param name="id"></param>
    /// <returns>boolean</returns>
    Task<bool> DeleteAsync(int id);

 }
}