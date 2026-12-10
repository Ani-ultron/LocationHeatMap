using SQLite;

namespace LocationHeatMap.Data;

/// <summary>Central place for database settings, so they aren't hard-coded in several classes.</summary>
public static class DatabaseConstants
{
    public const string DatabaseFilename = "locations.db3";

    public const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite |   // open for reading and writing
        SQLiteOpenFlags.Create |      // create the file if it doesn't exist
        SQLiteOpenFlags.SharedCache;  // allow safe multi-threaded access

    /// <summary>App-private folder on the device; survives app restarts.</summary>
    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
}