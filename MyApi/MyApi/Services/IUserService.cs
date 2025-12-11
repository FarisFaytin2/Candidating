using MyApi.Models;

namespace MyApi.Services
{
    public interface IUserService
    {
        Task<bool> LoginAsync(string email, string password);
        Task<IEnumerable<UserModel>> GetAllUsersAsync();
        Task<UserModel> GetUserByIdAsync(int id);
        Task<bool> SaveUserAsync(UserModel user);
    }
}
