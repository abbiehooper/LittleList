using LittleList.Services;
using LittleList.ViewModels;
using LittleList.Views;
using Microsoft.Extensions.Logging;

namespace LittleList;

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
                fonts.AddFont("CormorantGaramond-Regular.ttf", "CormorantRegular");
                fonts.AddFont("CormorantGaramond-Light.ttf", "CormorantLight");
                fonts.AddFont("CormorantGaramond-Italic.ttf", "CormorantItalic");
                fonts.AddFont("NunitoSans-Regular.ttf", "NunitoSans");
                fonts.AddFont("NunitoSans-SemiBold.ttf", "NunitoSansSemiBold");
            });

        builder.Services.AddSingleton<NameDatabase>();
        builder.Services.AddTransient<SwipeViewModel>();
        builder.Services.AddTransient<SwipePage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
