using Dapper;
using UsersAPIDownload.Models;
using System.Data;
using UsersAPIDownload.Models;
using UsersAPIDownload.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
namespace UsersAPIDownload.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IDbConnection _db;

        public UserRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task DeleteAllAsync()
        {
            var sql = @"DELETE FROM Addresses; DELETE FROM Users;";
            await _db.ExecuteAsync(sql);
        }

        public async Task<IEnumerable<User>> GetAllUsersWithAddressesAsync()
        {
            var sql = @"
            SELECT u.*, a.Id, a.Street, a.Suite, a.City, a.Zipcode, a.Lat, a.Lng, a.UserId
            FROM Users u
            LEFT JOIN Addresses a ON a.UserId = u.Id;";

            var userDict = new Dictionary<int, User>();

            var result = await _db.QueryAsync<User, Address, User>(
                sql,
                (u, a) =>
                {
                    if (!userDict.TryGetValue(u.Id, out var userEntry))
                    {
                        userEntry = u;
                        userEntry.Addresses = new List<Address>();
                        userDict.Add(userEntry.Id, userEntry);
                    }

                    if (a != null && a.Id != 0)
                    {
                        userEntry.Addresses!.Add(a);
                    }

                    return userEntry;
                },
                splitOn: "Id"
            );

            return userDict.Values;
        }

        public async Task SaveAllAsync(IEnumerable<User> users)
        {
            using var conn = _db;
            if (conn.State != ConnectionState.Open) conn.Open();

            using var tran = conn.BeginTransaction();
            try
            {
                await conn.ExecuteAsync("DELETE FROM Addresses;", transaction: tran);
                await conn.ExecuteAsync("DELETE FROM Users;", transaction: tran);

                const string insertUserSql = @"
                INSERT INTO Users (Name, Username, Password, Email, Phone, Website, Note, IsActive, CreatedAt)
                VALUES (@Name, @Username, @Password, @Email, @Phone, @Website, @Note, @IsActive, @CreatedAt);
                SELECT CAST(SCOPE_IDENTITY() as int);";

                const string insertAddressSql = @"
                INSERT INTO Addresses (Street, Suite, City, Zipcode, Lat, Lng, UserId)
                VALUES (@Street, @Suite, @City, @Zipcode, @Lat, @Lng, @UserId);";

                foreach (var user in users)
                {
                    var createdAt = user.CreatedAt == default ? DateTime.UtcNow : user.CreatedAt;
                    var userId = await conn.QuerySingleAsync<int>(insertUserSql,
                        new
                        {
                            Name = user.Name,
                            Username = user.Username,
                            Password = user.Password,
                            Email = user.Email,
                            Phone = user.Phone,
                            Website = user.Website,
                            Note = user.Note,
                            IsActive = user.IsActive,
                            CreatedAt = createdAt
                        }, transaction: tran);

                    if (user.Addresses != null)
                    {
                        foreach (var addr in user.Addresses)
                        {
                            await conn.ExecuteAsync(insertAddressSql, new
                            {
                                Street = addr.Street,
                                Suite = addr.Suite,
                                City = addr.City,
                                Zipcode = addr.Zipcode,
                                Lat = addr.Lat,
                                Lng = addr.Lng,
                                UserId = userId
                            }, transaction: tran);
                        }
                    }
                }

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
        public async Task<User?> GetByIdAsync(int id)
        {
            var sql = @"
            SELECT u.*, a.Id, a.Street, a.Suite, a.City, a.Zipcode, a.Lat, a.Lng, a.UserId
            FROM Users u
            LEFT JOIN Addresses a ON a.UserId = u.Id
            WHERE u.Id = @Id;";

            User? user = null;
            var userDict = new Dictionary<int, User>();

            var result = await _db.QueryAsync<User, Address, User>(
                sql,
                (u, a) =>
                {
                    if (!userDict.TryGetValue(u.Id, out var userEntry))
                    {
                        userEntry = u;
                        userEntry.Addresses = new List<Address>();
                        userDict.Add(u.Id, userEntry);
                    }

                    if (a != null && a.Id != 0)
                    {
                        userEntry.Addresses!.Add(a);
                    }

                    return userEntry;
                },
                new { Id = id },
                splitOn: "Id"
            );

            user = userDict.Values.FirstOrDefault();
            return user;
        }

    }
}
