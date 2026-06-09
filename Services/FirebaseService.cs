using Firebase.Database;
using Firebase.Database.Query;
using Firebase.Database.Streaming;
using Microsoft.Maui.Storage;
using SecurityIncidentMobile.Models;

namespace SecurityIncidentMobile.Services;

public class FirebaseService
{
    private readonly FirebaseClient _firebase = new("https://securityincidenttracker-default-rtdb.europe-west1.firebasedatabase.app");

    public IObservable<Firebase.Database.Streaming.FirebaseEvent<Incident>> GetIncidentsStream()
    {
        return _firebase.Child("Incidents").AsObservable<Incident>();
    }
    public async Task<User?> GetUserAsync(string login)
    {
        try
        {
            var user = await _firebase
                .Child("Users")
                .Child(login.ToLower())
                .OnceSingleAsync<User>();
            return user;
        }
        catch { return null; }
    }
    public async Task UpdateIncidentStatus(string incidentId, int newStatus)
    {
        await _firebase
            .Child("Incidents")
            .Child(incidentId)
            .Child("Status")
            .PutAsync(newStatus);
    }
    public async Task AddComment(string incidentId, string commentText, string author)
    {
        var comment = new
        {
            Text = commentText,
            Author = author,
            Timestamp = DateTime.Now.ToString("o")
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
}