using LocationHeatMap.Models;

namespace LocationHeatMap.Services;

/// <summary>Tracks the device location and persists each reading.</summary>
public interface ILocationTrackingService
{
    /// <summary>True while location updates are being received.</summary>
    bool IsTracking { get; }

    /// <summary>Raised after a new point has been saved to the database.</summary>
    event EventHandler<LocationPoint>? LocationRecorded;

    /// <summary>Requests permission if needed and starts tracking. Returns false if it couldn't start.</summary>
    Task<bool> StartAsync();

    /// <summary>Stops tracking. Safe to call when not tracking.</summary>
    void Stop();
}