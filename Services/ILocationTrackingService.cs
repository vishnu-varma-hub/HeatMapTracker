using HeatMapTracker.Models;

namespace HeatMapTracker.Services;

/// <summary>
/// Tracks the device position and persists every new fix.
/// </summary>
public interface ILocationTrackingService
{
    /// <summary>True while GPS updates are being received.</summary>
    bool IsTracking { get; }

    /// <summary>Raised (on the main thread) after a new location has been saved.</summary>
    event EventHandler<LocationRecord>? LocationSaved;

    /// <summary>Asks for permission and starts listening. Returns false if permission was denied.</summary>
    Task<bool> StartAsync();

    /// <summary>Stops listening for updates.</summary>
    void Stop();
}
