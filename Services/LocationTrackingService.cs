using HeatMapTracker.Data;
using HeatMapTracker.Models;

namespace HeatMapTracker.Services;

/// <summary>
/// Uses MAUI's <see cref="IGeolocation"/> foreground listener to receive GPS fixes
/// and stores each one in SQLite through <see cref="ILocationRepository"/>.
/// </summary>
public sealed class LocationTrackingService : ILocationTrackingService
{
    // Ignore fixes closer than this to the last saved one, to avoid flooding the DB while standing still.
    private const double MinDistanceMetres = 5;

    private readonly ILocationRepository _repository;
    private readonly IGeolocation _geolocation;
    private Location? _lastSaved;

    public LocationTrackingService(ILocationRepository repository)
    {
        _repository = repository;
        _geolocation = Geolocation.Default;
    }

    public bool IsTracking => _geolocation.IsListeningForeground;

    public event EventHandler<LocationRecord>? LocationSaved;

    public async Task<bool> StartAsync()
    {
        if (IsTracking)
        {
            return true;
        }

        // Runtime permission check (Android 6+ and iOS require this).
        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        }

        if (status != PermissionStatus.Granted)
        {
            return false;
        }

        _geolocation.LocationChanged += OnLocationChanged;

        // Best accuracy, minimum 5 seconds between updates.
        var request = new GeolocationListeningRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(5));
        bool started = await _geolocation.StartListeningForegroundAsync(request);

        if (!started)
        {
            _geolocation.LocationChanged -= OnLocationChanged;
        }

        return started;
    }

    public void Stop()
    {
        if (!IsTracking)
        {
            return;
        }

        _geolocation.LocationChanged -= OnLocationChanged;
        _geolocation.StopListeningForeground();
    }

    /// <summary>Handles a new GPS fix: filter, save, then notify listeners.</summary>
    private async void OnLocationChanged(object? sender, GeolocationLocationChangedEventArgs e)
    {
        // async void is acceptable only for event handlers; exceptions are caught so they cannot crash the app.
        try
        {
            Location location = e.Location;

            if (_lastSaved is not null &&
                Location.CalculateDistance(_lastSaved, location, DistanceUnits.Kilometers) * 1000 < MinDistanceMetres)
            {
                return;
            }

            var record = new LocationRecord
            {
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                Accuracy = location.Accuracy,
                TimestampUtc = location.Timestamp.UtcDateTime
            };

            await _repository.AddAsync(record);
            _lastSaved = location;

            MainThread.BeginInvokeOnMainThread(() => LocationSaved?.Invoke(this, record));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LocationTrackingService] Failed to save location: {ex}");
        }
    }
}
