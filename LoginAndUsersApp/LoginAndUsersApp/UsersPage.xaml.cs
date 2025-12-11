using LoginAndUsersApp.ViewModels;

namespace LoginAndUsersApp;

public partial class UsersPage : ContentPage
{
	public UsersPage(UsersViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }
}