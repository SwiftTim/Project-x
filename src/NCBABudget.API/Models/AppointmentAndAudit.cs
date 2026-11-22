namespace NCBABudget.API.Models;

/// <summary>Represents a delegated or appointed role within a budget cycle.</summary>
public class RoleAppointment
{
    public int Id { get; set; }
    public int CycleId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public CycleRole Role { get; set; }
    public string Scope { get; set; } = string.Empty; // e.g. "Tax & FX, Actuals" or Department ID
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    public string AppointedBy { get; set; } = string.Empty;
    public DateTime? ConfirmedAt { get; set; }

    // Navigation
    public BudgetCycle? Cycle { get; set; }
}

/// <summary>Finance validation record for an individual cost line.</summary>
public class FinanceValidation
{
    public int Id { get; set; }
    public int CostLineId { get; set; }
    public string ValidatedBy { get; set; } = string.Empty;
    public FinanceValidationStatus ValidationStatus { get; set; }
    public string Notes { get; set; } = string.Empty;
    public DateTime ValidatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public CostLine? CostLine { get; set; }
}

/// <summary>Tax query raised by the Finance Resource to the Tax Steward.</summary>
public class TaxQuery
{
    public int Id { get; set; }
    public int CostLineId { get; set; }
    public string QueryText { get; set; } = string.Empty;
    public string RaisedBy { get; set; } = string.Empty;
    public DateTime RaisedAt { get; set; } = DateTime.UtcNow;
    public string? AssignedTo { get; set; }
    public TaxQueryStatus Status { get; set; } = TaxQueryStatus.Open;
    public string? Resolution { get; set; }
    public DateTime? ResolvedAt { get; set; }

    // Navigation
    public CostLine? CostLine { get; set; }
}

/// <summary>Immutable audit log entry recording all changes.</summary>
public class AuditLog
{
    public long Id { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? OldValue { get; set; } // JSON
    public string? NewValue { get; set; } // JSON
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? IpAddress { get; set; }
    public int? CycleId { get; set; }
}
