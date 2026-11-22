namespace NCBABudget.API.DTOs;

/// <summary>Vendor summary returned from the API.</summary>
public class VendorDto
{
    /// <summary>Unique identifier.</summary>
    public int Id { get; set; }

    /// <summary>Vendor trading name.</summary>
    public string VendorName { get; set; } = string.Empty;

    /// <summary>SAP vendor number.</summary>
    public string? SapVendorNumber { get; set; }

    /// <summary>Country of registration.</summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>Active / Inactive / Blacklisted.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>UTC creation timestamp.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Services offered by this vendor.</summary>
    public List<VendorServiceDto> Services { get; set; } = new();
}

/// <summary>A service line offered by a vendor.</summary>
public class VendorServiceDto
{
    /// <summary>Unique identifier.</summary>
    public int Id { get; set; }

    /// <summary>Parent vendor ID.</summary>
    public int VendorId { get; set; }

    /// <summary>Short service name.</summary>
    public string ServiceName { get; set; } = string.Empty;

    /// <summary>Short description shown in lists.</summary>
    public string? ShortDescription { get; set; }

    /// <summary>Full description including SLAs.</summary>
    public string? FullDescription { get; set; }

    /// <summary>Architecture tier / placement.</summary>
    public string? ArchitecturePlacement { get; set; }

    /// <summary>Active or Inactive.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Azure AD object ID of the technical owner.</summary>
    public string? OwnerId { get; set; }

    /// <summary>Owning department ID.</summary>
    public int? DepartmentId { get; set; }

    /// <summary>Contract/subscription renewal date.</summary>
    public DateTime? RenewalDate { get; set; }
}

/// <summary>Payload for creating a new vendor.</summary>
public class CreateVendorDto
{
    /// <summary>Vendor trading name.</summary>
    public string VendorName { get; set; } = string.Empty;

    /// <summary>SAP vendor number (optional).</summary>
    public string? SapVendorNumber { get; set; }

    /// <summary>Country of registration.</summary>
    public string Country { get; set; } = string.Empty;
}

/// <summary>Payload for updating an existing vendor.</summary>
public class UpdateVendorDto
{
    /// <summary>Vendor trading name.</summary>
    public string VendorName { get; set; } = string.Empty;

    /// <summary>SAP vendor number.</summary>
    public string? SapVendorNumber { get; set; }

    /// <summary>Country of registration.</summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>Vendor status.</summary>
    public string Status { get; set; } = string.Empty;
}

/// <summary>Payload for creating a vendor service.</summary>
public class CreateVendorServiceDto
{
    /// <summary>Short service name.</summary>
    public string ServiceName { get; set; } = string.Empty;

    /// <summary>Short description.</summary>
    public string? ShortDescription { get; set; }

    /// <summary>Full description.</summary>
    public string? FullDescription { get; set; }

    /// <summary>Architecture tier / placement.</summary>
    public string? ArchitecturePlacement { get; set; }

    /// <summary>Azure AD object ID of the technical owner.</summary>
    public string? OwnerId { get; set; }

    /// <summary>Owning department ID.</summary>
    public int? DepartmentId { get; set; }

    /// <summary>Contract renewal date.</summary>
    public DateTime? RenewalDate { get; set; }
}

/// <summary>Payload for updating a vendor service.</summary>
public class UpdateVendorServiceDto : CreateVendorServiceDto
{
    /// <summary>Service status.</summary>
    public string Status { get; set; } = string.Empty;
}
