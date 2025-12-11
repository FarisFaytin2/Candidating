using LoginAndUsersApp.ViewModels;

namespace LoginAndUsersApp
{
    public partial class MainPage : ContentPage
    {

        public MainPage(LoginViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }

    }

}
