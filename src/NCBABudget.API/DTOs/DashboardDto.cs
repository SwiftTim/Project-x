namespace NCBABudget.API.DTOs;

/// <summary>Aggregated dashboard data for a budget cycle.</summary>
public class DashboardDto
{
    /// <summary>Cycle ID.</summary>
    public int CycleId { get; set; }

    /// <summary>Cycle name.</summary>
    public string CycleName { get; set; } = string.Empty;

    /// <summary>Total OPEX across all cost lines in KES.</summary>
    public decimal TotalKes { get; set; }

    /// <summary>Number of vendors with cost lines.</summary>
    public int VendorCount { get; set; }

    /// <summary>Number of departments with submissions.</summary>
    public int DepartmentCount { get; set; }

    /// <summary>Spend broken down by department.</summary>
    public List<DeptSpendDto> ByDepartment { get; set; } = new();

    /// <summary>Spend broken down by vendor.</summary>
    public List<VendorSpendDto> ByVendor { get; set; } = new();

    /// <summary>Spend broken down by native currency.</summary>
    public List<CurrencySpendDto> ByCurrency { get; set; } = new();

    /// <summary>Spend broken down by tax treatment.</summary>
    public List<TaxTreatmentSpendDto> ByTaxTreatment { get; set; } = new();

    /// <summary>Year-on-year growth drivers.</summary>
    public List<GrowthDriverDto> GrowthDrivers { get; set; } = new();
}

/// <summary>Spend total for one department.</summary>
public class DeptSpendDto
{
    /// <summary>Department ID.</summary>
    public int DepartmentId { get; set; }

    /// <summary>Department name.</summary>
    public string DepartmentName { get; set; } = string.Empty;

    /// <summary>Total in KES.</summary>
    public decimal TotalKes { get; set; }

    /// <summary>Percentage of overall budget.</summary>
    public decimal SharePct { get; set; }
}

/// <summary>Spend total for one vendor.</summary>
public class VendorSpendDto
{
    /// <summary>Vendor ID.</summary>
    public int VendorId { get; set; }

    /// <summary>Vendor name.</summary>
    public string VendorName { get; set; } = string.Empty;

    /// <summary>Total in KES.</summary>
    public decimal TotalKes { get; set; }
}

/// <summary>Spend total for one native currency.</summary>
public class CurrencySpendDto
{
    /// <summary>ISO 4217 currency code.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Total in native currency.</summary>
    public decimal TotalNative { get; set; }

    /// <summary>Total converted to KES.</summary>
    public decimal TotalKes { get; set; }
}

/// <summary>Spend total for one tax treatment.</summary>
public class TaxTreatmentSpendDto
{
    /// <summary>Tax treatment code.</summary>
    public string TreatmentCode { get; set; } = string.Empty;

    /// <summary>Description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Total tax amount in KES.</summary>
    public decimal TotalTaxKes { get; set; }
}

/// <summary>Year-on-year growth driver summary.</summary>
public class GrowthDriverDto
{
    /// <summary>Category of growth driver: CPI, NewAddition, FxMovement, Removal.</summary>
    public string DriverType { get; set; } = string.Empty;

    /// <summary>Amount attributed to this driver in KES.</summary>
    public decimal AmountKes { get; set; }

    /// <summary>Percentage of total YoY change.</summary>
    public decimal SharePct { get; set; }
}
