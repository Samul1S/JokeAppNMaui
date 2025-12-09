using LMA.Interfaces;
using LMA.Services;

namespace LMA;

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

        // 🔹 Yksi HttpClient koko sovellukselle
        builder.Services.AddHttpClient();

        // 🔹 Rekisteröidään IJokeService → JokeService
        builder.Services.AddSingleton<IJokeService, JokeService>();

        return builder.Build();
    }
}
