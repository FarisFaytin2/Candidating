using LoginAndUsersApp.ViewModels;

namespace LoginAndUsersApp;

public partial class EditUserPage : ContentPage
{
	public EditUserPage(EditUserViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }
}