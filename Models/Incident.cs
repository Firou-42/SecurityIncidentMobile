namespace SecurityIncidentMobile.Models;

public class Incident
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AssignedUserId { get; set; } = string.Empty;
    public string AssignedSpecialist { get; set; } = string.Empty;
    public int Status { get; set; }
    public int Severity { get; set; }
    public bool HasErrors { get; set; }
}