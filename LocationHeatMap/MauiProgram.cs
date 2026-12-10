using LocationHeatMap.Data;
using LocationHeatMap.Services;
using LocationHeatMap.ViewModels;
using Microsoft.Extensions.Logging;

namespace LocationHeatMap
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiMaps()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            // One shared repository for the whole app (one DB connection).
            builder.Services.AddSingleton<ILocationRepository, LocationRepository>();
            builder.Services.AddSingleton(Geolocation.Default);   // MAUI's GPS API, injectable
            builder.Services.AddSingleton<ILocationTrackingService, LocationTrackingService>();
            // Singletons: the ViewModel subscribes to the (singleton) tracker's event,
            // so a single long-lived instance avoids duplicate handlers and memory leaks.
            builder.Services.AddSingleton<MainViewModel>();
            builder.Services.AddSingleton<MainPage>();            // lets MainPage receive services
            return builder.Build();
        }
    }
}
