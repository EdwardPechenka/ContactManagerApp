using Microsoft.Extensions.Logging;
using Lab4.Services;
using Lab4.ViewModels;

namespace Lab4;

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

        builder.Services.AddSingleton(new HttpClient { Timeout = TimeSpan.FromSeconds(15) });
        builder.Services.AddSingleton<RestService>();
        builder.Services.AddSingleton<ContactsViewModel>();
        builder.Services.AddTransient<Views.MainPage>();

        return builder.Build();
    }
}