namespace NCBABudget.API.DTOs;

/// <summary>Aggregated dashboard data for a budget cycle.</summary>
public class DashboardDto
{
    public int CycleId { get; set; }
    public string CycleName { get; set; } = string.Empty;
    public decimal TotalKes { get; set; }
    public int TotalLines { get; set; }
    public int ValidatedLines { get; set; }
    public int PendingValidationLines { get; set; }
    public int VendorCount { get; set; }
    public int DepartmentCount { get; set; }
    public List<DeptSpendDto> ByDepartment { get; set; } = new();
    public List<VendorSpendDto> ByVendor { get; set; } = new();
    public List<CurrencySpendDto> ByCurrency { get; set; } = new();
    public List<TaxTreatmentSpendDto> ByTaxTreatment { get; set; } = new();
    public List<GrowthDriverDto> GrowthDrivers { get; set; } = new();
}

/// <summary>Spend total for one department.</summary>
public class DeptSpendDto
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public decimal TotalKes { get; set; }
    public decimal SharePct { get; set; }
    public int LineCount { get; set; }
}

/// <summary>Spend total for one vendor.</summary>
public class VendorSpendDto
{
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public decimal TotalKes { get; set; }
    public int ServiceCount { get; set; }
}

/// <summary>Spend total for one native currency.</summary>
public class CurrencySpendDto
{
    public string Currency { get; set; } = string.Empty;
    public decimal TotalNative { get; set; }
    public decimal NativeTotal { get => TotalNative; set => TotalNative = value; }
    public decimal TotalKes { get; set; }
    public decimal KesEquivalent { get => TotalKes; set => TotalKes = value; }
}

/// <summary>Spend total for one tax treatment.</summary>
public class TaxTreatmentSpendDto
{
    public string TreatmentCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal TotalTaxKes { get; set; }
    public int LineCount { get; set; }
}

/// <summary>Year-on-year growth driver summary.</summary>
public class GrowthDriverDto
{
    public string DriverType { get; set; } = string.Empty;
    public string DriverName { get => DriverType; set => DriverType = value; }
    public decimal AmountKes { get; set; }
    public decimal SharePct { get; set; }
    public decimal Percentage { get => SharePct; set => SharePct = value; }
}
