using HeatMapTracker.Data;
using HeatMapTracker.Services;
using HeatMapTracker.ViewModels;
using HeatMapTracker.Views;

namespace HeatMapTracker;

/// <summary>
/// Application entry point: configures MAUI, the Maps handler and dependency injection.
/// </summary>
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiMaps(); // Registers the native map handlers (Google Maps / Apple MapKit).

        // Path of the SQLite database inside the app's private data folder.
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "locations.db3");

        // Register services. Singletons so the whole app shares one DB connection and one tracker.
        builder.Services.AddSingleton<ILocationRepository>(_ => new LocationRepository(dbPath));
        builder.Services.AddSingleton<ILocationTrackingService, LocationTrackingService>();
        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddSingleton<MainPage>();

        return builder.Build();
    }
}
