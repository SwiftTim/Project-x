namespace NCBABudget.API.DTOs;

/// <summary>Represents a budget cycle returned from the API.</summary>
public class CycleDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int BaselineYear { get; set; }
    public decimal DefaultCpiPct { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<CycleStageDto> Stages { get; set; } = new();
}

/// <summary>Represents a single stage within a budget cycle.</summary>
public class CycleStageDto
{
    public int Id { get; set; }
    public int CycleId { get; set; }
    public int StageNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? OpenDate { get; set; }
    public DateTime? CloseDate { get; set; }
    public string? OwnerId { get; set; }
}

/// <summary>Payload for creating a new budget cycle.</summary>
public class CreateCycleDto
{
    public string Name { get; set; } = string.Empty;
    public int Year { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int BaselineYear { get; set; }
    public decimal DefaultCpiPct { get; set; }
}

/// <summary>Snapshot of a cycle at a particular stage.</summary>
public class CycleSnapshotDto
{
    public int Id { get; set; }
    public int CycleId { get; set; }
    public int StageNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
}
