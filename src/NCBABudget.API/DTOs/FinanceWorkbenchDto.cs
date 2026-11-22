namespace NCBABudget.API.DTOs;

/// <summary>Finance workbench grouped queues.</summary>
public class FinanceWorkbenchDto
{
    public int CycleId { get; set; }
    public int TotalLinesInScope { get; set; }
    public int TotalValidated { get; set; }
    public int TotalPending { get; set; }
    public int TotalQueried { get; set; }
    public List<FinanceQueueItemDto> VendorMismatches { get; set; } = new();
    public List<FinanceQueueItemDto> TaxReview { get; set; } = new();
    public List<FinanceQueueItemDto> TaxReviews { get => TaxReview; set => TaxReview = value; }
    public List<FinanceQueueItemDto> FxUnconfirmed { get; set; } = new();
    public List<FinanceQueueItemDto> ActualsUnconfirmed { get; set; } = new();
    public List<FinanceQueueItemDto> PendingValidation { get; set; } = new();
    public decimal QueueTotalKes { get; set; }
    public int PendingCount { get; set; }
}

/// <summary>A single item in a Finance queue.</summary>
public class FinanceQueueItemDto
{
    public int CostLineId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string? SapVendorNumber { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public decimal BaseCost { get; set; }
    public string? TaxCode { get; set; }
    public decimal FxRate { get; set; }
    public decimal CostInKes { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string FinanceStatus { get; set; } = string.Empty;
    public bool HasOpenTaxQuery { get; set; }
    public List<string> Flags { get; set; } = new();
}

/// <summary>Payload for validating a cost line.</summary>
public class ValidateLineDto
{
    public string? Notes { get; set; }
}

/// <summary>Payload for raising a tax query on a cost line.</summary>
public class RaiseTaxQueryDto
{
    public string QueryText { get; set; } = string.Empty;
    public string? AssignedTo { get; set; }
}

/// <summary>Payload for bulk-validating multiple cost lines.</summary>
public class BulkValidateDto
{
    public List<int> CostLineIds { get; set; } = new();
    public IEnumerable<int> LineIds { get => CostLineIds; set => CostLineIds = value.ToList(); }
    public decimal SamplingPct { get; set; }
    public string? Notes { get; set; }
}

/// <summary>Finance validation certificate information.</summary>
public class FinanceCertificateDto
{
    public int CycleId { get; set; }
    public string CertificateRef { get; set; } = string.Empty;
    public string CertificateId { get => CertificateRef; set => CertificateRef = value; }
    public string IssuedBy { get; set; } = string.Empty;
    public DateTime IssuedAt { get; set; }
    public int TotalLinesReviewed { get; set; }
    public int LinesValidated { get; set; }
    public int TotalLinesValidated { get => LinesValidated; set => LinesValidated = value; }
    public decimal CoveragePercentage { get; set; }
    public decimal TotalKesValidated { get; set; }
    public string GateStatus { get; set; } = "PASSED";
    public string Attestation { get; set; } = string.Empty;
    public List<string> SamplingLog { get; set; } = new();
}

/// <summary>Payload for issuing a Finance certificate.</summary>
public class IssueCertificateDto
{
    public string Attestation { get; set; } = string.Empty;
    public decimal SamplingPct { get; set; }
}
