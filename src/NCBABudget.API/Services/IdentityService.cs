using Microsoft.EntityFrameworkCore;
using NCBABudget.API.Data;
using NCBABudget.API.DTOs;
using NCBABudget.API.Models;
using NCBABudget.API.Security;

namespace NCBABudget.API.Services;

public interface IIdentityService
{
    Task<UserProfileDto?> GetCurrentUserProfileAsync(ICurrentUserService currentUser);
    Task<IEnumerable<DirectoryUserDto>> SearchUsersAsync(string? query);
    Task<IEnumerable<RoleAssignmentDto>> GetCommercialServicesOfficersAsync();
    Task<(bool Success, string? Error, RoleAssignmentDto? Assignment)> AssignCommercialServicesOfficerAsync(int targetUserId, int? cycleId, string? notes, string assignedBy);
    Task<(bool Success, string? Error)> RevokeCommercialServicesOfficerAsync(int assignmentId, string revokedBy);
    Task<IEnumerable<RoleAssignmentDto>> GetDepartmentRepresentativesAsync(int deptId);
    Task<(bool Success, string? Error, RoleAssignmentDto? Assignment)> NominateDepartmentRepresentativeAsync(int deptId, int targetUserId, int? cycleId, string? notes, string nominatedBy);
    Task<(bool Success, string? Error)> RevokeDepartmentRepresentativeAsync(int deptId, int assignmentId, string revokedBy);
    Task<(bool Success, string? Error, RoleAssignmentDto? Assignment)> AdminAssignRoleAsync(AssignRoleRequestDto dto, string assignedBy);
    Task<(bool Success, string? Error)> AdminRevokeRoleAsync(int assignmentId, string revokedBy);
}

public class IdentityService : IIdentityService
{
    private readonly ApplicationDbContext _db;

    public IdentityService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<UserProfileDto?> GetCurrentUserProfileAsync(ICurrentUserService currentUser)
    {
        if (!currentUser.IsAuthenticated || currentUser.AppUserId == null)
            return null;

        var user = await _db.ApplicationUsers
            .Include(u => u.RoleAssignments.Where(r => r.IsActive))
                .ThenInclude(r => r.Department)
            .FirstOrDefaultAsync(u => u.Id == currentUser.AppUserId.Value && u.IsActive);

        if (user == null)
            return null;

        var activeCycle = await _db.BudgetCycles
            .Include(c => c.Stages)
            .OrderByDescending(c => c.Year)
            .FirstOrDefaultAsync(c => c.Status == BudgetCycleStatus.Active)
            ?? await _db.BudgetCycles.Include(c => c.Stages).OrderByDescending(c => c.Year).FirstOrDefaultAsync();

        var openStage = activeCycle?.Stages
            .OrderBy(s => s.StageNumber)
            .FirstOrDefault(s => s.Status == StageStatus.Open);

        var roles = user.RoleAssignments.Select(r => r.Role.ToString()).Distinct().ToList();
        var depts = user.RoleAssignments
            .Where(r => r.DepartmentId.HasValue && r.Department != null)
            .Select(r => new DepartmentAccessDto
            {
                DepartmentId = r.DepartmentId!.Value,
                DepartmentName = r.Department!.Name,
                DepartmentCode = r.Department!.Code,
                Role = r.Role.ToString()
            })
            .ToList();

        var portal = ResolveRecommendedPortal(user.RoleAssignments, activeCycle?.Id ?? 1);

        return new UserProfileDto
        {
            UserId = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName,
            JobTitle = user.JobTitle,
            Roles = roles,
            Departments = depts,
            ActiveCycleId = activeCycle?.Id,
            ActiveCycleName = activeCycle?.Name,
            CurrentStageNumber = openStage?.StageNumber,
            CurrentStageName = openStage?.Name,
            RecommendedPortal = portal
        };
    }

    private static string ResolveRecommendedPortal(IEnumerable<UserRoleAssignment> assignments, int cycleId)
    {
        var list = assignments.ToList();
        if (list.Any(r => r.Role == AppRole.HeadOfCommercialServices || r.Role == AppRole.CommercialServicesOfficer))
            return "/dashboard";
        if (list.Any(r => r.Role == AppRole.GroupDirector))
            return "/dashboard";
        var dept = list.FirstOrDefault(r => r.Role == AppRole.DepartmentHead || r.Role == AppRole.DepartmentalRepresentative);
        if (dept?.DepartmentId != null)
            return $"/cycles/{cycleId}/departments/{dept.DepartmentId}";
        if (list.Any(r => r.Role == AppRole.SystemAdministrator))
            return "/admin";
        return "/dashboard";
    }

