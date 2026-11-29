using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NCBABudget.API.DTOs;
using NCBABudget.API.Models;
using NCBABudget.API.Security;
using NCBABudget.API.Services;

namespace NCBABudget.API.Controllers;

[ApiController]
[Route("api/cycles/{cycleId:int}/[controller]")]
[Authorize(Policy = PolicyNames.RequireDepartmentParticipant)]
public class CostLinesController : ControllerBase
{
    private readonly ICostLineService _costLineService;
    private readonly ILogger<CostLinesController> _logger;
    private readonly ICurrentUserService _currentUser;

    public CostLinesController(ICostLineService costLineService, ILogger<CostLinesController> logger, ICurrentUserService currentUser)
    {
        _costLineService = costLineService;
        _logger = logger;
        _currentUser = currentUser;
    }

    /// <summary>
    /// Gets all cost lines for a budget cycle with filtering and pagination.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResult<CostLineDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCostLines(
        int cycleId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        [FromQuery] int? deptId = null,
        [FromQuery] int? vendorId = null,
        [FromQuery] string? financeStatus = null,
        [FromQuery] string? currency = null)
    {
        // Department-scoped users can only view their own department's cost lines
        if (!_currentUser.IsInRole(AppRole.HeadOfCommercialServices) &&
            !_currentUser.IsInRole(AppRole.CommercialServicesOfficer) &&
            !_currentUser.IsInRole(AppRole.GroupDirector))
        {
            if (deptId.HasValue && !_currentUser.CanAccessDepartment(deptId.Value))
                return Forbid();
            if (!deptId.HasValue)
                deptId = _currentUser.AuthorizedDepartmentIds.FirstOrDefault();
        }

        var result = await _costLineService.GetCostLinesAsync(cycleId, page, pageSize, deptId, vendorId, financeStatus, currency);
        return Ok(result);
    }

    /// <summary>
    /// Updates pricing basis, CPI rate, tax treatment, or FX for a cost line.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = PolicyNames.RequireCommercialServices)]
    [ProducesResponseType(typeof(CostLineDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCostLine(int cycleId, int id, [FromBody] UpdateCostLineDto dto)
    {
        var userId = _currentUser.Email;
        var result = await _costLineService.UpdateCostLineAsync(cycleId, id, dto, userId);
        if (result == null) return NotFound();
        return Ok(result);
    }

    /// <summary>
    /// Attaches contract or LPO evidence to a cost line.
    /// </summary>
    [HttpPut("{id:int}/evidence")]
    [Authorize(Policy = PolicyNames.RequireCommercialServices)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AttachEvidence(int cycleId, int id, [FromBody] AttachEvidenceDto dto)
    {
        var userId = User.Identity?.Name ?? "CommercialPreparer";
        var success = await _costLineService.AttachEvidenceAsync(cycleId, id, dto.EvidenceUrl, userId);
        if (!success) return NotFound();
        return Ok(new { success = true });
    }

    /// <summary>
    /// Exports the master budget workbook to Excel using the standard 10-column bank structure.
    /// </summary>
    [HttpGet("export/excel")]
    public async Task<IActionResult> ExportExcel(int cycleId)
    {
        var bytes = await _costLineService.ExportToExcelAsync(cycleId);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"NCBA_OPEX_Budget_Cycle_{cycleId}.xlsx");
    }
}
