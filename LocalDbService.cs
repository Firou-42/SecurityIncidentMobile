using SQLite;
using SecurityIncidentMobile.Models;
using System.Diagnostics;  // ← ДОБАВИТЬ ЭТУ СТРОКУ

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

        // Создаём таблицу без поля Comments (List<Comment> не поддерживается SQLite)
        await _database.CreateTableAsync<Incident>();

        // Создаём отдельную таблицу для комментариев
        await _database.CreateTableAsync<Comment>();
    }

    public async Task<List<Incident>> GetCachedIncidents(string userId)
    {
        await Init();
        try
        {
            return await _database!.Table<Incident>()
                .Where(i => i.AssignedUserId == userId)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"GetCachedIncidents error: {ex.Message}");
            return new List<Incident>();
        }
    }

    public async Task SaveIncident(Incident incident)
    {
        await Init();
        try
        {
            var existing = await _database!.Table<Incident>()
                .FirstOrDefaultAsync(i => i.Id == incident.Id);

            if (existing != null)
                await _database.UpdateAsync(incident);
            else
                await _database.InsertAsync(incident);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"SaveIncident error: {ex.Message}");
        }
    }

    public async Task DeleteIncident(string incidentId)
    {
        await Init();
        try
        {
            await _database!.DeleteAsync<Incident>(incidentId);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"DeleteIncident error: {ex.Message}");
        }
    }

    public async Task ClearCache()
    {
        await Init();
        try
        {
            await _database!.DeleteAllAsync<Incident>();
            await _database!.DeleteAllAsync<Comment>();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"ClearCache error: {ex.Message}");
        }
    }
}