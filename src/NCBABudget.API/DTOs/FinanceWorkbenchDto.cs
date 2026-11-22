namespace NCBABudget.API.DTOs;

/// <summary>Finance workbench grouped queues.</summary>
public class FinanceWorkbenchDto
{
    /// <summary>Cycle ID this workbench covers.</summary>
    public int CycleId { get; set; }

    /// <summary>Lines where the invoice vendor differs from the SAP vendor.</summary>
    public List<FinanceQueueItemDto> VendorMismatches { get; set; } = new();

    /// <summary>Lines pending tax treatment review.</summary>
    public List<FinanceQueueItemDto> TaxReview { get; set; } = new();

    /// <summary>Lines where the FX rate is unconfirmed.</summary>
    public List<FinanceQueueItemDto> FxUnconfirmed { get; set; } = new();

    /// <summary>Lines where actuals cannot be confirmed.</summary>
    public List<FinanceQueueItemDto> ActualsUnconfirmed { get; set; } = new();

    /// <summary>Running total of KES across all queues.</summary>
    public decimal QueueTotalKes { get; set; }

    /// <summary>Count of items still requiring action.</summary>
    public int PendingCount { get; set; }
}

/// <summary>A single item in a Finance queue.</summary>
public class FinanceQueueItemDto
{
    /// <summary>Cost line ID.</summary>
    public int CostLineId { get; set; }

    /// <summary>Vendor name.</summary>
    public string VendorName { get; set; } = string.Empty;

    /// <summary>Service name.</summary>
    public string ServiceName { get; set; } = string.Empty;

    /// <summary>Department name.</summary>
    public string DepartmentName { get; set; } = string.Empty;

    /// <summary>Cost in KES.</summary>
    public decimal CostInKes { get; set; }

    /// <summary>Native currency code.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Current finance status.</summary>
    public string FinanceStatus { get; set; } = string.Empty;

    /// <summary>Flags describing why this line is in the queue.</summary>
    public List<string> Flags { get; set; } = new();
}

/// <summary>Payload for validating a cost line.</summary>
public class ValidateLineDto
{
    /// <summary>Validation notes.</summary>
    public string? Notes { get; set; }
}

/// <summary>Payload for raising a tax query on a cost line.</summary>
public class RaiseTaxQueryDto
{
    /// <summary>Query description.</summary>
    public string QueryText { get; set; } = string.Empty;

    /// <summary>Azure AD object ID of the person assigned to resolve this.</summary>
    public string? AssignedTo { get; set; }
}

/// <summary>Payload for bulk-validating multiple cost lines.</summary>
public class BulkValidateDto
{
    /// <summary>List of cost line IDs to validate.</summary>
    public List<int> CostLineIds { get; set; } = new();

    /// <summary>Sampling percentage applied (0–100).</summary>
    public decimal SamplingPct { get; set; }

    /// <summary>Validation notes for the bulk operation.</summary>
    public string? Notes { get; set; }
}

/// <summary>Finance validation certificate information.</summary>
public class FinanceCertificateDto
{
    /// <summary>Cycle ID.</summary>
    public int CycleId { get; set; }

    /// <summary>Certificate reference number.</summary>
    public string CertificateRef { get; set; } = string.Empty;

    /// <summary>Azure AD object ID of the issuer.</summary>
    public string IssuedBy { get; set; } = string.Empty;

    /// <summary>UTC issue timestamp.</summary>
    public DateTime IssuedAt { get; set; }

    /// <summary>Total KES validated.</summary>
    public decimal TotalKesValidated { get; set; }

    /// <summary>Number of lines validated.</summary>
    public int LinesValidated { get; set; }

    /// <summary>Sampling log entries.</summary>
    public List<string> SamplingLog { get; set; } = new();
}

/// <summary>Payload for issuing a Finance certificate.</summary>
public class IssueCertificateDto
{
    /// <summary>Issuer's attestation statement.</summary>
    public string Attestation { get; set; } = string.Empty;

    /// <summary>Sampling percentage applied to the validation process.</summary>
    public decimal SamplingPct { get; set; }
}
