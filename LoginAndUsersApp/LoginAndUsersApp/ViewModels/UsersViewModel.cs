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
        public class UsersViewModel : INotifyPropertyChanged
        {
            private readonly IUserService _userService;

            public ObservableCollection<UserModel> Users { get; set; }
            private UserModel _selectedUser;

            public UserModel SelectedUser
            {
                get => _selectedUser;
                set { _selectedUser = value; OpenEditUserCommand.Execute(value); }                
            }
            private string _errorMessage = string.Empty;
            public string ErrorMessage
            {
                get => _errorMessage;
                set { _errorMessage = value; OnPropertyChanged(nameof(ErrorMessage)); }
            }

            private bool _isErrorVisible;
            public bool IsErrorVisible
            {
                get => _isErrorVisible;
                set { _isErrorVisible = value; OnPropertyChanged(nameof(IsErrorVisible)); }
            }
            public ICommand LoadUsersCommand { get; }
            public ICommand AddUserCommand { get; }
            public ICommand OpenEditUserCommand { get; }

            public UsersViewModel(IUserService userService)
            {
                _userService = userService;
                Users = new ObservableCollection<UserModel>();
                LoadUsersCommand = new Command(async () => await LoadUsersAsync());
                AddUserCommand = new Command(async () => await AddUser());

                OpenEditUserCommand = new Command<UserModel>(async user => await EditUser(user));

                LoadUsersCommand.Execute(null);
            }

            private async Task AddUser()
            {
                await Shell.Current.GoToAsync("///" + nameof(EditUserPage));
            }
            private async Task EditUser(UserModel user)
            {
                if (user == null) return;
                await Shell.Current.GoToAsync($"///EditUserPage?UserId={user.Id}");
            }
            private async Task LoadUsersAsync()
            {
               try
               {
                   Users.Clear();
                   var list = await _userService.GetAllUsersAsync();
                   foreach (var u in list)
                      Users.Add(u);
               }
               catch (Exception ex)
               {
                   ErrorMessage = $"Error loading users: {ex.Message}";
                   IsErrorVisible = true;
               }
            }
            public event PropertyChangedEventHandler? PropertyChanged;
            protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        }
}
