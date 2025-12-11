using LoginAndUsersApp.ViewModels;

namespace LoginAndUsersApp;

public partial class LoginPage : ContentPage
{
	public LoginPage(LoginViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }
}