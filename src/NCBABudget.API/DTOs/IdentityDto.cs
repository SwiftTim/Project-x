namespace NCBABudget.API.DTOs;

public class UserProfileDto
{
    public int UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? JobTitle { get; set; }
    public List<string> Roles { get; set; } = new();
    public List<DepartmentAccessDto> Departments { get; set; } = new();
    public int? ActiveCycleId { get; set; }
    public string? ActiveCycleName { get; set; }
    public int? CurrentStageNumber { get; set; }
    public string? CurrentStageName { get; set; }
    public string RecommendedPortal { get; set; } = "/dashboard";
}

public class DepartmentAccessDto
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string DepartmentCode { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class DirectoryUserDto
{
    public int Id { get; set; }
    public string EntraObjectId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? JobTitle { get; set; }
    public bool IsActive { get; set; }
    public List<RoleAssignmentDto> ActiveRoles { get; set; } = new();
}

public class RoleAssignmentDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public string UserDisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public int? CycleId { get; set; }
    public bool IsActive { get; set; }
    public string AssignedBy { get; set; } = string.Empty;
    public DateTime AssignedAt { get; set; }
    public string? RevokedBy { get; set; }
    public DateTime? RevokedAt { get; set; }
    public string? Notes { get; set; }
}

public class AssignRoleRequestDto
{
    public int UserId { get; set; }
    public string Role { get; set; } = string.Empty;
    public int? DepartmentId { get; set; }
    public int? CycleId { get; set; }
    public string? Notes { get; set; }
}

public class AssignUserByEmailDto
{
    public string Email { get; set; } = string.Empty;
    public int? CycleId { get; set; }
    public string? Notes { get; set; }
}
