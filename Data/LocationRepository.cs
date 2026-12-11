using HeatMapTracker.Models;
using SQLite;

namespace HeatMapTracker.Data;

/// <summary>
/// SQLite-backed repository for <see cref="LocationRecord"/> rows.
/// The connection is created lazily on first use and the table is created if missing.
/// </summary>
public sealed class LocationRepository : ILocationRepository
{
    // Open read/write, create the file if needed, and allow use from several threads.
    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;

    private readonly string _databasePath;
    private readonly SemaphoreSlim _initLock = new(1, 1);
    private SQLiteAsyncConnection? _connection;

    public LocationRepository(string databasePath)
    {
        _databasePath = databasePath;
    }

    /// <summary>Returns an initialised connection, creating the table the first time.</summary>
    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_connection is not null)
        {
            return _connection;
        }

        await _initLock.WaitAsync();
        try
        {
            if (_connection is null)
            {
                var connection = new SQLiteAsyncConnection(_databasePath, Flags);
                await connection.CreateTableAsync<LocationRecord>();
                _connection = connection;
            }

            return _connection;
        }
        finally
        {
            _initLock.Release();
        }
    }

    public async Task AddAsync(LocationRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        var db = await GetConnectionAsync();
        await db.InsertAsync(record);
    }

    public async Task<IReadOnlyList<LocationRecord>> GetAllAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<LocationRecord>()
                       .OrderBy(r => r.TimestampUtc)
                       .ToListAsync();
    }

    public async Task<int> CountAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<LocationRecord>().CountAsync();
    }

    public async Task ClearAsync()
    {
        var db = await GetConnectionAsync();
        await db.DeleteAllAsync<LocationRecord>();
    }
}
