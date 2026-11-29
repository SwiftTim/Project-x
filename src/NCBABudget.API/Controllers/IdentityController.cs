using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NCBABudget.API.DTOs;
using NCBABudget.API.Models;
using NCBABudget.API.Security;
using NCBABudget.API.Services;

namespace NCBABudget.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class IdentityController : ControllerBase
{
    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUser;

    public IdentityController(IIdentityService identityService, ICurrentUserService currentUser)
    {
        _identityService = identityService;
        _currentUser = currentUser;
    }

    /// <summary>
    /// Resolves the authenticated NCBA user's verified identity, assigned roles,
    /// authorised departments, active cycle, and recommended portal.
    /// </summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMe()
    {
        var profile = await _identityService.GetCurrentUserProfileAsync(_currentUser);
        if (profile == null) return Unauthorized(new { message = "User identity is not mapped in NCBA Budget Platform." });
        return Ok(profile);
    }

    /// <summary>
    /// Searches existing NCBA corporate users for role assignment or representative nomination.
    /// </summary>
    [HttpGet("users/search")]
    [ProducesResponseType(typeof(IEnumerable<DirectoryUserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchUsers([FromQuery] string? q)
    {
        if (!_currentUser.IsInRole(AppRole.HeadOfCommercialServices) &&
            !_currentUser.IsInRole(AppRole.DepartmentHead) &&
            !_currentUser.IsInRole(AppRole.SystemAdministrator))
        {
            return Forbid();
        }

        var users = await _identityService.SearchUsersAsync(q);
        return Ok(users);
    }

    /// <summary>
    /// Lists current and historical Commercial Services Officer appointments.
    /// </summary>
    [HttpGet("commercial-services")]
    [Authorize(Policy = PolicyNames.RequireCommercialServices)]
    public async Task<IActionResult> GetCommercialServicesOfficers()
    {
        var list = await _identityService.GetCommercialServicesOfficersAsync();
        return Ok(list);
    }

    /// <summary>
    /// Head of Commercial Services assigns an authorised Commercial Services Officer (max 3 active).
    /// </summary>
    [HttpPost("commercial-services/assign")]
    [Authorize(Policy = PolicyNames.RequireHeadOfCS)]
    public async Task<IActionResult> AssignCommercialServicesOfficer([FromBody] AssignRoleRequestDto dto)
    {
        var (success, error, assignment) = await _identityService.AssignCommercialServicesOfficerAsync(
            dto.UserId, dto.CycleId, dto.Notes, _currentUser.Email);

        if (!success) return BadRequest(new { message = error });
        return Ok(assignment);
    }

    /// <summary>
    /// Head of Commercial Services revokes a Commercial Services Officer appointment.
    /// </summary>
    [HttpDelete("commercial-services/{assignmentId:int}")]
    [Authorize(Policy = PolicyNames.RequireHeadOfCS)]
    public async Task<IActionResult> RevokeCommercialServicesOfficer(int assignmentId)
    {
        var (success, error) = await _identityService.RevokeCommercialServicesOfficerAsync(
            assignmentId, _currentUser.Email);

        if (!success) return NotFound(new { message = error });
        return Ok(new { success = true });
    }

    /// <summary>
    /// Lists current and historical representatives for a specific department.
    /// </summary>
    [HttpGet("departments/{deptId:int}/representatives")]
    public async Task<IActionResult> GetDepartmentRepresentatives(int deptId)
    {
        if (!_currentUser.CanAccessDepartment(deptId))
            return Forbid();

        var list = await _identityService.GetDepartmentRepresentativesAsync(deptId);
        return Ok(list);
    }

    /// <summary>
    /// Department Head nominates a Departmental Representative (max 2 active per department).
    /// </summary>
    [HttpPost("departments/{deptId:int}/representatives")]
    public async Task<IActionResult> NominateDepartmentRepresentative(int deptId, [FromBody] AssignRoleRequestDto dto)
    {
        if (!_currentUser.IsInRole(AppRole.DepartmentHead) || !_currentUser.AuthorizedDepartmentIds.Contains(deptId))
            return Forbid();

        var (success, error, assignment) = await _identityService.NominateDepartmentRepresentativeAsync(
            deptId, dto.UserId, dto.CycleId, dto.Notes, _currentUser.Email);

        if (!success) return BadRequest(new { message = error });
        return Ok(assignment);
    }

    /// <summary>
    /// Department Head revokes a Departmental Representative's delegated access.
    /// </summary>
    [HttpDelete("departments/{deptId:int}/representatives/{assignmentId:int}")]
    public async Task<IActionResult> RevokeDepartmentRepresentative(int deptId, int assignmentId)
    {
        if (!_currentUser.IsInRole(AppRole.DepartmentHead) || !_currentUser.AuthorizedDepartmentIds.Contains(deptId))
            return Forbid();

        var (success, error) = await _identityService.RevokeDepartmentRepresentativeAsync(
            deptId, assignmentId, _currentUser.Email);

        if (!success) return NotFound(new { message = error });
        return Ok(new { success = true });
    }

    /// <summary>
    /// System Administrator assigns organisational roles (does not grant System Admin business approval rights).
    /// </summary>
    [HttpPost("admin/roles")]
    [Authorize(Policy = PolicyNames.RequireSystemAdmin)]
    public async Task<IActionResult> AdminAssignRole([FromBody] AssignRoleRequestDto dto)
    {
        var (success, error, assignment) = await _identityService.AdminAssignRoleAsync(dto, _currentUser.Email);
        if (!success) return BadRequest(new { message = error });
        return Ok(assignment);
    }

    /// <summary>
    /// System Administrator revokes a role assignment.
    /// </summary>
    [HttpDelete("admin/roles/{assignmentId:int}")]
    [Authorize(Policy = PolicyNames.RequireSystemAdmin)]
    public async Task<IActionResult> AdminRevokeRole(int assignmentId)
    {
        var (success, error) = await _identityService.AdminRevokeRoleAsync(assignmentId, _currentUser.Email);
        if (!success) return NotFound(new { message = error });
        return Ok(new { success = true });
    }
}
