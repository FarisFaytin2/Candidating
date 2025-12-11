using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Reflection;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.DependencyInjection;
using LoginAndUsersApp.Services;
using LoginAndUsersApp.ViewModels;
using System.Data;

namespace LoginAndUsersApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
               .UseMauiApp<App>()
               .ConfigureFonts(fonts =>
               {
                   fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                   fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
               });
            builder.Services.AddSingleton<UsersPage>();
            builder.Services.AddSingleton<UsersViewModel>();

            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<LoginViewModel>();

            builder.Services.AddTransient<EditUserPage>();
            builder.Services.AddTransient<EditUserViewModel>(); 
            builder.Services.AddHttpClient<IUserService, UserService>(client =>
            {
                client.BaseAddress = new Uri("https://10.0.2.2:7162/");
            });
            builder.Services.AddSingleton<IUserService, UserService>();
            builder.Services.AddTransient<UserService>();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
