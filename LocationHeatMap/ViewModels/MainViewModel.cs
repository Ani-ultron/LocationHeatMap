using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LocationHeatMap.Data;
using LocationHeatMap.Helpers;
using LocationHeatMap.Models;
using LocationHeatMap.Services;

namespace LocationHeatMap.ViewModels;

/// <summary>
/// State and actions for the main screen. Contains no UI code,
/// so the same logic would work with any view.
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private readonly ILocationTrackingService _tracker;
    private readonly ILocationRepository _repository;

    public MainViewModel(ILocationTrackingService tracker, ILocationRepository repository)
    {
        _tracker = tracker;
        _repository = repository;
        _tracker.LocationRecorded += OnLocationRecorded;
    }

    // [ObservableProperty] generates the code that notifies the UI when the value changes.
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TrackingButtonText))]
    public partial bool IsTracking { get; set; }

    [ObservableProperty]
    public partial int PointCount { get; set; }

    [ObservableProperty]
    public partial string StatusMessage { get; set; } = "Tap Start to begin tracking";

    /// <summary>Current heat map data. The view redraws the map whenever this changes.</summary>
    [ObservableProperty]
    public partial IReadOnlyList<HeatCell> HeatCells { get; set; } = Array.Empty<HeatCell>();

    /// <summary>Most recent position, used by the view to follow the user.</summary>
    [ObservableProperty]
    public partial Location? LastLocation { get; set; }

    public string TrackingButtonText => IsTracking ? "Stop" : "Start";

    // [RelayCommand] generates LoadCommand, ToggleTrackingCommand and ClearCommand for XAML binding.
    [RelayCommand]
    private Task LoadAsync() => RefreshHeatMapAsync();

    [RelayCommand]
    private async Task ToggleTrackingAsync()
    {
        if (IsTracking)
        {
            _tracker.Stop();
            IsTracking = false;
            StatusMessage = "Tracking stopped";
            return;
        }

        bool started = await _tracker.StartAsync();
        IsTracking = started;
        StatusMessage = started ? "Tracking..." : "Location permission is required";
    }

    [RelayCommand]
    private async Task ClearAsync()
    {
        await _repository.DeleteAllAsync();
        await RefreshHeatMapAsync();
        StatusMessage = "All points cleared";
    }

    private async void OnLocationRecorded(object? sender, LocationPoint point)
    {
        try
        {
            MainThread.BeginInvokeOnMainThread(() =>
                LastLocation = new Location(point.Latitude, point.Longitude));

            await RefreshHeatMapAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[MainViewModel] Refresh failed: {ex}");
        }
    }

    /// <summary>Reloads all points from SQLite and rebuilds the heat map cells.</summary>
    private async Task RefreshHeatMapAsync()
    {
        var points = await _repository.GetAllAsync();
        var cells = HeatMapBuilder.BuildCells(points);

        // UI-bound properties must be updated on the main thread.
        MainThread.BeginInvokeOnMainThread(() =>
        {
            PointCount = points.Count;
            HeatCells = cells;
        });
    }
}