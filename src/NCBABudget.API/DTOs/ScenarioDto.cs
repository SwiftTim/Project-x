namespace NCBABudget.API.DTOs;

/// <summary>A challenge scenario returned from the API.</summary>
public class ScenarioDto
{
    /// <summary>Unique identifier.</summary>
    public int Id { get; set; }

    /// <summary>Parent cycle ID.</summary>
    public int CycleId { get; set; }

    /// <summary>Target challenge amount in KES.</summary>
    public decimal TargetAmount { get; set; }

    /// <summary>Allocation method: spendShare, additionsFirst, utilizationBased, fairnessWeighted.</summary>
    public string AllocationMethod { get; set; } = string.Empty;

    /// <summary>Scenario status: Draft, Published, Finalised.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Azure AD object ID of the creator.</summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>UTC creation timestamp.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Detailed lines showing per-service suggested cuts.</summary>
    public List<ScenarioLineDto> Lines { get; set; } = new();

    /// <summary>Per-department impact summary.</summary>
    public List<DeptImpactDto> DeptImpacts { get; set; } = new();
}

/// <summary>A single line in a scenario showing the suggested cut for a cost line.</summary>
public class ScenarioLineDto
{
    /// <summary>Scenario line ID.</summary>
    public int Id { get; set; }

    /// <summary>Cost line ID.</summary>
    public int CostLineId { get; set; }

    /// <summary>Service name (denormalised).</summary>
    public string ServiceName { get; set; } = string.Empty;

    /// <summary>Vendor name (denormalised).</summary>
    public string VendorName { get; set; } = string.Empty;

    /// <summary>Suggested saving amount in KES.</summary>
    public decimal SuggestedCut { get; set; }

    /// <summary>Rationale for the cut.</summary>
    public string? Rationale { get; set; }

    /// <summary>Whether this line is protected from cuts.</summary>
    public bool IsProtected { get; set; }
}

/// <summary>Per-department impact summary within a scenario.</summary>
public class DeptImpactDto
{
    /// <summary>Department ID.</summary>
    public int DepartmentId { get; set; }

    /// <summary>Department name.</summary>
    public string DepartmentName { get; set; } = string.Empty;

    /// <summary>Total suggested cut for this department in KES.</summary>
    public decimal TotalCut { get; set; }

    /// <summary>Percentage of the department's total budget.</summary>
    public decimal CutPct { get; set; }
}

/// <summary>Payload for creating a new challenge scenario.</summary>
public class CreateScenarioDto
{
    /// <summary>Target challenge amount in KES.</summary>
    public decimal TargetAmount { get; set; }

    /// <summary>Allocation method: spendShare | additionsFirst | utilizationBased | fairnessWeighted.</summary>
    public string AllocationMethod { get; set; } = "spendShare";

    /// <summary>Optional metric weights (sum to 1.0).</summary>
    public Dictionary<string, decimal>? MetricWeights { get; set; }
}

/// <summary>An appeal raised against a scenario by a department.</summary>
public class AppealDto
{
    /// <summary>Appeal ID.</summary>
    public int Id { get; set; }

    /// <summary>Scenario ID.</summary>
    public int ScenarioId { get; set; }

    /// <summary>Department ID.</summary>
    public int DepartmentId { get; set; }

    /// <summary>Reason for the appeal.</summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>URL or text of supporting evidence.</summary>
    public string? Evidence { get; set; }

    /// <summary>Appeal status: Pending, Accepted, PartAccepted, Rejected.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Azure AD object ID of the decider.</summary>
    public string? DecidedBy { get; set; }

    /// <summary>UTC decision timestamp.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Decision notes.</summary>
    public string? DecisionNotes { get; set; }
}

/// <summary>Payload for raising an appeal.</summary>
public class CreateAppealDto
{
    /// <summary>Reason for the appeal.</summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>Supporting evidence URL or description.</summary>
    public string? Evidence { get; set; }
}

/// <summary>Payload for deciding an appeal.</summary>
public class DecideAppealDto
{
    /// <summary>Decision: accept | reject | partAccept.</summary>
    public string Decision { get; set; } = string.Empty;

    /// <summary>Decision notes.</summary>
    public string? DecisionNotes { get; set; }

    /// <summary>Revised cut amount (for partAccept).</summary>
    public decimal? RevisedCut { get; set; }
}

/// <summary>A department's response to a published scenario.</summary>
public class DeptResponseDto
{
    /// <summary>Response ID.</summary>
    public int Id { get; set; }

    /// <summary>Department ID.</summary>
    public int DepartmentId { get; set; }

    /// <summary>Department name.</summary>
    public string DepartmentName { get; set; } = string.Empty;

    /// <summary>Response status.</summary>
    public string ResponseStatus { get; set; } = string.Empty;

    /// <summary>Azure AD object ID of the responder.</summary>
    public string? RespondedBy { get; set; }

    /// <summary>UTC response timestamp.</summary>
    public DateTime? RespondedAt { get; set; }
}
