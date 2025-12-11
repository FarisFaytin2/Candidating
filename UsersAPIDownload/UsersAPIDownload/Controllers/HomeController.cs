using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using UsersAPIDownload.Models;
using UsersAPIDownload.Repositories;

namespace UsersAPIDownload.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUserRepository _repo;
        private readonly IHttpClientFactory _httpFactory;

        public HomeController(ILogger<HomeController> logger, IUserRepository repo, IHttpClientFactory httpFactory)
        {
            _repo = repo;
            _httpFactory = httpFactory;
            _logger = logger;
        }
        [HttpGet]
        public async Task<IActionResult> LoadData()
        {
            var client = _httpFactory.CreateClient();
            var json = await client.GetStringAsync("https://jsonplaceholder.typicode.com/users");

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var result = new List<UserViewModel>();

            foreach (var u in root.EnumerateArray())
            {
                var address = u.GetProperty("address");
                var geo = address.GetProperty("geo");
                var latStr = geo.GetProperty("lat").GetString();
                var lngStr = geo.GetProperty("lng").GetString();
                result.Add(new UserViewModel
                {
                    ApiId = u.GetProperty("id").GetInt32(),
                    Name = u.GetProperty("name").GetString(),
                    Username = u.GetProperty("username").GetString(),
                    Email = u.GetProperty("email").GetString(),
                    Phone = u.GetProperty("phone").GetString(),
                    Website = u.GetProperty("website").GetString(),

                    // Address:
                    Street = address.GetProperty("street").GetString(),
                    Suite = address.GetProperty("suite").GetString(),
                    City = address.GetProperty("city").GetString(),
                    Zipcode = address.GetProperty("zipcode").GetString(),

                    Lat = double.TryParse(latStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var lat) ? lat : 0,
                    Lng = double.TryParse(lngStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var lng) ? lng : 0,


                    // Editable fields:
                    Password = "",
                    Note = "",
                    IsActive = true
                });
            }

            return View("Index", result);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveAll([FromForm] List<UserViewModel> models)
        {
            ModelState.Remove("Password");
            if (!ModelState.IsValid)
            {
                return View("Index", models);
            }

            var usersToSave = new List<User>();

            foreach (var m in models)
            {
                var existingUser = await _repo.GetByIdAsync(m.ApiId);

                string passwordToSave = string.IsNullOrEmpty(m.Password)
                    ? existingUser?.Password
                    : BCrypt.Net.BCrypt.HashPassword(m.Password);

                var user = new User
                {
                    Id = m.ApiId,
                    Name = m.Name,
                    Username = m.Username,
                    Password = passwordToSave,
                    Email = m.Email,
                    Phone = m.Phone,
                    Website = m.Website,
                    Note = m.Note,
                    IsActive = m.IsActive ? (byte)1 : (byte)0,
                    Addresses = new List<Address>
                    {
                        new Address
                        {
                             Street = m.Street,
                             Suite = m.Suite,
                             City = m.City,
                             Zipcode = m.Zipcode,
                             Lat = m.Lat,
                             Lng = m.Lng
                        }
                    }
                };

                usersToSave.Add(user);
            }

            try
            {
                await _repo.SaveAllAsync(usersToSave);
                TempData["Success"] = "Данните са записани успешно!";
                TempData["Error"] = null;

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Възникна грешка при запис.";
                TempData["Success"] = null;
                return RedirectToAction("Index");
            }
        }
    public async Task<IActionResult> Index()
        {
            var dbUsers = await _repo.GetAllUsersWithAddressesAsync();

            var vm = dbUsers.Select(u => new UserViewModel
            {
                ApiId = u.Id,
                Name = u.Name,
                Username = u.Username,
                Email = u.Email,
                Phone = u.Phone,
                Website = u.Website,
                Street = u.Addresses?.FirstOrDefault()?.Street,
                Suite = u.Addresses?.FirstOrDefault()?.Suite,
                City = u.Addresses?.FirstOrDefault()?.City,
                Zipcode = u.Addresses?.FirstOrDefault()?.Zipcode,
                Lat = u.Addresses?.FirstOrDefault()?.Lat,
                Lng = u.Addresses?.FirstOrDefault()?.Lng,
                Password = u.Password,
                Note = u.Note,
                IsActive = u.IsActive == 1
            }).ToList();

            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
