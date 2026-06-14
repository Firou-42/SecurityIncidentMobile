using Firebase.Database;
using Firebase.Database.Query;
using Firebase.Database.Streaming;
using SecurityIncidentMobile.Models;
using System.Diagnostics;

namespace SecurityIncidentMobile.Services;

public class FirebaseService
{
    private readonly FirebaseClient _firebase = new("https://securityincidenttracker-default-rtdb.europe-west1.firebasedatabase.app");
    private readonly LocalDbService _localDb = new();

    public async Task<User?> GetUserAsync(string login)
    {
        try
        {
            return await _firebase
                .Child("Users")
                .Child(login.ToLower())
                .OnceSingleAsync<User>();
        }
        catch { return null; }
    }

    // Получение всех инцидентов с реального времени
    public IObservable<FirebaseEvent<Incident>> SubscribeToIncidents()
    {
        return _firebase.Child("Incidents").AsObservable<Incident>();
    }

    // Загрузка назначенных инцидентов (с кэшированием)
    public async Task<List<Incident>> LoadAssignedIncidents(string userId, bool forceRefresh = false)
    {
        try
        {
            // Пытаемся загрузить из Firebase
            var allIncidents = await _firebase
                .Child("Incidents")
                .OnceAsync<Incident>();

            var assigned = allIncidents
                .Where(i => i.Object.AssignedUserId?.ToLower() == userId.ToLower())
                .Select(i => i.Object)
                .ToList();

            // Сохраняем в кэш
            foreach (var inc in assigned)
                await _localDb.SaveIncident(inc);

            return assigned;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Ошибка загрузки из Firebase: {ex.Message}");
            // Оффлайн-режим — берём из кэша
            return await _localDb.GetCachedIncidents(userId);
        }
    }

    public async Task UpdateIncident(Incident incident)
    {
        await _firebase
            .Child("Incidents")
            .Child(incident.Id)
            .PatchAsync(incident);

        // Обновляем кэш
        await _localDb.SaveIncident(incident);
    }

    public async Task UpdateIncidentStatus(string incidentId, int newStatus)
    {
        await _firebase
            .Child("Incidents")
            .Child(incidentId)
            .Child("Status")
            .PutAsync(newStatus);
    }

    public async Task AddTechnicalConclusion(string incidentId, string conclusion, string author)
    {
        var comment = new Comment
        {
            Text = conclusion,
            Author = author,
            Timestamp = DateTime.Now,
            IsTechnical = true
        };

        await _firebase.Child("Comments").Child(incidentId).PostAsync(comment);
    }

    public IObservable<FirebaseEvent<Comment>> GetCommentsStream(string incidentId)
    {
        return _firebase
            .Child("Comments")
            .Child(incidentId)
            .AsObservable<Comment>();
    }
    public async Task AddCommentToIncident(string incidentId, string commentText, string author)
    {
        var comment = new Comment
        {
            Text = commentText,
            Author = author,
            Timestamp = DateTime.Now,
            IsTechnical = false
        };

        await _firebase.Child("Comments").Child(incidentId).PostAsync(comment);
    }
}