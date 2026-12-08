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
