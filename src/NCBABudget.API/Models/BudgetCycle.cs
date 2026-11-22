namespace NCBABudget.API.Models;

/// <summary>Represents an annual budget planning cycle.</summary>
public class BudgetCycle
{
    /// <summary>Primary key.</summary>
    public int Id { get; set; }

    /// <summary>Human-readable name, e.g. "2027 OPEX Budget".</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Budget year (four-digit).</summary>
    public int Year { get; set; }

    /// <summary>Lifecycle status of this cycle.</summary>
    public BudgetCycleStatus Status { get; set; } = BudgetCycleStatus.Draft;

    /// <summary>Date when the cycle officially opens.</summary>
    public DateTime StartDate { get; set; }

    /// <summary>Date when the cycle closes (Board approval target).</summary>
    public DateTime EndDate { get; set; }

    /// <summary>Fiscal year used as the cost baseline for CPI calculations.</summary>
    public int BaselineYear { get; set; }

    /// <summary>Default CPI escalation percentage applied to CPI-priced lines.</summary>
    public decimal DefaultCpiPct { get; set; }

    /// <summary>Azure AD object ID of the user who created the cycle.</summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>UTC timestamp when the cycle record was created.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    /// <summary>Stage gates belonging to this cycle.</summary>
    public ICollection<CycleStage> Stages { get; set; } = new List<CycleStage>();

    /// <summary>Point-in-time snapshots taken at stage boundaries.</summary>
    public ICollection<CycleSnapshot> Snapshots { get; set; } = new List<CycleSnapshot>();

    /// <summary>Cost lines budgeted under this cycle.</summary>
    public ICollection<CostLine> CostLines { get; set; } = new List<CostLine>();

    /// <summary>Department submissions for this cycle.</summary>
    public ICollection<DepartmentSubmission> DepartmentSubmissions { get; set; } = new List<DepartmentSubmission>();

    /// <summary>Challenge scenarios issued for this cycle.</summary>
    public ICollection<ChallengeScenario> ChallengeScenarios { get; set; } = new List<ChallengeScenario>();

    /// <summary>Role appointments scoped to this cycle.</summary>
    public ICollection<RoleAppointment> RoleAppointments { get; set; } = new List<RoleAppointment>();
}

/// <summary>Represents one of the nine stage gates within a BudgetCycle.</summary>
public class CycleStage
{
    /// <summary>Primary key.</summary>
    public int Id { get; set; }

    /// <summary>Foreign key to the owning BudgetCycle.</summary>
    public int CycleId { get; set; }

    /// <summary>Zero-based stage ordinal (0–8).</summary>
    public int StageNumber { get; set; }

    /// <summary>Descriptive name of the stage.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Current gate status.</summary>
    public StageStatus Status { get; set; } = StageStatus.Pending;

    /// <summary>UTC date/time the stage was opened.</summary>
    public DateTime? OpenDate { get; set; }

    /// <summary>UTC date/time the stage was closed.</summary>
    public DateTime? CloseDate { get; set; }

    /// <summary>Azure AD object ID of the user responsible for this stage.</summary>
    public string? OwnerId { get; set; }

    // Navigation
    public BudgetCycle Cycle { get; set; } = null!;
}

/// <summary>Point-in-time JSON snapshot of cycle data captured at a stage boundary.</summary>
public class CycleSnapshot
{
    /// <summary>Primary key.</summary>
    public int Id { get; set; }

    /// <summary>Foreign key to BudgetCycle.</summary>
    public int CycleId { get; set; }

    /// <summary>Stage number at which the snapshot was taken.</summary>
    public int StageNumber { get; set; }

    /// <summary>Serialised JSON blob of the full cost-line data at snapshot time.</summary>
    public string SnapshotData { get; set; } = "{}";

    /// <summary>UTC timestamp when the snapshot was created.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Azure AD object ID of the user who triggered the snapshot.</summary>
    public string CreatedBy { get; set; } = string.Empty;

    // Navigation
    public BudgetCycle Cycle { get; set; } = null!;
}
