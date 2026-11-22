namespace NCBABudget.API.Models;

/// <summary>Third-party vendor registered in the system.</summary>
public class Vendor
{
    public int Id { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string? SapVendorNumber { get; set; }
    public string Country { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<VendorService> Services { get; set; } = new List<VendorService>();
}

/// <summary>A specific service or product offered by a Vendor to NCBA.</summary>
public class VendorService
{
    public int Id { get; set; }
    public int VendorId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? FullDescription { get; set; }
    public string? Category { get; set; }
    public string? ArchitecturePlacement { get; set; }
    public string Status { get; set; } = "Active";
    public string? OwnerId { get; set; }
    public int? DepartmentId { get; set; }
    public DateTime? RenewalDate { get; set; }

    // Navigation
    public Vendor Vendor { get; set; } = null!;
    public Department? Department { get; set; }
    public ICollection<CostLine> CostLines { get; set; } = new List<CostLine>();
}
