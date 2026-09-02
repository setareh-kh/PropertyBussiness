using PropertyBusiness.Dtos;
using PropertyBusiness.Models;

namespace PropertyBusiness.Services
{
    public interface IPersonService
    {
        Task<bool> CreatePersonAsync(CreatePersonDto dto);
        // Define methods for person-related operations
    }
}