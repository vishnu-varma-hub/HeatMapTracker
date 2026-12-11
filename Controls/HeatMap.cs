using System.Collections;
using System.Collections.Specialized;
using HeatMapTracker.Helpers;
using HeatMapTracker.Models;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;

namespace HeatMapTracker.Controls;

/// <summary>
/// Extends the standard .NET MAUI <see cref="Microsoft.Maui.Controls.Maps.Map"/> with a heat map layer.
/// Bind <see cref="Locations"/> to a collection of <see cref="LocationRecord"/> and the control
/// draws semi-transparent, colour-graded circles (one per grid cell) on top of the map.
/// Because it only uses built-in map elements (Circle), it works on Android and iOS without custom handlers.
/// </summary>
public class HeatMap : Microsoft.Maui.Controls.Maps.Map
{
    /// <summary>Saved locations to visualise.</summary>
    public static readonly BindableProperty LocationsProperty = BindableProperty.Create(
        nameof(Locations), typeof(IEnumerable), typeof(HeatMap),
        propertyChanged: OnLocationsChanged);

    /// <summary>Radius of each heat circle in metres.</summary>
    public static readonly BindableProperty HeatRadiusMetersProperty = BindableProperty.Create(
        nameof(HeatRadiusMeters), typeof(double), typeof(HeatMap), 45d,
        propertyChanged: (b, _, _) => ((HeatMap)b).Redraw());

    public IEnumerable? Locations
    {
        get => (IEnumerable?)GetValue(LocationsProperty);
        set => SetValue(LocationsProperty, value);
    }

    public double HeatRadiusMeters
    {
        get => (double)GetValue(HeatRadiusMetersProperty);
        set => SetValue(HeatRadiusMetersProperty, value);
    }

    public HeatMap()
    {
        MapType = MapType.Street;
        IsShowingUser = true; // Blue "you are here" dot.
    }

    /// <summary>Moves the camera so it shows the given point.</summary>
    public void CenterOn(double latitude, double longitude, double radiusKm = 1)
    {
        MoveToRegion(MapSpan.FromCenterAndRadius(new Location(latitude, longitude), Distance.FromKilometers(radiusKm)));
    }

    /// <summary>Hooks/unhooks collection-change notifications when the bound collection is replaced.</summary>
    private static void OnLocationsChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        var map = (HeatMap)bindable;

        if (oldValue is INotifyCollectionChanged oldCollection)
        {
            oldCollection.CollectionChanged -= map.OnCollectionChanged;
        }

        if (newValue is INotifyCollectionChanged newCollection)
        {
            newCollection.CollectionChanged += map.OnCollectionChanged;
        }

        map.Redraw();
    }

    private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => Redraw();

    /// <summary>Rebuilds the heat layer from the current locations.</summary>
    private void Redraw()
    {
        MapElements.Clear();

        var records = Locations?.OfType<LocationRecord>().ToList();
        if (records is null || records.Count == 0)
        {
            return;
        }

        foreach (HeatPoint cell in HeatMapCalculator.BuildGrid(records))
        {
            Color fill = HeatMapCalculator.GetHeatColor(cell.Intensity);

            MapElements.Add(new Circle
            {
                Center = new Location(cell.Latitude, cell.Longitude),
                // Hotter cells are drawn slightly bigger so they glow over their neighbours.
                Radius = Distance.FromMeters(HeatRadiusMeters * (0.75 + 0.5 * cell.Intensity)),
                FillColor = fill,
                StrokeColor = Colors.Transparent,
                StrokeWidth = 0
            });
        }
    }
}
