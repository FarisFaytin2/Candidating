using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using System.Data;
using LoginAndUsersApp.Models;
using System.Net.Http.Json;

namespace LoginAndUsersApp.Services
{
    public class UserService : IUserService
    {
        private readonly HttpClient _http;

        public UserService(HttpClient httpClient)
        {
            _http = httpClient;
            httpClient.BaseAddress = new Uri("http://10.0.2.2:5139/");
        }

        public async Task<bool> LoginAsync(string email, string password)
        {
            var response = await _http.PostAsJsonAsync("api/User/login", new { Email = email, Password = password });
            return response.IsSuccessStatusCode;
        }

        public async Task<IEnumerable<UserModel>> GetAllUsersAsync()
        {
            return await _http.GetFromJsonAsync<IEnumerable<UserModel>>("api/User");
        }

        public async Task<UserModel> GetUserByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<UserModel>($"api/User/{id}");
        }

        public async Task<bool> SaveUserAsync(UserModel user)
        {
            var response = await _http.PostAsJsonAsync("api/User", user);
            return response.IsSuccessStatusCode;
        }
    }
}
