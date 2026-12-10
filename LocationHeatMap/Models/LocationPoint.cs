using SQLite;

namespace LocationHeatMap.Models;

/// <summary>
/// A single GPS reading captured by the location tracker.
/// Each instance maps to one row in the LocationPoints table.
/// </summary>
[Table("LocationPoints")]
public class LocationPoint
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    /// <summary>Horizontal accuracy in meters; null if the device didn't report it.</summary>
    public double? Accuracy { get; set; }

    /// <summary>When the reading was taken. Always stored in UTC to avoid time-zone bugs.</summary>
    [Indexed]
    public DateTime TimestampUtc { get; set; }
}