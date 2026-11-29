using System.ComponentModel.DataAnnotations;

namespace NCBABudget.API.Models;

/// <summary>Authoritative application roles in the NCBA OPEX Budget Platform.</summary>
public enum AppRole
{
    HeadOfCommercialServices = 1,
    CommercialServicesOfficer = 2,
    DepartmentHead = 3,
    DepartmentalRepresentative = 4,
    GroupDirector = 5,
    SystemAdministrator = 6
}

/// <summary>Verified NCBA corporate user mapped from Microsoft Entra ID.</summary>
public class ApplicationUser
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string EntraObjectId { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(150)]
    public string DisplayName { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? JobTitle { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<UserRoleAssignment> RoleAssignments { get; set; } = new List<UserRoleAssignment>();
}

/// <summary>Role and optional department/cycle assignment with full delegation history.</summary>
public class UserRoleAssignment
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public AppRole Role { get; set; }
    public int? DepartmentId { get; set; }
    public int? CycleId { get; set; }
    public bool IsActive { get; set; } = true;

    [MaxLength(150)]
    public string AssignedBy { get; set; } = string.Empty;
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    [MaxLength(150)]
    public string? RevokedBy { get; set; }
    public DateTime? RevokedAt { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    // Navigation
    public ApplicationUser User { get; set; } = null!;
    public Department? Department { get; set; }
    public BudgetCycle? Cycle { get; set; }
}
