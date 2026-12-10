using LocationHeatMap.Data;
using LocationHeatMap.Models;
using LocationHeatMap.Services;

namespace LocationHeatMap;

public partial class MainPage : ContentPage
{
    private readonly ILocationTrackingService _tracker;
    private readonly ILocationRepository _repository;

    public MainPage(ILocationTrackingService tracker, ILocationRepository repository)
    {
        InitializeComponent();
        _tracker = tracker;
        _repository = repository;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _tracker.LocationRecorded += OnLocationRecorded;
        bool started = await _tracker.StartAsync();
        Title = started ? "Tracking..." : "Permission denied";
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _tracker.LocationRecorded -= OnLocationRecorded;
        _tracker.Stop();
    }

    private async void OnLocationRecorded(object? sender, LocationPoint point)
    {
        int count = await _repository.CountAsync();
        MainThread.BeginInvokeOnMainThread(() => Title = $"Saved points: {count}");
    }
}