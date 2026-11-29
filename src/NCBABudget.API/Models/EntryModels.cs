namespace NCBABudget.API.Models;

/// <summary>Audit record when a Commercial Services preparer overrides computed pricing with a custom amount.</summary>
public class CostLineAdjustment
{
    public int Id { get; set; }
    public int CostLineId { get; set; }
    public decimal ComputedBaseNative { get; set; }
    public decimal CustomBaseNative { get; set; }
    public decimal FinalCostInKes { get; set; }
    public string Justification { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public CostLine CostLine { get; set; } = null!;
}

/// <summary>Resolution decision matching a departmental proposal to vendor services/cost lines.</summary>
public class ProposalMatch
{
    public int Id { get; set; }
    public int ProposalId { get; set; }
    /// <summary>Merged | NewService | NewVendor | Returned</summary>
    public string Decision { get; set; } = string.Empty;
    public int? TargetVendorServiceId { get; set; }
    public int? CreatedCostLineId { get; set; }
    public string? Note { get; set; }
    public string DecidedBy { get; set; } = string.Empty;
    public DateTime DecidedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Proposal Proposal { get; set; } = null!;
    public VendorService? TargetVendorService { get; set; }
    public CostLine? CreatedCostLine { get; set; }
}
