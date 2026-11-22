namespace NCBABudget.API.DTOs;

/// <summary>
/// Represents a budget cycle returned from the API.
/// </summary>
public class CycleDto
{
    /// <summary>Unique identifier.</summary>
    public int Id { get; set; }

    /// <summary>Descriptive name, e.g. "FY2026 Budget".</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Planning year, e.g. 2026.</summary>
    public int Year { get; set; }

    /// <summary>Lifecycle status of the cycle.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Cycle start date.</summary>
    public DateTime StartDate { get; set; }

    /// <summary>Cycle end date.</summary>
    public DateTime EndDate { get; set; }

    /// <summary>Baseline year used for CPI calculations.</summary>
    public int BaselineYear { get; set; }

    /// <summary>Default CPI percentage applied to cost lines.</summary>
    public decimal DefaultCpiPct { get; set; }

    /// <summary>Azure AD object ID of the creator.</summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>UTC timestamp of creation.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Ordered list of cycle stages.</summary>
    public List<CycleStageDto> Stages { get; set; } = new();
}

/// <summary>
/// Represents a single stage within a budget cycle.
/// </summary>
public class CycleStageDto
{
    /// <summary>Stage record ID.</summary>
    public int Id { get; set; }

    /// <summary>Stage number 0–8.</summary>
    public int StageNumber { get; set; }

    /// <summary>Human-readable stage name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Current status of this stage.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Date the stage was opened.</summary>
    public DateTime? OpenDate { get; set; }

    /// <summary>Date the stage was closed.</summary>
    public DateTime? CloseDate { get; set; }

    /// <summary>Azure AD object ID of the stage owner.</summary>
    public string? OwnerId { get; set; }
}

/// <summary>
/// Payload for creating a new budget cycle.
/// </summary>
public class CreateCycleDto
{
    /// <summary>Human-readable name for the cycle.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Planning year.</summary>
    public int Year { get; set; }

    /// <summary>Cycle start date.</summary>
    public DateTime StartDate { get; set; }

    /// <summary>Cycle end date.</summary>
    public DateTime EndDate { get; set; }

    /// <summary>Baseline year for CPI.</summary>
    public int BaselineYear { get; set; }

    /// <summary>Default CPI percentage (e.g. 5.5 for 5.5%).</summary>
    public decimal DefaultCpiPct { get; set; }
}

/// <summary>
/// Snapshot of a cycle at a particular stage.
/// </summary>
public class CycleSnapshotDto
{
    /// <summary>Snapshot record ID.</summary>
    public int Id { get; set; }

    /// <summary>Parent cycle ID.</summary>
    public int CycleId { get; set; }

    /// <summary>Stage number at which the snapshot was taken.</summary>
    public int StageNumber { get; set; }

    /// <summary>UTC time the snapshot was created.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Azure AD object ID of the creator.</summary>
    public string CreatedBy { get; set; } = string.Empty;
}
