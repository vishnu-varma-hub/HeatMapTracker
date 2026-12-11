using SQLite;

namespace HeatMapTracker.Models;

/// <summary>
/// One saved GPS fix. Each instance maps to a row in the "Locations" SQLite table.
/// </summary>
[Table("Locations")]
public class LocationRecord
{
    /// <summary>Auto-incremented primary key.</summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>Latitude in decimal degrees.</summary>
    public double Latitude { get; set; }

    /// <summary>Longitude in decimal degrees.</summary>
    public double Longitude { get; set; }

    /// <summary>Reported accuracy in metres (null if the platform did not supply one).</summary>
    public double? Accuracy { get; set; }

    /// <summary>When the fix was taken (UTC). Indexed so time-based queries stay fast.</summary>
    [Indexed]
    public DateTime TimestampUtc { get; set; }
}
