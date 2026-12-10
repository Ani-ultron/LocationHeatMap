using LocationHeatMap.Models;
using SQLite;

namespace LocationHeatMap.Data;

/// <summary>SQLite-backed implementation of <see cref="ILocationRepository"/>.</summary>
public class LocationRepository : ILocationRepository
{
    private SQLiteAsyncConnection? _connection;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    /// <summary>
    /// Opens the connection and creates the table on first use (lazy initialization).
    /// The lock guarantees only one caller runs the setup, even if two calls arrive at once.
    /// </summary>
    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_connection is not null)
            return _connection;

        await _initLock.WaitAsync();
        try
        {
            if (_connection is null)
            {
                var connection = new SQLiteAsyncConnection(
                    DatabaseConstants.DatabasePath, DatabaseConstants.Flags);
                await connection.CreateTableAsync<LocationPoint>();
                _connection = connection;
            }
            return _connection;
        }
        finally
        {
            _initLock.Release();
        }
    }

    public async Task<int> AddAsync(LocationPoint point)
    {
        ArgumentNullException.ThrowIfNull(point);
        var db = await GetConnectionAsync();
        return await db.InsertAsync(point);
    }

    public async Task<List<LocationPoint>> GetAllAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<LocationPoint>()
                       .OrderBy(p => p.TimestampUtc)
                       .ToListAsync();
    }

    public async Task<int> CountAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<LocationPoint>().CountAsync();
    }

    public async Task DeleteAllAsync()
    {
        var db = await GetConnectionAsync();
        await db.DeleteAllAsync<LocationPoint>();
    }
}