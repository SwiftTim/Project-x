namespace NCBABudget.API.Models;

/// <summary>A budget-challenge scenario that proposes cuts to reach a target amount.</summary>
public class ChallengeScenario
{
    /// <summary>Primary key.</summary>
    public int Id { get; set; }

    /// <summary>Foreign key to BudgetCycle.</summary>
    public int CycleId { get; set; }

    /// <summary>Target total budget amount in KES after cuts.</summary>
    public decimal TargetAmount { get; set; }

    /// <summary>Allocation method used (e.g. "WeightedMetrics", "EqualShare").</summary>
    public string AllocationMethod { get; set; } = "WeightedMetrics";

    /// <summary>Status of this scenario.</summary>
    public ScenarioStatus Status { get; set; } = ScenarioStatus.Draft;

    /// <summary>Azure AD object ID of the user who generated the scenario.</summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>UTC timestamp when the scenario was created.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public BudgetCycle Cycle { get; set; } = null!;
    public ICollection<ScenarioLine> Lines { get; set; } = new List<ScenarioLine>();
    public ICollection<DeptChallengeResponse> DeptResponses { get; set; } = new List<DeptChallengeResponse>();
    public ICollection<Appeal> Appeals { get; set; } = new List<Appeal>();
}

/// <summary>A specific cost-line cut proposed within a ChallengeScenario.</summary>
public class ScenarioLine
{
    /// <summary>Primary key.</summary>
    public int Id { get; set; }

    /// <summary>Foreign key to ChallengeScenario.</summary>
    public int ScenarioId { get; set; }

    /// <summary>Foreign key to the CostLine being cut.</summary>
    public int CostLineId { get; set; }

    /// <summary>Suggested reduction amount in KES.</summary>
    public decimal SuggestedCut { get; set; }

    /// <summary>Algorithm rationale for this specific cut.</summary>
    public string? Rationale { get; set; }

    /// <summary>True if this line is protected and cannot be cut (contractual obligation, regulatory).</summary>
    public bool IsProtected { get; set; }

    // Navigation
    public ChallengeScenario Scenario { get; set; } = null!;
    public CostLine CostLine { get; set; } = null!;
}

/// <summary>A department's formal response to a challenge scenario.</summary>
public class DeptChallengeResponse
{
    /// <summary>Primary key.</summary>
    public int Id { get; set; }

    /// <summary>Foreign key to ChallengeScenario.</summary>
    public int ScenarioId { get; set; }

    /// <summary>Foreign key to Department.</summary>
    public int DepartmentId { get; set; }

    /// <summary>Response status (Pending / Accepted / PartiallyAccepted / Appealing).</summary>
    public string ResponseStatus { get; set; } = "Pending";

    /// <summary>Azure AD object ID of the responder.</summary>
    public string? RespondedBy { get; set; }

    /// <summary>UTC timestamp of the response.</summary>
    public DateTime? RespondedAt { get; set; }

    // Navigation
    public ChallengeScenario Scenario { get; set; } = null!;
    public Department Department { get; set; } = null!;
}

/// <summary>A formal appeal raised by a department against a ScenarioLine cut.</summary>
public class Appeal
{
    /// <summary>Primary key.</summary>
    public int Id { get; set; }

    /// <summary>Foreign key to ChallengeScenario.</summary>
    public int ScenarioId { get; set; }

    /// <summary>Foreign key to Department raising the appeal.</summary>
    public int DepartmentId { get; set; }

    /// <summary>Business reason for rejecting or contesting the cut.</summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>URL or description of supporting evidence.</summary>
    public string? Evidence { get; set; }

    /// <summary>Appeal outcome status.</summary>
    public AppealStatus Status { get; set; } = AppealStatus.Pending;

    /// <summary>Azure AD object ID of the Budget Controller who decided the appeal.</summary>
    public string? DecidedBy { get; set; }

    /// <summary>UTC timestamp of the decision.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Notes recorded by the decider.</summary>
    public string? DecisionNotes { get; set; }

    // Navigation
    public ChallengeScenario Scenario { get; set; } = null!;
    public Department Department { get; set; } = null!;
}
