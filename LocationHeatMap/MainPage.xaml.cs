using System.ComponentModel;
using LocationHeatMap.Helpers;
using LocationHeatMap.ViewModels;
using Microsoft.Maui.Maps;

namespace LocationHeatMap;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Show any points saved in previous sessions.
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }

    /// <summary>
    /// Map.MapElements can't be data-bound, so the view listens for
    /// ViewModel changes and updates the map itself. This is the only map logic in the view.
    /// </summary>
    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(MainViewModel.HeatCells):
                map.RenderHeatMap(_viewModel.HeatCells);
                break;

            case nameof(MainViewModel.LastLocation) when _viewModel.LastLocation is not null:
                map.MoveToRegion(MapSpan.FromCenterAndRadius(
                    _viewModel.LastLocation, Distance.FromKilometers(0.5)));
                break;
        }
    }
}