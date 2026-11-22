namespace NCBABudget.API.Models;

/// <summary>Third-party vendor registered in the system.</summary>
public class Vendor
{
    /// <summary>Primary key.</summary>
    public int Id { get; set; }

    /// <summary>Legal name of the vendor.</summary>
    public string VendorName { get; set; } = string.Empty;

    /// <summary>SAP vendor master number for ERP integration.</summary>
    public string? SapVendorNumber { get; set; }

    /// <summary>Country of vendor incorporation (ISO 3166-1 alpha-2).</summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>Active / Inactive / Suspended.</summary>
    public string Status { get; set; } = "Active";

    /// <summary>UTC timestamp when the vendor was first registered.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    /// <summary>Services supplied by this vendor.</summary>
    public ICollection<VendorService> Services { get; set; } = new List<VendorService>();
}

/// <summary>A specific service or product offered by a Vendor to NCBA.</summary>
public class VendorService
{
    /// <summary>Primary key.</summary>
    public int Id { get; set; }

    /// <summary>Foreign key to the owning Vendor.</summary>
    public int VendorId { get; set; }

    /// <summary>Short service identifier/name.</summary>
    public string ServiceName { get; set; } = string.Empty;

    /// <summary>One-line description shown in list views.</summary>
    public string? ShortDescription { get; set; }

    /// <summary>Full markdown description including SLA, usage details, etc.</summary>
    public string? FullDescription { get; set; }

    /// <summary>IT architecture tier placement (e.g. Infrastructure, Application, Security).</summary>
    public string? ArchitecturePlacement { get; set; }

    /// <summary>Active / Inactive / PendingReview.</summary>
    public string Status { get; set; } = "Active";

    /// <summary>Azure AD object ID of the NCBA service owner.</summary>
    public string? OwnerId { get; set; }

    /// <summary>Primary department ID that owns the budget for this service.</summary>
    public int? DepartmentId { get; set; }

    /// <summary>Contract/subscription renewal date.</summary>
    public DateTime? RenewalDate { get; set; }

    // Navigation
    public Vendor Vendor { get; set; } = null!;
    public Department? Department { get; set; }
    public ICollection<CostLine> CostLines { get; set; } = new List<CostLine>();
}
