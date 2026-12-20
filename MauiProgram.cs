using Microsoft.Extensions.Logging;
using KantorBankowy.Services;
using KantorBankowy.ViewModels;

namespace KantorBankowy
{
    public static class MauiProgram
    {
        public static object CreateMauiApp()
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
            // builder.Logging.AddDebug;
#endif
            builder.Services.AddTransient<PortfelViewModel>();
            builder.Services.AddTransient<PortfelPage>();
            builder.Services.AddSingleton<NbpSerwis>();
            builder.Services.AddTransient<MainViewModel>();
            builder.Services.AddTransient<MainPage>();
            return builder.Build();
        }
    }
}
