using MyApi.Models;
using System.Data;
using Dapper;
using System.Data;

namespace MyApi.Services
{
        public class UserService : IUserService
        {
            private readonly IDbConnection _db;

            public UserService(IDbConnection db)
            {
                _db = db;
            }

            public async Task<bool> LoginAsync(string email, string password)
            {
                var sql = "SELECT Password FROM Users WHERE Email=@Email";
                var storedPassword = await _db.QueryFirstOrDefaultAsync<string>(sql, new { Email = email });
                if (storedPassword == null) return false;
                return BCrypt.Net.BCrypt.Verify(password, storedPassword);
            }

            public async Task<IEnumerable<UserModel>> GetAllUsersAsync()
            {
                return await _db.QueryAsync<UserModel>("SELECT * FROM Users");
            }

            public async Task<UserModel> GetUserByIdAsync(int id)
            {
                return await _db.QueryFirstOrDefaultAsync<UserModel>("SELECT * FROM Users WHERE Id=@Id", new { Id = id });
            }

            public async Task<bool> SaveUserAsync(UserModel user)
            {
                if (user.Id > 0)
                {
                    var sql = @"UPDATE Users SET Name=@Name, Username=@Username, Email=@Email, Phone=@Phone, IsActive=@IsActive WHERE Id=@Id";
                    var rows = await _db.ExecuteAsync(sql, user);
                    return rows > 0;
                }
                else
                {
                    var sql = @"INSERT INTO Users (Name, Username, Email, Phone, IsActive, CreatedAt) 
                            VALUES (@Name,@Username,@Email,@Phone,@IsActive, GETDATE())";
                    var rows = await _db.ExecuteAsync(sql, user);
                    return rows > 0;
                }
            }
        }
}
