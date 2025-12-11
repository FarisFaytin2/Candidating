using LoginAndUsersApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginAndUsersApp.Services
{
    public interface IUserService
    {
        Task<bool> LoginAsync(string email, string password);
        Task<IEnumerable<UserModel>> GetAllUsersAsync();
        Task<bool> SaveUserAsync(UserModel user);
        Task<UserModel> GetUserByIdAsync(int id);
    }
}
