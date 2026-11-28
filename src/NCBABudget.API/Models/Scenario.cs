using System.ComponentModel.DataAnnotations.Schema;

namespace NCBABudget.API.Models;

/// <summary>A budget-challenge scenario that proposes cuts to reach a target amount.</summary>
public class ChallengeScenario
{
    public int Id { get; set; }
    public int CycleId { get; set; }
    public decimal TargetAmount { get; set; }
    public string AllocationMethod { get; set; } = "WeightedMetrics";
    public ScenarioStatus Status { get; set; } = ScenarioStatus.Draft;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public BudgetCycle Cycle { get; set; } = null!;
    public ICollection<ScenarioLine> Lines { get; set; } = new List<ScenarioLine>();
    [NotMapped]
    public ICollection<ScenarioLine> ScenarioLines { get => Lines; set => Lines = value; }
    public ICollection<DeptChallengeResponse> DeptResponses { get; set; } = new List<DeptChallengeResponse>();
    public ICollection<Appeal> Appeals { get; set; } = new List<Appeal>();
}

/// <summary>A specific cost-line cut proposed within a ChallengeScenario.</summary>
public class ScenarioLine
{
    public int Id { get; set; }
    public int ScenarioId { get; set; }
    public int CostLineId { get; set; }
    public decimal SuggestedCut { get; set; }
    public string? Rationale { get; set; }
    public bool IsProtected { get; set; }

    // Navigation
    public ChallengeScenario Scenario { get; set; } = null!;
    public CostLine CostLine { get; set; } = null!;
}

/// <summary>A department's formal response to a challenge scenario.</summary>
public class DeptChallengeResponse
{
    public int Id { get; set; }
    public int ScenarioId { get; set; }
    public int DepartmentId { get; set; }
    public string ResponseStatus { get; set; } = "Pending";
    public string? RespondedBy { get; set; }
    public DateTime? RespondedAt { get; set; }

    // Navigation
    public ChallengeScenario Scenario { get; set; } = null!;
    public Department Department { get; set; } = null!;
}

/// <summary>A formal appeal raised by a department against a ScenarioLine cut.</summary>
public class Appeal
{
    public int Id { get; set; }
    public int ScenarioId { get; set; }
    public int DepartmentId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? Evidence { get; set; }
    public AppealStatus Status { get; set; } = AppealStatus.Pending;
    public string? DecidedBy { get; set; }
    public DateTime? DecidedAt { get; set; }
    public string? DecisionNotes { get; set; }

    // Navigation
    public ChallengeScenario Scenario { get; set; } = null!;
    public Department Department { get; set; } = null!;
}
