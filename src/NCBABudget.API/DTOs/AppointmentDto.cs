namespace NCBABudget.API.DTOs;

/// <summary>Role appointment returned from the API.</summary>
public class AppointmentDto
{
    /// <summary>Appointment ID.</summary>
    public int Id { get; set; }

    /// <summary>Cycle ID.</summary>
    public int CycleId { get; set; }

    /// <summary>Azure AD object ID of the appointed user.</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>Display name of the appointed user.</summary>
    public string? DisplayName { get; set; }

    /// <summary>Role assigned: FinanceResource, Preparer, Reviewer, etc.</summary>
    public string Role { get; set; } = string.Empty;

    /// <summary>Scope of the appointment (e.g. department code or "all").</summary>
    public string? Scope { get; set; }

    /// <summary>Appointment start date.</summary>
    public DateTime StartDate { get; set; }

    /// <summary>Appointment end date.</summary>
    public DateTime EndDate { get; set; }

    /// <summary>Appointment status: Pending, Confirmed, Withdrawn.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Azure AD object ID of the appointer.</summary>
    public string AppointedBy { get; set; } = string.Empty;

    /// <summary>UTC time the appointee confirmed.</summary>
    public DateTime? ConfirmedAt { get; set; }
}

/// <summary>Payload for creating a new role appointment.</summary>
public class CreateAppointmentDto
{
    /// <summary>Azure AD object ID of the user to appoint.</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>Display name (for audit).</summary>
    public string? DisplayName { get; set; }

    /// <summary>Role: FinanceResource | Preparer | Reviewer.</summary>
    public string Role { get; set; } = string.Empty;

    /// <summary>Scope (department code or "all").</summary>
    public string? Scope { get; set; }

    /// <summary>Appointment start date.</summary>
    public DateTime StartDate { get; set; }

    /// <summary>Appointment end date.</summary>
    public DateTime EndDate { get; set; }
}
