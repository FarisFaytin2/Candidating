using UsersAPIDownload.Models;

namespace UsersAPIDownload.Repositories
{
    public interface IUserRepository
    {
        Task SaveAllAsync(IEnumerable<User> users);
        Task<IEnumerable<User>> GetAllUsersWithAddressesAsync();
        Task DeleteAllAsync();
        Task<User?> GetByIdAsync(int id);
    }
}
