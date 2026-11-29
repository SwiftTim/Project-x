namespace NCBABudget.API.Models;

/// <summary>A single budgeted cost line linking a cycle, vendor service, and pricing details.</summary>
public class CostLine
{
    /// <summary>Primary key.</summary>
    public int Id { get; set; }

    /// <summary>Foreign key to the BudgetCycle.</summary>
    public int CycleId { get; set; }

    /// <summary>Foreign key to the VendorService being costed.</summary>
    public int VendorServiceId { get; set; }

    /// <summary>Pricing methodology for this line.</summary>
    public PricingBasis PricingBasis { get; set; } = PricingBasis.CPI;

    /// <summary>CPI escalation percentage (used when PricingBasis = CPI).</summary>
    public decimal? CpiPct { get; set; }

    /// <summary>Base cost in original vendor currency before tax.</summary>
    public decimal BaseCost { get; set; }

    /// <summary>Foreign key to the applicable TaxTreatment.</summary>
    public int? TaxTreatmentId { get; set; }

    /// <summary>Computed tax amount in original currency.</summary>
    public decimal TaxAmount { get; set; }

    /// <summary>Total cost including tax in original currency.</summary>
    public decimal TotalCostInclTax { get; set; }

    /// <summary>ISO 4217 currency code of the invoice (e.g. USD, EUR, GBP).</summary>
    public string Currency { get; set; } = "KES";

    /// <summary>Exchange rate from Currency to KES at time of budgeting.</summary>
    public decimal FxRate { get; set; } = 1m;

    /// <summary>TotalCostInclTax converted to KES using FxRate.</summary>
    public decimal CostInKes { get; set; }

    /// <summary>Finance validation status.</summary>
    public FinanceValidationStatus FinanceStatus { get; set; } = FinanceValidationStatus.Pending;

    /// <summary>Azure AD object ID of the finance reviewer who validated this line.</summary>
    public string? FinanceValidatedBy { get; set; }

    /// <summary>UTC timestamp of finance validation.</summary>
    public DateTime? FinanceValidatedAt { get; set; }

    /// <summary>URL to supporting invoice / contract evidence document.</summary>
    public string? EvidenceUrl { get; set; }

    /// <summary>Vendor data-entry confirmation status: Unconfirmed or Confirmed.</summary>
    public string EntryStatus { get; set; } = "Unconfirmed";

    /// <summary>Prior-year base cost in native currency (used for roll-forward reference).</summary>
    public decimal? PriorYearBaseNative { get; set; }

    /// <summary>System-computed base cost in native currency before custom override.</summary>
    public decimal? ComputedBaseNative { get; set; }

    /// <summary>True when a Commercial Services preparer entered a custom base cost.</summary>
    public bool IsCustom { get; set; } = false;

    /// <summary>True when this cost line originated from a department proposal.</summary>
    public bool IsAddition { get; set; } = false;

    /// <summary>True when price is locked (cannot be overridden with custom pricing).</summary>
    public bool IsProtected { get; set; } = false;

    /// <summary>Proposal ID that generated this cost line, if any.</summary>
    public int? SourceProposalId { get; set; }

    // Navigation
    public BudgetCycle Cycle { get; set; } = null!;
    public VendorService VendorService { get; set; } = null!;
    public TaxTreatment? TaxTreatment { get; set; }
    public ICollection<ScenarioLine> ScenarioLines { get; set; } = new List<ScenarioLine>();
    public ICollection<FinanceValidation> FinanceValidations { get; set; } = new List<FinanceValidation>();
    public ICollection<TaxQuery> TaxQueries { get; set; } = new List<TaxQuery>();
    public ICollection<CostLineAdjustment> Adjustments { get; set; } = new List<CostLineAdjustment>();
}

/// <summary>Tax/withholding treatment lookup entry.</summary>
public class TaxTreatment
{
    /// <summary>Primary key.</summary>
    public int Id { get; set; }

    /// <summary>ISO 3166-1 alpha-2 country code this treatment applies to.</summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>Short code used by Finance (e.g. "KE-WHT-5", "KE-VAT-16").</summary>
    public string TreatmentCode { get; set; } = string.Empty;

    /// <summary>Human-readable description of the tax treatment.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Applicable rate as a decimal (e.g. 0.16 for 16%).</summary>
    public decimal Rate { get; set; }

    /// <summary>True if this is a withholding tax (deducted from payment).</summary>
    public bool IsWithholding { get; set; }

    /// <summary>True if covered by a Double Taxation Agreement.</summary>
    public bool IsDta { get; set; }

    /// <summary>Date from which this treatment is effective.</summary>
    public DateTime EffectiveFrom { get; set; }

    /// <summary>Date on which this treatment expires (null = still effective).</summary>
    public DateTime? EffectiveTo { get; set; }

    /// <summary>Azure AD object ID of the creator.</summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>Azure AD object ID of the approver (Tax Specialist).</summary>
    public string? ApprovedBy { get; set; }

    // Navigation
    public ICollection<CostLine> CostLines { get; set; } = new List<CostLine>();
}

/// <summary>Foreign-exchange rate snapshot used for KES conversion.</summary>
public class FxRate
{
    /// <summary>Primary key.</summary>
    public int Id { get; set; }

    /// <summary>Source ISO 4217 currency code (e.g. USD).</summary>
    public string FromCurrency { get; set; } = string.Empty;

    /// <summary>Target ISO 4217 currency code (always KES for NCBA).</summary>
    public string ToCurrency { get; set; } = "KES";

    /// <summary>Rate: 1 unit of FromCurrency = Rate units of ToCurrency.</summary>
    public decimal Rate { get; set; }

    /// <summary>Effective date of this rate.</summary>
    public DateTime RateDate { get; set; }

    /// <summary>Source of the rate (e.g. CBK, Bloomberg, Manual).</summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>Azure AD object ID of the user who captured the rate.</summary>
    public string CreatedBy { get; set; } = string.Empty;
}
