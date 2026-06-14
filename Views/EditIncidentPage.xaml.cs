using SecurityIncidentMobile.Models;
using SecurityIncidentMobile.Services;

namespace SecurityIncidentMobile.Views;

public partial class EditIncidentPage : ContentPage
{
    private readonly FirebaseService _service = new();
    private readonly Incident _incident;
    private readonly string _currentUser;

    public EditIncidentPage(Incident incident, string currentUser)
    {
        InitializeComponent();
        _incident = incident;
        _currentUser = currentUser;

        // Приводим Status к int для Picker
        StatusPicker.SelectedIndex = (int)incident.Status;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        // Приводим int обратно к IncidentStatus
        _incident.Status = (IncidentStatus)StatusPicker.SelectedIndex;

        // Обновляем статус
        await _service.UpdateIncidentStatus(_incident.Id, (int)_incident.Status);

        // Добавляем комментарий через новый метод AddCommentToIncident
        if (!string.IsNullOrWhiteSpace(CommentEditor.Text))
            await _service.AddCommentToIncident(_incident.Id, CommentEditor.Text, _currentUser);

        await Navigation.PopModalAsync();
    }
}