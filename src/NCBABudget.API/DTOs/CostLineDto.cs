namespace NCBABudget.API.DTOs;

/// <summary>A cost line returned from the API.</summary>
public class CostLineDto
{
    public int Id { get; set; }
    public int CycleId { get; set; }
    public int VendorServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string VendorName { get; set; } = string.Empty;
    public string? SapVendorNumber { get; set; }
    public string? ProjectOwner { get; set; }
    public string? DepartmentName { get; set; }
    public string? Country { get; set; }
    public string PricingBasis { get; set; } = string.Empty;
    public decimal? CpiPct { get; set; }
    public decimal BaseCost { get; set; }
    public int? TaxTreatmentId { get; set; }
    public string? TaxTreatmentCode { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalCostInclTax { get; set; }
    public string Currency { get; set; } = string.Empty;
    public decimal FxRate { get; set; }
    public decimal CostInKes { get; set; }
    public string FinanceStatus { get; set; } = string.Empty;
    public string? FinanceValidatedBy { get; set; }
    public DateTime? FinanceValidatedAt { get; set; }
    public string? EvidenceUrl { get; set; }
}

/// <summary>Payload for updating pricing details on a cost line.</summary>
public class UpdateCostLineDto
{
    public string PricingBasis { get; set; } = string.Empty;
    public decimal? CpiPct { get; set; }
    public decimal BaseCost { get; set; }
    public int? TaxTreatmentId { get; set; }
    public string Currency { get; set; } = string.Empty;
    public decimal FxRate { get; set; }
}

/// <summary>Payload for attaching evidence to a cost line.</summary>
public class AttachEvidenceDto
{
    public string EvidenceUrl { get; set; } = string.Empty;
}
