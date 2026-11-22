namespace NCBABudget.API.DTOs;

/// <summary>Role appointment returned from the API.</summary>
public class AppointmentDto
{
    public int Id { get; set; }
    public int CycleId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string UserName { get => DisplayName ?? string.Empty; set => DisplayName = value; }
    public string UserEmail { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? Scope { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string AppointedBy { get; set; } = string.Empty;
    public DateTime? ConfirmedAt { get; set; }
}

/// <summary>Payload for creating a new role appointment.</summary>
public class CreateAppointmentDto
{
    public string UserId { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string UserName { get => DisplayName ?? string.Empty; set => DisplayName = value; }
    public string UserEmail { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? Scope { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
