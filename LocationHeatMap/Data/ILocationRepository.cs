using LocationHeatMap.Models;

namespace LocationHeatMap.Data;

/// <summary>Abstraction over location storage, so callers don't depend on SQLite directly.</summary>
public interface ILocationRepository
{
    Task<int> AddAsync(LocationPoint point);
    Task<List<LocationPoint>> GetAllAsync();
    Task<int> CountAsync();
    Task DeleteAllAsync();
}