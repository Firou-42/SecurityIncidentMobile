using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using SecurityIncidentMobile.Models;
using SecurityIncidentMobile.Services;
using Plugin.LocalNotification;

namespace SecurityIncidentMobile.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly FirebaseService _service = new();
    public ObservableCollection<Incident> Incidents { get; } = new();

    public ICommand UpdateStatusCommand { get; }

    private bool _isBusy;
    public bool IsBusy
    {
        get => _isBusy;
        set { _isBusy = value; OnPropertyChanged(); }
    }

    public MainViewModel(string currentUserLogin)
    {
        UpdateStatusCommand = new Command<Incident>(async (incident) => await ChangeStatus(incident));

        _service.GetIncidentsStream().Subscribe(args =>
        {
            if (args.Object != null)
            {
                // Приводим все к нижнему регистру для надежности сравнения
                string currentUser = currentUserLogin.ToLower().Trim();
                string assignedUser = (args.Object.AssignedUserId ?? "").ToLower().Trim();
                string assignedSpec = (args.Object.AssignedSpecialist ?? "").ToLower().Trim();

                // Проверка: назначено ли на этого пользователя?
                bool isAssigned = (assignedUser == currentUser) || (assignedSpec == currentUser);

                if (isAssigned)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        // Проверяем, нет ли уже такого инцидента в списке (чтобы не было дублей)
                        var existing = Incidents.FirstOrDefault(i => i.Id == args.Object.Id);
                        if (existing == null)
                        {
                            Incidents.Add(args.Object);
                        }
                    });
                }
            }
        });
    }

    private async Task ChangeStatus(Incident incident)
    {
        IsBusy = true;
        // Логика: если 0 (Новый), меняем на 1 (В работе), иначе на 0
        int nextStatus = incident.Status == 0 ? 1 : 0;

        await _service.UpdateIncidentStatus(incident.Id, nextStatus);

        // Обновляем локально, чтобы UI перерисовался
        incident.Status = nextStatus;
        IsBusy = false;
    }

    // Стандартная реализация INotifyPropertyChanged
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    private void ShowNotification(string title, string message)
    {
        var request = new NotificationRequest
        {
            NotificationId = 100,
            Title = title,
            Description = message,
            Schedule = new NotificationRequestSchedule { NotifyTime = DateTime.Now.AddSeconds(1) }
        };
        LocalNotificationCenter.Current.Show(request);
    }
}