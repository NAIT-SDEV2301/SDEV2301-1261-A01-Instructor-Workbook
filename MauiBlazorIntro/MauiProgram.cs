using MauiBlazorIntro.Services;
using Microsoft.Extensions.Logging;

namespace MauiBlazorIntro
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
                });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            builder.Services.AddSingleton<IProductService, MockProductService>();
            builder.Services.AddSingleton<IDiscountService, SimpleDiscountService>();

            // Register the DeviceService for DI
            builder.Services.AddSingleton<DeviceService>();
            // Lesson 40 services for DI
            builder.Services.AddSingleton<AuthSessionService>();
            builder.Services.AddSingleton<AppSettingsService>();
            return builder.Build();
        }
    }
}
