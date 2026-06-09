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

        // Устанавливаем текущий статус в Picker
        StatusPicker.SelectedIndex = incident.Status;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        _incident.Status = StatusPicker.SelectedIndex;

        // Обновляем статус
        await _service.UpdateIncidentStatus(_incident.Id, _incident.Status);

        // Добавляем комментарий
        if (!string.IsNullOrWhiteSpace(CommentEditor.Text))
            await _service.AddComment(_incident.Id, CommentEditor.Text, _currentUser);

        await Navigation.PopModalAsync();
    }
}