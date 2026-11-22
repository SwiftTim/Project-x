namespace NCBABudget.API.DTOs;

/// <summary>Vendor summary returned from the API.</summary>
public class VendorDto
{
    public int Id { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string? SapVendorNumber { get; set; }
    public string Country { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int ServiceCount { get; set; }
    public List<VendorServiceDto> Services { get; set; } = new();
}

/// <summary>A service line offered by a vendor.</summary>
public class VendorServiceDto
{
    public int Id { get; set; }
    public int VendorId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? FullDescription { get; set; }
    public string? Category { get; set; }
    public string? ArchitecturePlacement { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? OwnerId { get; set; }
    public int? DepartmentId { get; set; }
    public DateTime? RenewalDate { get; set; }
}

/// <summary>Payload for creating a new vendor.</summary>
public class CreateVendorDto
{
    public string VendorName { get; set; } = string.Empty;
    public string? SapVendorNumber { get; set; }
    public string Country { get; set; } = string.Empty;
}

/// <summary>Payload for updating an existing vendor.</summary>
public class UpdateVendorDto
{
    public string VendorName { get; set; } = string.Empty;
    public string? SapVendorNumber { get; set; }
    public string Country { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

/// <summary>Payload for creating a vendor service.</summary>
public class CreateVendorServiceDto
{
    public string ServiceName { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? FullDescription { get; set; }
    public string? Category { get; set; }
    public string? ArchitecturePlacement { get; set; }
    public string? OwnerId { get; set; }
    public int? DepartmentId { get; set; }
    public DateTime? RenewalDate { get; set; }
}

/// <summary>Payload for updating a vendor service.</summary>
public class UpdateVendorServiceDto : CreateVendorServiceDto
{
    public string Status { get; set; } = string.Empty;
}
