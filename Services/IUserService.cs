using PropertyBusiness.Models;

namespace PropertyBusiness.Services
{
    public interface IUserService
    {
        Task<User> RegisterAsync(string email);

        Task<bool> VerifyEmailAsync(int userId, string verifyCode);
        Task<User> SelectUserTypeAsync(int userId, UserType type);
    }
}