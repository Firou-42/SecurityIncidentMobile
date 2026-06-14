using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using SecurityIncidentMobile.Models;
using SecurityIncidentMobile.Services;
using Plugin.LocalNotification;
using System.Diagnostics;

namespace SecurityIncidentMobile.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly FirebaseService _firebaseService = new();
    private readonly LocalDbService _localDb = new();
    private readonly string _currentUserLogin;
    private readonly string _currentUserFullName;

    private ObservableCollection<Incident> _incidents = new();
    public ObservableCollection<Incident> Incidents
    {
        get => _incidents;
        set { _incidents = value; OnPropertyChanged(); }
    }

    private ObservableCollection<Incident> _filteredIncidents = new();
    public ObservableCollection<Incident> FilteredIncidents
    {
        get => _filteredIncidents;
        set { _filteredIncidents = value; OnPropertyChanged(); }
    }

    private string _searchText = string.Empty;
    public string SearchText
    {
        get => _searchText;
        set
        {
            _searchText = value;
            OnPropertyChanged();
            ApplyFilters();
        }
    }

    private IncidentType? _filterType;
    public IncidentType? FilterType
    {
        get => _filterType;
        set { _filterType = value; OnPropertyChanged(); ApplyFilters(); }
    }

    private IncidentSeverity? _filterSeverity;
    public IncidentSeverity? FilterSeverity
    {
        get => _filterSeverity;
        set { _filterSeverity = value; OnPropertyChanged(); ApplyFilters(); }
    }

    private IncidentStatus? _filterStatus;
    public IncidentStatus? FilterStatus
    {
        get => _filterStatus;
        set { _filterStatus = value; OnPropertyChanged(); ApplyFilters(); }
    }

    // Статистика
    private int _resolvedCount;
    public int ResolvedCount
    {
        get => _resolvedCount;
        set { _resolvedCount = value; OnPropertyChanged(); }
    }

    private int _localizedCount;
    public int LocalizedCount
    {
        get => _localizedCount;
        set { _localizedCount = value; OnPropertyChanged(); }
    }

    private double _avgResponseTime;
    public double AvgResponseTime
    {
        get => _avgResponseTime;
        set { _avgResponseTime = value; OnPropertyChanged(); }
    }

    private bool _isBusy;
    public bool IsBusy
    {
        get => _isBusy;
        set { _isBusy = value; OnPropertyChanged(); }
    }

    private bool _isOnline = true;
    public bool IsOnline
    {
        get => _isOnline;
        set { _isOnline = value; OnPropertyChanged(); OnPropertyChanged(nameof(CloudStatusText)); }
    }

    public string CloudStatusText => IsOnline ? "🟢 Онлайн" : "🔴 Оффлайн";

    // Переключатель статистики
    private bool _isWeekStats = true;
    public bool IsWeekStats
    {
        get => _isWeekStats;
        set { _isWeekStats = value; OnPropertyChanged(); }
    }

    private bool _isMonthStats;
    public bool IsMonthStats
    {
        get => _isMonthStats;
        set { _isMonthStats = value; OnPropertyChanged(); }
    }

    public List<IncidentType> IncidentTypes => Enum.GetValues(typeof(IncidentType)).Cast<IncidentType>().ToList();
    public List<IncidentSeverity> IncidentSeverities => Enum.GetValues(typeof(IncidentSeverity)).Cast<IncidentSeverity>().ToList();
    public List<IncidentStatus> IncidentStatuses => Enum.GetValues(typeof(IncidentStatus)).Cast<IncidentStatus>().ToList();

    public ICommand RefreshCommand { get; }
    public ICommand UpdateStatusCommand { get; }
    public ICommand AddTechnicalConclusionCommand { get; }
    public ICommand SetWeekStatsCommand { get; }
    public ICommand SetMonthStatsCommand { get; }
    public ICommand ResetFiltersCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    public MainViewModel(string userLogin, string userFullName)
    {
        _currentUserLogin = userLogin;
        _currentUserFullName = userFullName;

        RefreshCommand = new Command(async () => await LoadIncidents());
        UpdateStatusCommand = new Command<Incident>(async (inc) => await ChangeStatus(inc));
        AddTechnicalConclusionCommand = new Command<Incident>(async (inc) => await ShowTechnicalConclusionDialog(inc));
        SetWeekStatsCommand = new Command(() => { IsWeekStats = true; IsMonthStats = false; UpdateStatistics(); });
        SetMonthStatsCommand = new Command(() => { IsWeekStats = false; IsMonthStats = true; UpdateStatistics(); });
        ResetFiltersCommand = new Command(ResetFilters);

        IsWeekStats = true;
        IsMonthStats = false;

        Task.Run(async () => await LoadIncidents());
        StartRealtimeSubscription();
        StartNetworkMonitoring();
        StartStaleIncidentMonitor();
    }

    private void ResetFilters()
    {
        SearchText = string.Empty;
        FilterType = null;
        FilterSeverity = null;
        FilterStatus = null;

        OnPropertyChanged(nameof(FilterType));
        OnPropertyChanged(nameof(FilterSeverity));
        OnPropertyChanged(nameof(FilterStatus));

        ApplyFilters();
    }

    private async Task LoadIncidents()
    {
        IsBusy = true;
        try
        {
            Debug.WriteLine($"=== LoadIncidents START for user: {_currentUserLogin} ===");

            var incidents = await _firebaseService.LoadAssignedIncidents(_currentUserLogin, false);

            Debug.WriteLine($"Loaded incidents count: {incidents.Count}");

            Incidents.Clear();
            foreach (var inc in incidents)
            {
                Debug.WriteLine($"Adding incident: {inc.Id} - {inc.Title}");
                Incidents.Add(inc);
            }

            ApplyFilters();
            UpdateStatistics();

            Debug.WriteLine($"=== LoadIncidents END, Incidents count: {Incidents.Count} ===");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"ERROR in LoadIncidents: {ex.Message}");
        }
        IsBusy = false;
    }

    private void ApplyFilters()
    {
        var filtered = Incidents.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            filtered = filtered.Where(i =>
                i.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                (i.AffectedSystem != null && i.AffectedSystem.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) ||
                (i.ExternalComment != null && i.ExternalComment.Contains(SearchText, StringComparison.OrdinalIgnoreCase)));
        }

        if (FilterType.HasValue)
            filtered = filtered.Where(i => i.Type == FilterType.Value);

        if (FilterSeverity.HasValue)
            filtered = filtered.Where(i => i.Severity == FilterSeverity.Value);

        if (FilterStatus.HasValue)
            filtered = filtered.Where(i => i.Status == FilterStatus.Value);

        FilteredIncidents.Clear();
        var sorted = filtered.OrderByDescending(i => i.Severity).ThenByDescending(i => i.DetectionDate);
        foreach (var inc in sorted)
            FilteredIncidents.Add(inc);
    }

    private void UpdateStatistics()
    {
        var periodStart = IsWeekStats ? DateTime.Now.AddDays(-7) : DateTime.Now.AddMonths(-1);
        var periodIncidents = Incidents.Where(i => i.DetectionDate >= periodStart);

        ResolvedCount = periodIncidents.Count(i => i.Status == IncidentStatus.Устранён);
        LocalizedCount = periodIncidents.Count(i => i.Status == IncidentStatus.Локализован);

        var responded = periodIncidents.Where(i => i.Status != IncidentStatus.Зарегистрирован);
        if (responded.Any())
        {
            AvgResponseTime = Math.Round(responded.Average(i =>
                (DateTime.Now - i.DetectionDate).TotalHours), 1);
        }
        else
        {
            AvgResponseTime = 0;
        }
    }

    private async Task ChangeStatus(Incident incident)
    {
        try
        {
            if (incident == null) return;

            var nextStatus = GetNextStatus(incident.Status);
            incident.Status = nextStatus;
            await _firebaseService.UpdateIncident(incident);

            var idx = Incidents.IndexOf(incident);
            if (idx >= 0)
            {
                Incidents[idx] = incident;
            }

            ApplyFilters();
            UpdateStatistics();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    private IncidentStatus GetNextStatus(IncidentStatus current)
    {
        return current switch
        {
            IncidentStatus.Зарегистрирован => IncidentStatus.В_Анализе,
            IncidentStatus.В_Анализе => IncidentStatus.Локализован,
            IncidentStatus.Локализован => IncidentStatus.Устранён,
            _ => current
        };
    }

    private async Task ShowTechnicalConclusionDialog(Incident incident)
    {
        try
        {
            if (incident == null)
            {
                return;
            }

            var result = await Application.Current.MainPage.DisplayPromptAsync(
                "Техническое заключение",
                "Введите описание проведённых контрмер (до 250 символов):",
                "OK",
                "Отмена",
                "Введите текст...",
                250,
                Keyboard.Text);

            if (!string.IsNullOrWhiteSpace(result))
            {
                await _firebaseService.AddTechnicalConclusion(incident.Id, result, _currentUserLogin);
                await Application.Current.MainPage.DisplayAlert("Успех", "Заключение добавлено", "OK");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"ShowTechnicalConclusionDialog error: {ex.Message}");
        }
    }

    private void StartRealtimeSubscription()
    {
        _firebaseService.SubscribeToIncidents().Subscribe(async args =>
        {
            if (args.Object?.AssignedUserId?.ToLower() == _currentUserLogin.ToLower())
            {
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    var existing = Incidents.FirstOrDefault(i => i.Id == args.Object.Id);
                    if (existing != null)
                    {
                        var idx = Incidents.IndexOf(existing);
                        Incidents[idx] = args.Object;
                    }
                    else
                    {
                        Incidents.Add(args.Object);
                        CheckAndNotifyCritical(args.Object);
                    }
                    ApplyFilters();
                    UpdateStatistics();
                });
            }
        });
    }

    private void CheckAndNotifyCritical(Incident incident)
    {
        if (incident.Severity == IncidentSeverity.Высокий ||
            incident.Severity == IncidentSeverity.Критический)
        {
            ShowNotification("🚨 КРИТИЧЕСКИЙ ИНЦИДЕНТ",
                $"{incident.Title}\nТребуется немедленное реагирование!");
        }
    }

    private void ShowNotification(string title, string message)
    {
        var request = new NotificationRequest
        {
            NotificationId = new Random().Next(1, 10000),
            Title = title,
            Description = message,
            Schedule = new NotificationRequestSchedule { NotifyTime = DateTime.Now.AddSeconds(1) }
        };
        LocalNotificationCenter.Current.Show(request);
    }

    private void StartNetworkMonitoring()
    {
        var timer = new Timer(async _ =>
        {
            var isOnline = await CheckInternetConnectivity();
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                IsOnline = isOnline;
                if (isOnline)
                {
                    Task.Run(async () => await LoadIncidents());
                }
            });
        }, null, 0, 5000);
    }

    private async Task<bool> CheckInternetConnectivity()
    {
        try
        {
            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(3);
            var response = await client.GetAsync("https://www.google.com");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    private void StartStaleIncidentMonitor()
    {
        var timer = new Timer(async _ =>
        {
            var twoHoursAgo = DateTime.Now.AddHours(-2);
            var staleIncidents = Incidents.Where(i =>
                i.Status == IncidentStatus.В_Анализе &&
                i.DetectionDate < twoHoursAgo);

            foreach (var inc in staleIncidents)
            {
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    ShowNotification("⏰ Напоминание",
                        $"Инцидент {inc.Title} находится в статусе 'В анализе' более 2 часов");
                });
            }
        }, null, TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(10));
    }

    public void Cleanup()
    {
        _localDb.ClearCache();
        GC.Collect();
    }
}