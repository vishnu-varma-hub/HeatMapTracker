using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HeatMapTracker.Data;
using HeatMapTracker.Models;
using HeatMapTracker.Services;

namespace HeatMapTracker.ViewModels;

/// <summary>
/// MVVM view model for the main page: exposes saved locations and the start/stop/clear commands.
/// </summary>
public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly ILocationRepository _repository;
    private readonly ILocationTrackingService _tracker;
    private bool _isTracking;
    private string _statusText = "Tracking stopped";

    public MainViewModel(ILocationRepository repository, ILocationTrackingService tracker)
    {
        _repository = repository;
        _tracker = tracker;
        _tracker.LocationSaved += OnLocationSaved;

        ToggleTrackingCommand = new Command(async () => await ToggleTrackingAsync());
        ClearCommand = new Command(async () => await ClearAsync());
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Raised when the map should centre on a new point.</summary>
    public event EventHandler<LocationRecord>? CenterRequested;

    /// <summary>All saved points; the HeatMap control redraws when this changes.</summary>
    public ObservableCollection<LocationRecord> Locations { get; } = new();

    public ICommand ToggleTrackingCommand { get; }
    public ICommand ClearCommand { get; }

    public bool IsTracking
    {
        get => _isTracking;
        private set
        {
            if (SetField(ref _isTracking, value))
            {
                OnPropertyChanged(nameof(ToggleButtonText));
            }
        }
    }

    public string ToggleButtonText => IsTracking ? "Stop Tracking" : "Start Tracking";

    public string StatusText
    {
        get => _statusText;
        private set => SetField(ref _statusText, value);
    }

    public string PointCountText => $"{Locations.Count} points saved";

    /// <summary>Loads previously saved points from SQLite (called when the page appears).</summary>
    public async Task LoadAsync()
    {
        var saved = await _repository.GetAllAsync();

        Locations.Clear();
        foreach (var record in saved)
        {
            Locations.Add(record);
        }

        OnPropertyChanged(nameof(PointCountText));

        if (Locations.Count > 0)
        {
            CenterRequested?.Invoke(this, Locations[^1]);
        }
    }

    private async Task ToggleTrackingAsync()
    {
        if (IsTracking)
        {
            _tracker.Stop();
            IsTracking = false;
            StatusText = "Tracking stopped";
            return;
        }

        bool started = await _tracker.StartAsync();
        IsTracking = started;
        StatusText = started
            ? "Tracking… walk around to build your heat map"
            : "Location permission denied or GPS unavailable";
    }

    private async Task ClearAsync()
    {
        await _repository.ClearAsync();
        Locations.Clear();
        OnPropertyChanged(nameof(PointCountText));
    }

    private void OnLocationSaved(object? sender, LocationRecord record)
    {
        Locations.Add(record);
        OnPropertyChanged(nameof(PointCountText));
        CenterRequested?.Invoke(this, record);
    }

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(name);
        return true;
    }
}
