using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NCBABudget.API.DTOs;
using NCBABudget.API.Services;

namespace NCBABudget.API.Controllers;

[ApiController]
[Route("api/cycles/{cycleId:int}/[controller]")]
public class CostLinesController : ControllerBase
{
    private readonly ICostLineService _costLineService;
    private readonly ILogger<CostLinesController> _logger;

    public CostLinesController(ICostLineService costLineService, ILogger<CostLinesController> logger)
    {
        _costLineService = costLineService;
        _logger = logger;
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
        var result = await _costLineService.GetCostLinesAsync(cycleId, page, pageSize, deptId, vendorId, financeStatus, currency);
        return Ok(result);
    }

    /// <summary>
    /// Updates pricing basis, CPI rate, tax treatment, or FX for a cost line.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CostLineDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCostLine(int cycleId, int id, [FromBody] UpdateCostLineDto dto)
    {
        var userId = User.Identity?.Name ?? "CommercialPreparer";
        var result = await _costLineService.UpdateCostLineAsync(cycleId, id, dto, userId);
        if (result == null) return NotFound();
        return Ok(result);
    }

    /// <summary>
    /// Attaches contract or LPO evidence to a cost line.
    /// </summary>
    [HttpPut("{id:int}/evidence")]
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
