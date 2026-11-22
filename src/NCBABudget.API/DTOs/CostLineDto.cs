namespace NCBABudget.API.DTOs;

/// <summary>A cost line returned from the API.</summary>
public class CostLineDto
{
    /// <summary>Unique identifier.</summary>
    public int Id { get; set; }

    /// <summary>Parent cycle ID.</summary>
    public int CycleId { get; set; }

    /// <summary>Linked vendor service ID.</summary>
    public int VendorServiceId { get; set; }

    /// <summary>Vendor service name (denormalised for display).</summary>
    public string ServiceName { get; set; } = string.Empty;

    /// <summary>Vendor name (denormalised).</summary>
    public string VendorName { get; set; } = string.Empty;

    /// <summary>Department name (denormalised).</summary>
    public string? DepartmentName { get; set; }

    /// <summary>Pricing basis: CPI, Fixed, or Contracted.</summary>
    public string PricingBasis { get; set; } = string.Empty;

    /// <summary>CPI percentage override for this line.</summary>
    public decimal? CpiPct { get; set; }

    /// <summary>Base cost in native currency before tax.</summary>
    public decimal BaseCost { get; set; }

    /// <summary>Tax treatment code.</summary>
    public string? TaxTreatmentCode { get; set; }

    /// <summary>Computed tax amount.</summary>
    public decimal TaxAmount { get; set; }

    /// <summary>Total cost including tax in native currency.</summary>
    public decimal TotalCostInclTax { get; set; }

    /// <summary>Native currency code, e.g. USD, GBP.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>FX rate to KES.</summary>
    public decimal FxRate { get; set; }

    /// <summary>Cost converted to KES.</summary>
    public decimal CostInKes { get; set; }

    /// <summary>Finance validation status.</summary>
    public string FinanceStatus { get; set; } = string.Empty;

    /// <summary>Azure AD object ID of Finance validator.</summary>
    public string? FinanceValidatedBy { get; set; }

    /// <summary>UTC time Finance validated this line.</summary>
    public DateTime? FinanceValidatedAt { get; set; }

    /// <summary>URL to supporting evidence document.</summary>
    public string? EvidenceUrl { get; set; }
}

/// <summary>Payload for updating pricing details on a cost line.</summary>
public class UpdateCostLineDto
{
    /// <summary>Pricing basis: CPI, Fixed, Contracted.</summary>
    public string PricingBasis { get; set; } = string.Empty;

    /// <summary>CPI percentage override.</summary>
    public decimal? CpiPct { get; set; }

    /// <summary>Base cost in native currency.</summary>
    public decimal BaseCost { get; set; }

    /// <summary>Tax treatment ID.</summary>
    public int? TaxTreatmentId { get; set; }

    /// <summary>Native currency code.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>FX rate to KES.</summary>
    public decimal FxRate { get; set; }
}

/// <summary>Payload for attaching evidence to a cost line.</summary>
public class AttachEvidenceDto
{
    /// <summary>URL of the evidence document (SharePoint, OneDrive, etc.).</summary>
    public string EvidenceUrl { get; set; } = string.Empty;
}
