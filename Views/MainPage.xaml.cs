using HeatMapTracker.Models;
using HeatMapTracker.ViewModels;

namespace HeatMapTracker.Views;

/// <summary>
/// Code-behind for the main page. Kept thin: it only wires the view model and moves the map camera.
/// </summary>
public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
        _viewModel.CenterRequested += OnCenterRequested;
    }

    /// <summary>Loads saved data every time the page is shown.</summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();

        // Automated runs (CI simulator test) set HEATMAP_AUTOSTART=1 to begin tracking without a tap.
        if (Environment.GetEnvironmentVariable("HEATMAP_AUTOSTART") == "1" && !_viewModel.IsTracking)
        {
            _viewModel.ToggleTrackingCommand.Execute(null);
        }
    }

    private void OnCenterRequested(object? sender, LocationRecord record) =>
        HeatMapView.CenterOn(record.Latitude, record.Longitude, radiusKm: 0.5);
}
