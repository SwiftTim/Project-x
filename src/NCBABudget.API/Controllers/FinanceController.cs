using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NCBABudget.API.DTOs;
using NCBABudget.API.Security;
using NCBABudget.API.Services;

namespace NCBABudget.API.Controllers;

[ApiController]
[Route("api/cycles/{cycleId:int}/[controller]")]
[Authorize(Policy = PolicyNames.RequireCommercialServices)]
public class FinanceController : ControllerBase
{
    private readonly IFinanceService _financeService;
    private readonly ILogger<FinanceController> _logger;

    public FinanceController(IFinanceService financeService, ILogger<FinanceController> logger)
    {
        _financeService = financeService;
        _logger = logger;
    }

    /// <summary>
    /// Gets the Finance Resource workbench with queues (Vendor mismatches, Tax review, FX unconfirmed, Actuals).
    /// </summary>
    [HttpGet("workbench")]
    [ProducesResponseType(typeof(FinanceWorkbenchDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetWorkbench(int cycleId)
    {
        var result = await _financeService.GetWorkbenchAsync(cycleId);
        return Ok(result);
    }

    /// <summary>
    /// Validates an individual cost line.
    /// </summary>
    [HttpPut("lines/{costLineId:int}/validate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ValidateLine(int cycleId, int costLineId, [FromBody] ValidateLineDto dto)
    {
        var userId = User.Identity?.Name ?? "FinanceResource";
        var success = await _financeService.ValidateLineAsync(cycleId, costLineId, userId, dto.Notes);
        if (!success) return NotFound();
        return Ok(new { success = true });
    }

    /// <summary>
    /// Raises a Tax Review query to the Tax Steward.
    /// </summary>
    [HttpPut("lines/{costLineId:int}/query")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RaiseTaxQuery(int cycleId, int costLineId, [FromBody] RaiseTaxQueryDto dto)
    {
        var userId = User.Identity?.Name ?? "FinanceResource";
        var success = await _financeService.RaiseTaxQueryAsync(cycleId, costLineId, dto.QueryText, userId);
        if (!success) return NotFound();
        return Ok(new { success = true });
    }

    /// <summary>
    /// Bulk validates low-risk lines according to sampling rules.
    /// </summary>
    [HttpPut("lines/bulk-validate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> BulkValidate(int cycleId, [FromBody] BulkValidateDto dto)
    {
        var userId = User.Identity?.Name ?? "FinanceResource";
        var success = await _financeService.BulkValidateAsync(cycleId, dto.LineIds, userId);
        return Ok(new { success });
    }

    /// <summary>
    /// Issues the formal Finance Validation Certificate required to pass Stage 2 Gate.
    /// </summary>
    [HttpPost("certificate")]
    [ProducesResponseType(typeof(FinanceCertificateDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> IssueCertificate(int cycleId)
    {
        var userId = User.Identity?.Name ?? "FinanceResource";
        var cert = await _financeService.IssueCertificateAsync(cycleId, userId);
        return Ok(cert);
    }

    /// <summary>
    /// Gets the current Finance Validation Certificate.
    /// </summary>
    [HttpGet("certificate")]
    [ProducesResponseType(typeof(FinanceCertificateDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCertificate(int cycleId)
    {
        var cert = await _financeService.GetCertificateAsync(cycleId);
        if (cert == null) return NotFound();
        return Ok(cert);
    }
}
