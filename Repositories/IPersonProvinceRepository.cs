using PropertyBusiness.Models;

namespace PropertyBusiness.Repositories
{
    public interface IPersonProvinceRepository
    {
        /// <summary>
        /// Adds a new person-province relationship.
        /// </summary>
        /// <param name="personId"></param>
        /// <param name="provinceId"></param>
        /// <returns>PersonProvince</returns>
        Task<PersonProvince> AddAsync(int personId, int provinceId);
        /// <summary>
        /// Gets a person-province relationship by personId and provinceId.
        /// </summary>
        /// <param name="personId"></param>
        /// <param name="provinceId"></param>
        /// <returns>PersonProvince</returns>
        Task<PersonProvince?> GetByIdAsync(int personId, int provinceId);
        /// <summary>
        /// Gets all person-province relationships.
        /// </summary>
        /// <returns>List of PersonProvince</returns>
        Task<List<PersonProvince>?> GetAllAsync();
        /// <summary>
        /// Updates a person-province relationship.
        /// </summary>
        /// <param name="personId"></param>
        /// <param name="provinceId"></param>
        /// <param name="newPersonId"></param>
        /// <param name="newProvinceId"></param>
        /// <returns>bool</returns>
        Task<bool> UpdateAsync(int personId, int provinceId, int newPersonId, int newProvinceId);
        /// <summary>
        /// Deletes a person-province relationship.
        /// </summary>
        /// <param name="personId"></param>
        /// <param name="provinceId"></param>
        /// <returns>bool</returns>
        Task<bool> DeleteAsync(int personId, int provinceId);
       
    }
}