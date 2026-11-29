namespace NCBABudget.API.DTOs;

public class EntryProgressDto
{
    public int CycleId { get; set; }
    public string CycleName { get; set; } = string.Empty;
    public int TotalLines { get; set; }
    public int ConfirmedLines { get; set; }
    public int UnconfirmedLines { get; set; }
    public int OpenProposals { get; set; }
    public int TotalVendors { get; set; }
    public int ConfirmedVendors { get; set; }
}

public class VendorQueueDto
{
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int TotalLines { get; set; }
    public int ConfirmedLines { get; set; }
    public decimal TotalKes { get; set; }
}

public class CostLineEntryDto
{
    public int Id { get; set; }
    public int VendorServiceId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string PricingBasis { get; set; } = string.Empty;
    public decimal? CpiPct { get; set; }
    public decimal? PriorYearBaseNative { get; set; }
    public decimal ComputedBaseNative { get; set; }
    public decimal BaseCost { get; set; }
    public bool IsCustom { get; set; }
    public bool IsAddition { get; set; }
    public bool IsProtected { get; set; }
    public string Currency { get; set; } = "KES";
    public decimal FxRate { get; set; }
    public int? TaxTreatmentId { get; set; }
    public string? TaxTreatmentCode { get; set; }
    public decimal TaxRate { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalCostInclTax { get; set; }
    public decimal CostInKes { get; set; }
    public string EntryStatus { get; set; } = "Unconfirmed";
    public string FinanceStatus { get; set; } = "Pending";
    public string? EvidenceUrl { get; set; }
    public string? LastAdjustmentJustification { get; set; }
}

public class VendorEntryDto
{
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public List<CostLineEntryDto> Lines { get; set; } = new();
}

public class ConfirmLineDto
{
    public decimal? CustomBaseNative { get; set; }
    public string? Justification { get; set; }
    public string? EvidenceUrl { get; set; }
}

public class ProposalEntryDto
{
    public int Id { get; set; }
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public string? SuggestedVendor { get; set; }
    public decimal CostEstimate { get; set; }
    public string Currency { get; set; } = "KES";
    public string? Rationale { get; set; }
    public string? Benefits { get; set; }
    public string? RoiEstimate { get; set; }
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
}

public class ResolveProposalDto
{
    /// <summary>Merged | NewService | NewVendor | Returned</summary>
    public string Decision { get; set; } = string.Empty;
    public int? TargetVendorServiceId { get; set; }
    public int? TargetVendorId { get; set; }
    public string? NewVendorName { get; set; }
    public string? NewVendorCountry { get; set; }
    public string? NewServiceName { get; set; }
    public string? Note { get; set; }
    public string? ReturnedReason { get; set; }
}

public class ProposalMatchResultDto
{
    public int ProposalId { get; set; }
    public string Decision { get; set; } = string.Empty;
    public int? TargetVendorServiceId { get; set; }
    public int? CreatedCostLineId { get; set; }
    public string DecidedBy { get; set; } = string.Empty;
    public DateTime DecidedAt { get; set; }
}

public class EntryCompletionCheckDto
{
    public int CycleId { get; set; }
    public bool IsReadyToClose { get; set; }
    public int UnconfirmedLinesCount { get; set; }
    public int UnmatchedProposalsCount { get; set; }
    public int CustomLinesMissingJustificationCount { get; set; }
    public List<string> BlockingReasons { get; set; } = new();
}
