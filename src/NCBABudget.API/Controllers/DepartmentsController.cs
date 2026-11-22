using Microsoft.AspNetCore.Mvc;
using NCBABudget.API.DTOs;
using NCBABudget.API.Services;

namespace NCBABudget.API.Controllers;

[ApiController]
[Route("api/departments")]
public class DepartmentsController : ControllerBase
{
    private readonly IDepartmentService _departmentService;

    public DepartmentsController(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    /// <summary>
    /// Lists all departments in the bank.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DepartmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var depts = await _departmentService.GetDepartmentsAsync();
        return Ok(depts);
    }

    /// <summary>
    /// Gets a department's submission and draft proposals for a cycle.
    /// </summary>
    [HttpGet("/api/cycles/{cycleId:int}/departments/{deptId:int}/submission")]
    [ProducesResponseType(typeof(DepartmentSubmissionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSubmission(int cycleId, int deptId)
    {
        var sub = await _departmentService.GetSubmissionAsync(cycleId, deptId);
        if (sub == null) return NotFound();
        return Ok(sub);
    }

    /// <summary>
    /// Creates a new proposal (new service, scope expansion, etc.).
    /// </summary>
    [HttpPost("/api/cycles/{cycleId:int}/departments/{deptId:int}/proposals")]
    [ProducesResponseType(typeof(ProposalDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateProposal(int cycleId, int deptId, [FromBody] CreateProposalDto dto)
    {
        var userId = User.Identity?.Name ?? "DeptDelegate";
        var prop = await _departmentService.CreateProposalAsync(cycleId, deptId, dto, userId);
        return Ok(prop);
    }

    /// <summary>
    /// Updates an existing draft proposal.
    /// </summary>
    [HttpPut("/api/cycles/{cycleId:int}/departments/{deptId:int}/proposals/{proposalId:int}")]
    [ProducesResponseType(typeof(ProposalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProposal(int cycleId, int deptId, int proposalId, [FromBody] CreateProposalDto dto)
    {
        var userId = User.Identity?.Name ?? "DeptDelegate";
        var prop = await _departmentService.UpdateProposalAsync(cycleId, deptId, proposalId, dto, userId);
        if (prop == null) return NotFound();
        return Ok(prop);
    }

    /// <summary>
    /// Department Head formal submission with attestation.
    /// </summary>
    [HttpPut("/api/cycles/{cycleId:int}/departments/{deptId:int}/submission/submit")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> SubmitDepartment(int cycleId, int deptId, [FromBody] SubmitAttestationDto dto)
    {
        var userId = User.Identity?.Name ?? "DepartmentHead";
        var success = await _departmentService.SubmitDepartmentAsync(cycleId, deptId, userId, dto.AttestationStatement);
        return Ok(new { success });
    }

    /// <summary>
    /// Appoints up to 2 delegates for the cycle.
    /// </summary>
    [HttpPost("/api/cycles/{cycleId:int}/departments/{deptId:int}/delegates")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AppointDelegate(int cycleId, int deptId, [FromBody] AppointDelegateDto dto)
    {
        var headId = User.Identity?.Name ?? "DepartmentHead";
        var success = await _departmentService.AppointDelegateAsync(cycleId, deptId, dto.UserId, dto.UserEmail, dto.UserName, headId);
        if (!success) return BadRequest(new { message = "Maximum 2 delegates already assigned or invalid request" });
        return Ok(new { success = true });
    }

    /// <summary>
    /// Revokes delegate permissions.
    /// </summary>
    [HttpDelete("/api/cycles/{cycleId:int}/departments/{deptId:int}/delegates/{userId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> RemoveDelegate(int cycleId, int deptId, string userId)
    {
        var success = await _departmentService.RemoveDelegateAsync(cycleId, deptId, userId);
        return Ok(new { success });
    }
}