    public async Task<IEnumerable<DirectoryUserDto>> SearchUsersAsync(string? query)
    {
        var q = _db.ApplicationUsers
            .Include(u => u.RoleAssignments.Where(r => r.IsActive))
                .ThenInclude(r => r.Department)
            .Where(u => u.IsActive);

        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = query.Trim().ToLower();
            q = q.Where(u => u.DisplayName.ToLower().Contains(term) || u.Email.ToLower().Contains(term));
        }

        var users = await q.OrderBy(u => u.DisplayName).Take(50).ToListAsync();
        return users.Select(u => new DirectoryUserDto
        {
            Id = u.Id,
            EntraObjectId = u.EntraObjectId,
            Email = u.Email,
            DisplayName = u.DisplayName,
            JobTitle = u.JobTitle,
            IsActive = u.IsActive,
            ActiveRoles = u.RoleAssignments.Select(MapAssignment).ToList()
        });
    }

    public async Task<IEnumerable<RoleAssignmentDto>> GetCommercialServicesOfficersAsync()
    {
        var list = await _db.UserRoleAssignments
            .Include(r => r.User)
            .Include(r => r.Department)
            .Where(r => r.Role == AppRole.CommercialServicesOfficer)
            .OrderByDescending(r => r.IsActive)
            .ThenByDescending(r => r.AssignedAt)
            .ToListAsync();

        return list.Select(MapAssignment);
    }

    public async Task<(bool Success, string? Error, RoleAssignmentDto? Assignment)> AssignCommercialServicesOfficerAsync(
        int targetUserId, int? cycleId, string? notes, string assignedBy)
    {
        var targetUser = await _db.ApplicationUsers.FindAsync(targetUserId);
        if (targetUser == null || !targetUser.IsActive)
            return (false, "Target NCBA user not found or inactive.", null);

        var alreadyAssigned = await _db.UserRoleAssignments.AnyAsync(r =>
            r.UserId == targetUserId &&
            r.Role == AppRole.CommercialServicesOfficer &&
            r.IsActive);
        if (alreadyAssigned)
            return (false, $"{targetUser.DisplayName} is already an active Commercial Services Officer.", null);

        var activeCount = await _db.UserRoleAssignments.CountAsync(r =>
            r.Role == AppRole.CommercialServicesOfficer && r.IsActive);
        if (activeCount >= 3)
            return (false, "Maximum limit of 3 authorised Commercial Services Officers has been reached. Revoke an existing officer before assigning a new one.", null);

        var assignment = new UserRoleAssignment
        {
            UserId = targetUserId,
            Role = AppRole.CommercialServicesOfficer,
            CycleId = cycleId,
            IsActive = true,
            AssignedBy = assignedBy,
            AssignedAt = DateTime.UtcNow,
            Notes = notes ?? "Appointed by Head of Commercial Services"
        };

        _db.UserRoleAssignments.Add(assignment);
        _db.AuditLogs.Add(new AuditLog
        {
            EntityType = nameof(UserRoleAssignment),
            EntityId = targetUserId.ToString(),
            Action = "AssignCommercialServicesOfficer",
            NewValue = $"{targetUser.Email} ({targetUser.DisplayName})",
            UserId = assignedBy,
            UserName = assignedBy,
            CycleId = cycleId
        });

        await _db.SaveChangesAsync();
        await _db.Entry(assignment).Reference(a => a.User).LoadAsync();
        return (true, null, MapAssignment(assignment));
    }

    public async Task<(bool Success, string? Error)> RevokeCommercialServicesOfficerAsync(int assignmentId, string revokedBy)
    {
        var assignment = await _db.UserRoleAssignments
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == assignmentId && r.Role == AppRole.CommercialServicesOfficer);

        if (assignment == null || !assignment.IsActive)
            return (false, "Active Commercial Services Officer assignment not found.");

        assignment.IsActive = false;
        assignment.RevokedBy = revokedBy;
        assignment.RevokedAt = DateTime.UtcNow;

        _db.AuditLogs.Add(new AuditLog
        {
            EntityType = nameof(UserRoleAssignment),
            EntityId = assignment.Id.ToString(),
            Action = "RevokeCommercialServicesOfficer",
            OldValue = assignment.User.Email,
            UserId = revokedBy,
            UserName = revokedBy,
            CycleId = assignment.CycleId
        });

        await _db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<IEnumerable<RoleAssignmentDto>> GetDepartmentRepresentativesAsync(int deptId)
    {
        var list = await _db.UserRoleAssignments
            .Include(r => r.User)
            .Include(r => r.Department)
            .Where(r => r.Role == AppRole.DepartmentalRepresentative && r.DepartmentId == deptId)
            .OrderByDescending(r => r.IsActive)
            .ThenByDescending(r => r.AssignedAt)
            .ToListAsync();

        return list.Select(MapAssignment);
    }

    public async Task<(bool Success, string? Error, RoleAssignmentDto? Assignment)> NominateDepartmentRepresentativeAsync(
        int deptId, int targetUserId, int? cycleId, string? notes, string nominatedBy)
    {
        var dept = await _db.Departments.FindAsync(deptId);
        if (dept == null)
            return (false, "Department not found.", null);

        var targetUser = await _db.ApplicationUsers.FindAsync(targetUserId);
        if (targetUser == null || !targetUser.IsActive)
            return (false, "Target NCBA user not found or inactive.", null);

        var alreadyAssigned = await _db.UserRoleAssignments.AnyAsync(r =>
            r.UserId == targetUserId &&
            r.Role == AppRole.DepartmentalRepresentative &&
            r.DepartmentId == deptId &&
            r.IsActive);
        if (alreadyAssigned)
            return (false, $"{targetUser.DisplayName} is already an active representative for {dept.Name}.", null);

        var activeCount = await _db.UserRoleAssignments.CountAsync(r =>
            r.Role == AppRole.DepartmentalRepresentative &&
            r.DepartmentId == deptId &&
            r.IsActive);
        if (activeCount >= 2)
            return (false, $"Maximum limit of 2 active representatives for {dept.Name} has been reached. Revoke an existing representative first.", null);

        var assignment = new UserRoleAssignment
        {
            UserId = targetUserId,
            Role = AppRole.DepartmentalRepresentative,
            DepartmentId = deptId,
            CycleId = cycleId,
            IsActive = true,
            AssignedBy = nominatedBy,
            AssignedAt = DateTime.UtcNow,
            Notes = notes ?? $"Nominated by Department Head for {dept.Name}"
        };

        _db.UserRoleAssignments.Add(assignment);
        _db.AuditLogs.Add(new AuditLog
        {
            EntityType = nameof(UserRoleAssignment),
            EntityId = $"{deptId}:{targetUserId}",
            Action = "NominateDepartmentRepresentative",
            NewValue = $"{targetUser.Email} -> {dept.Name}",
            UserId = nominatedBy,
            UserName = nominatedBy,
            CycleId = cycleId
        });

        await _db.SaveChangesAsync();
        await _db.Entry(assignment).Reference(a => a.User).LoadAsync();
        await _db.Entry(assignment).Reference(a => a.Department).LoadAsync();
        return (true, null, MapAssignment(assignment));
    }

    public async Task<(bool Success, string? Error)> RevokeDepartmentRepresentativeAsync(int deptId, int assignmentId, string revokedBy)
    {
        var assignment = await _db.UserRoleAssignments
            .Include(r => r.User)
            .Include(r => r.Department)
            .FirstOrDefaultAsync(r =>
                r.Id == assignmentId &&
                r.DepartmentId == deptId &&
                r.Role == AppRole.DepartmentalRepresentative);

        if (assignment == null || !assignment.IsActive)
            return (false, "Active departmental representative assignment not found.");

        assignment.IsActive = false;
        assignment.RevokedBy = revokedBy;
        assignment.RevokedAt = DateTime.UtcNow;

        _db.AuditLogs.Add(new AuditLog
        {
            EntityType = nameof(UserRoleAssignment),
            EntityId = assignment.Id.ToString(),
            Action = "RevokeDepartmentRepresentative",
            OldValue = $"{assignment.User.Email} ({assignment.Department?.Name})",
            UserId = revokedBy,
            UserName = revokedBy,
            CycleId = assignment.CycleId
        });

        await _db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error, RoleAssignmentDto? Assignment)> AdminAssignRoleAsync(
        AssignRoleRequestDto dto, string assignedBy)
    {
        if (!Enum.TryParse<AppRole>(dto.Role, true, out var role))
            return (false, $"Invalid role '{dto.Role}'.", null);

        if (role == AppRole.CommercialServicesOfficer)
            return await AssignCommercialServicesOfficerAsync(dto.UserId, dto.CycleId, dto.Notes, assignedBy);

        if (role == AppRole.DepartmentalRepresentative)
        {
            if (!dto.DepartmentId.HasValue)
                return (false, "DepartmentId is required for DepartmentalRepresentative.", null);
            return await NominateDepartmentRepresentativeAsync(dto.DepartmentId.Value, dto.UserId, dto.CycleId, dto.Notes, assignedBy);
        }

        if (role == AppRole.DepartmentHead && !dto.DepartmentId.HasValue)
            return (false, "DepartmentId is required for DepartmentHead.", null);

        var targetUser = await _db.ApplicationUsers.FindAsync(dto.UserId);
        if (targetUser == null || !targetUser.IsActive)
            return (false, "Target user not found or inactive.", null);

        var exists = await _db.UserRoleAssignments.AnyAsync(r =>
            r.UserId == dto.UserId &&
            r.Role == role &&
            r.DepartmentId == dto.DepartmentId &&
            r.IsActive);
        if (exists)
            return (false, "User already holds this active role.", null);

        var assignment = new UserRoleAssignment
        {
            UserId = dto.UserId,
            Role = role,
            DepartmentId = dto.DepartmentId,
            CycleId = dto.CycleId,
            IsActive = true,
            AssignedBy = assignedBy,
            AssignedAt = DateTime.UtcNow,
            Notes = dto.Notes
        };

        _db.UserRoleAssignments.Add(assignment);
        _db.AuditLogs.Add(new AuditLog
        {
            EntityType = nameof(UserRoleAssignment),
            EntityId = dto.UserId.ToString(),
            Action = "AdminAssignRole",
            NewValue = $"{targetUser.Email}: {role} (Dept={dto.DepartmentId})",
            UserId = assignedBy,
            UserName = assignedBy,
            CycleId = dto.CycleId
        });

        await _db.SaveChangesAsync();
        await _db.Entry(assignment).Reference(a => a.User).LoadAsync();
        if (assignment.DepartmentId.HasValue)
            await _db.Entry(assignment).Reference(a => a.Department).LoadAsync();

        return (true, null, MapAssignment(assignment));
    }

    public async Task<(bool Success, string? Error)> AdminRevokeRoleAsync(int assignmentId, string revokedBy)
    {
        var assignment = await _db.UserRoleAssignments
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == assignmentId);

        if (assignment == null || !assignment.IsActive)
            return (false, "Active role assignment not found.");

        assignment.IsActive = false;
        assignment.RevokedBy = revokedBy;
        assignment.RevokedAt = DateTime.UtcNow;

        _db.AuditLogs.Add(new AuditLog
        {
            EntityType = nameof(UserRoleAssignment),
            EntityId = assignment.Id.ToString(),
            Action = "AdminRevokeRole",
            OldValue = $"{assignment.User.Email}: {assignment.Role}",
            UserId = revokedBy,
            UserName = revokedBy,
            CycleId = assignment.CycleId
        });

        await _db.SaveChangesAsync();
        return (true, null);
    }

    private static RoleAssignmentDto MapAssignment(UserRoleAssignment r) => new()
    {
        Id = r.Id,
        UserId = r.UserId,
        UserEmail = r.User?.Email ?? string.Empty,
        UserDisplayName = r.User?.DisplayName ?? string.Empty,
        Role = r.Role.ToString(),
        DepartmentId = r.DepartmentId,
        DepartmentName = r.Department?.Name,
        CycleId = r.CycleId,
        IsActive = r.IsActive,
        AssignedBy = r.AssignedBy,
        AssignedAt = r.AssignedAt,
        RevokedBy = r.RevokedBy,
        RevokedAt = r.RevokedAt,
        Notes = r.Notes
    };
}
