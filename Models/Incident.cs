namespace SecurityIncidentMobile.Models;

public enum IncidentSeverity
{
    Низкий = 0,
    Средний = 1,
    Высокий = 2,
    Критический = 3
}

public enum IncidentStatus
{
    Зарегистрирован = 0,
    В_Анализе = 1,
    Локализован = 2,
    Устранён = 3,
    Ложное_Срабатывание = 4
}

public enum IncidentType
{
    DDoS_атака = 0,
    Фишинг = 1,
    Брутфорс = 2,
    Утечка_данных = 3,
    Вредоносное_ПО = 4,
    Несанкционированный_доступ = 5
}

public class Incident
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;      // источник угрозы
    public string Description { get; set; } = string.Empty; // описание
    public string AffectedSystem { get; set; } = string.Empty;
    public IncidentType Type { get; set; } = IncidentType.DDoS_атака;
    public IncidentSeverity Severity { get; set; } = IncidentSeverity.Низкий;
    public IncidentStatus Status { get; set; } = IncidentStatus.Зарегистрирован;
    public DateTime DetectionDate { get; set; } = DateTime.Now;
    public string AssignedSpecialist { get; set; } = string.Empty;
    public string AssignedUserId { get; set; } = string.Empty;
    public string InternalComment { get; set; } = string.Empty;
    public string ExternalComment { get; set; } = string.Empty;
    public bool RequiresEscalation { get; set; } = false;
    public bool RequiresBlocking { get; set; } = false;
    public List<Comment> Comments { get; set; } = new();
}