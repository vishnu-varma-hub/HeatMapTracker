using HeatMapTracker.Models;

namespace HeatMapTracker.Data;

/// <summary>
/// Abstraction over location storage so the UI and services do not depend on SQLite directly.
/// </summary>
public interface ILocationRepository
{
    Task AddAsync(LocationRecord record);
    Task<IReadOnlyList<LocationRecord>> GetAllAsync();
    Task<int> CountAsync();
    Task ClearAsync();
}
