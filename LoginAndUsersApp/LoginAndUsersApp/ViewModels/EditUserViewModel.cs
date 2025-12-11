using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Windows.Input;
using LoginAndUsersApp.Models;
using LoginAndUsersApp.Services;
using Microsoft.Maui.Controls;
using System.ComponentModel;

namespace LoginAndUsersApp.ViewModels
{
    [QueryProperty(nameof(UserId), "UserId")]
    public class EditUserViewModel : INotifyPropertyChanged
    {
        private readonly IUserService _userService;

        public EditUserViewModel(IUserService userService)
        {
            _userService = userService;
            _user = new UserModel();
            SaveCommand = new Command(async () => await SaveAsync());
        }

        private int _userId;
        public int UserId
        {
            get => _userId;
            set { _userId = value; OnPropertyChanged(nameof(UserId)); LoadUser(value); }
        }

        private UserModel _user;
        public UserModel User
        {
            get => _user;
            set { _user = value; OnPropertyChanged(nameof(User)); }
        }

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(nameof(ErrorMessage)); }
        }

        private string _successMessage = string.Empty;
        public string SuccessMessage
        {
            get => _successMessage;
            set { _successMessage = value; OnPropertyChanged(nameof(SuccessMessage)); }
        }

        private bool _isErrorVisible;
        public bool IsErrorVisible
        {
            get => _isErrorVisible;
            set { _isErrorVisible = value; OnPropertyChanged(nameof(IsErrorVisible)); }
        }

        private bool _isSuccessVisible;
        public bool IsSuccessVisible
        {
            get => _isSuccessVisible;
            set { _isSuccessVisible = value; OnPropertyChanged(nameof(IsSuccessVisible)); }
        }

        public ICommand SaveCommand { get; }

        private async void LoadUser(int id)
        {
            if (id < 0) return;

            try
            {
                var allUsers = await _userService.GetAllUsersAsync();
                User = allUsers.FirstOrDefault(u => u.Id == id) ?? new UserModel();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error loading user: {ex.Message}";
                IsErrorVisible = true;
            }
        }

        private async Task SaveAsync()
        {
            IsErrorVisible = false;
            IsSuccessVisible = false;
            ErrorMessage = string.Empty;
            SuccessMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(User.Name) || string.IsNullOrWhiteSpace(User.Email) || string.IsNullOrWhiteSpace(User.Phone) || string.IsNullOrWhiteSpace(User.Username))
            {
                ErrorMessage = "Name, Email, Phone and UserName are required.";
                IsErrorVisible = true;
                return;
            }

            try
            {
                var saved = await _userService.SaveUserAsync(User);
                if (saved)
                {
                    SuccessMessage = "User saved successfully!";
                    IsSuccessVisible = true;

                    await Task.Delay(1000);
                    SuccessMessage = string.Empty;
                    IsSuccessVisible = false;
                    await Shell.Current.GoToAsync("//UsersPage");
                }
                else
                {
                    ErrorMessage = "Error saving user.";
                    IsErrorVisible = true;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error: {ex.Message}";
                IsErrorVisible = true;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
