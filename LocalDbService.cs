using SQLite;
using SecurityIncidentMobile.Models;

namespace SecurityIncidentMobile.Services;

public class LocalDbService
{
    private SQLiteAsyncConnection? _database;
    private readonly string _dbPath;

    public LocalDbService()
    {
        _dbPath = Path.Combine(FileSystem.AppDataDirectory, "incidents_cache.db");
    }

    private async Task Init()
    {
        if (_database != null) return;

        _database = new SQLiteAsyncConnection(_dbPath);
        await _database.CreateTableAsync<Incident>();
        await _database.CreateTableAsync<Comment>();
    }

    public async Task<List<Incident>> GetCachedIncidents(string userId)
    {
        await Init();
        return await _database!.Table<Incident>()
            .Where(i => i.AssignedUserId == userId)
            .ToListAsync();
    }

    public async Task SaveIncident(Incident incident)
    {
        await Init();
        var existing = await _database!.Table<Incident>()
            .FirstOrDefaultAsync(i => i.Id == incident.Id);

        if (existing != null)
            await _database.UpdateAsync(incident);
        else
            await _database.InsertAsync(incident);
    }

    public async Task DeleteIncident(string incidentId)
    {
        await Init();
        await _database!.DeleteAsync<Incident>(incidentId);
    }

    public async Task ClearCache()
    {
        await Init();
        await _database!.DeleteAllAsync<Incident>();
        await _database!.DeleteAllAsync<Comment>();
    }
}