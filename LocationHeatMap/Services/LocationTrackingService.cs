using System.Diagnostics;
using LocationHeatMap.Data;
using LocationHeatMap.Models;

namespace LocationHeatMap.Services;

/// <summary>
/// Uses MAUI's foreground geolocation listener to collect GPS readings
/// and stores them through <see cref="ILocationRepository"/>.
/// A reading is saved every few seconds, so time spent in one place
/// produces more points there, which makes that spot "hotter" on the heat map.
/// </summary>
public class LocationTrackingService : ILocationTrackingService
{
    // Readings less accurate than this are discarded (they'd add noise to the heat map).
    private const double MaxAcceptableAccuracyMeters = 100;

    // One reading every 5 seconds: each saved point represents ~5 s spent at that location.
    private static readonly TimeSpan MinimumInterval = TimeSpan.FromSeconds(5);

    private readonly ILocationRepository _repository;
    private readonly IGeolocation _geolocation;

    public LocationTrackingService(ILocationRepository repository, IGeolocation geolocation)
    {
        _repository = repository;
        _geolocation = geolocation;
    }

    public bool IsTracking => _geolocation.IsListeningForeground;

    public event EventHandler<LocationPoint>? LocationRecorded;

    public async Task<bool> StartAsync()
    {
        if (IsTracking)
            return true;

        if (!await EnsurePermissionAsync())
            return false;

        _geolocation.LocationChanged += OnLocationChanged;
        _geolocation.ListeningFailed += OnListeningFailed;

        var request = new GeolocationListeningRequest(GeolocationAccuracy.Best, MinimumInterval);
        bool started = await _geolocation.StartListeningForegroundAsync(request);

        if (!started)
            Unsubscribe(); // don't leave dangling handlers if start failed

        return started;
    }

    public void Stop()
    {
        if (!IsTracking)
            return;

        _geolocation.StopListeningForeground();
        Unsubscribe();
    }

    /// <summary>Checks location permission and asks the user if it hasn't been granted yet.</summary>
    private static async Task<bool> EnsurePermissionAsync()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

        if (status != PermissionStatus.Granted)
        {
            // Permission dialogs must be shown from the UI (main) thread.
            status = await MainThread.InvokeOnMainThreadAsync(
                () => Permissions.RequestAsync<Permissions.LocationWhenInUse>());
        }

        return status == PermissionStatus.Granted;
    }

    // 'async void' is only acceptable for event handlers. Because exceptions here
    // can't be awaited by a caller, we must catch them or the app will crash.
    private async void OnLocationChanged(object? sender, GeolocationLocationChangedEventArgs e)
    {
        try
        {
            var location = e.Location;

            if (location.Accuracy is > MaxAcceptableAccuracyMeters)
                return;

            var point = new LocationPoint
            {
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                Accuracy = location.Accuracy,
                TimestampUtc = location.Timestamp.UtcDateTime
            };

            await _repository.AddAsync(point);
            LocationRecorded?.Invoke(this, point);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[LocationTracking] Failed to save location: {ex}");
        }
    }

    private void OnListeningFailed(object? sender, GeolocationListeningFailedEventArgs e)
    {
        Debug.WriteLine($"[LocationTracking] Listening failed: {e.Error}");
        Unsubscribe();
    }

    private void Unsubscribe()
    {
        _geolocation.LocationChanged -= OnLocationChanged;
        _geolocation.ListeningFailed -= OnListeningFailed;
    }
}