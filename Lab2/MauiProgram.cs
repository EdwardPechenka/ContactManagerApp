using Microsoft.Extensions.Logging;
using Lab2.Services;
using Lab2.ViewModels;
using Lab2.Views;

namespace Lab2;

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

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton<ContactService>();

        builder.Services.AddTransient<Views.MainPage>();
        builder.Services.AddTransient<MainViewModel>();

        builder.Services.AddTransient<ContactsPage>();
        builder.Services.AddTransient<ContactsViewModel>();

        builder.Services.AddTransient<AddEditContactPage>();
        builder.Services.AddTransient<AddEditContactViewModel>();

        builder.Services.AddTransient<AboutPage>();
        builder.Services.AddTransient<AboutViewModel>();

        builder.Services.AddSingleton<AppShell>();

        return builder.Build();
    }
}