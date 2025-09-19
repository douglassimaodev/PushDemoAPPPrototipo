using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using CommunityToolkit.Maui;

namespace PushDemoAPPPrototipo;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>() // precisa vir antes
            .UseMauiCommunityToolkit() // encadeado aqui
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        return builder.Build();
    }
}
