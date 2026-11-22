namespace NCBABudget.API.DTOs;

/// <summary>A challenge scenario returned from the API.</summary>
public class ScenarioDto
{
    public int Id { get; set; }
    public int CycleId { get; set; }
    public decimal TargetAmount { get; set; }
    public string AllocationMethod { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public decimal TotalCutsProposed { get; set; }
    public int LineCount { get; set; }
    public int PendingAppealsCount { get; set; }
    public List<ScenarioLineDto> Lines { get; set; } = new();
    public List<DeptImpactDto> DeptImpacts { get; set; } = new();
    public List<DeptImpactDto> DepartmentImpacts { get => DeptImpacts; set => DeptImpacts = value; }
}

/// <summary>A single line in a scenario showing the suggested cut for a cost line.</summary>
public class ScenarioLineDto
{
    public int Id { get; set; }
    public int CostLineId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string VendorName { get; set; } = string.Empty;
    public decimal OriginalCostKes { get; set; }
    public decimal SuggestedCut { get; set; }
    public decimal SuggestedCutKes { get => SuggestedCut; set => SuggestedCut = value; }
    public decimal RevisedCostKes { get; set; }
    public string? Rationale { get; set; }
    public bool IsProtected { get; set; }
}

/// <summary>Per-department impact summary within a scenario.</summary>
public class DeptImpactDto
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public decimal TotalCut { get; set; }
    public decimal TotalCutKes { get => TotalCut; set => TotalCut = value; }
    public decimal CutPct { get; set; }
    public int AffectedLinesCount { get; set; }
}

/// <summary>Payload for creating a new challenge scenario.</summary>
public class CreateScenarioDto
{
    public decimal TargetAmount { get; set; }
    public string AllocationMethod { get; set; } = "spendShare";
    public Dictionary<string, decimal>? MetricWeights { get; set; }
}

/// <summary>An appeal raised against a scenario by a department.</summary>
public class AppealDto
{
    public int Id { get; set; }
    public int ScenarioId { get; set; }
    public int DepartmentId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? Evidence { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? DecidedBy { get; set; }
    public DateTime? DecidedAt { get; set; }
    public string? DecisionNotes { get; set; }
}

/// <summary>Payload for raising an appeal.</summary>
public class CreateAppealDto
{
    public string Reason { get; set; } = string.Empty;
    public string? Evidence { get; set; }
}

/// <summary>Payload for deciding an appeal.</summary>
public class DecideAppealDto
{
    public string Decision { get; set; } = string.Empty;
    public string? DecisionNotes { get; set; }
    public string? Notes { get => DecisionNotes; set => DecisionNotes = value; }
    public decimal? RevisedCut { get; set; }
}

/// <summary>A department's response to a published scenario.</summary>
public class DeptResponseDto
{
    public int Id { get; set; }
    public int ScenarioId { get; set; }
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string ResponseStatus { get; set; } = string.Empty;
    public string? RespondedBy { get; set; }
    public DateTime? RespondedAt { get; set; }
}
