using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NCBABudget.API.Models;
using NCBABudget.API.Security;
using NCBABudget.API.Services;

namespace NCBABudget.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AuditController : ControllerBase
{
    private readonly IAuditService _auditService;

    public AuditController(IAuditService auditService)
    {
        _auditService = auditService;
    }

    /// <summary>
    /// Gets audit log trail for a cycle or entity. Read-only for Auditors & Administrators.
    /// </summary>
    [HttpGet("cycles/{cycleId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAuditTrail(
        int cycleId,
        [FromQuery] string? entityType = null,
        [FromQuery] string? entityId = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var logs = await _auditService.GetAuditTrailAsync(cycleId, entityType, entityId, page, pageSize);
        return Ok(logs);
    }

    /// <summary>
    /// Exports cycle audit logs to CSV format for bank SIEM ingestion.
    /// </summary>
    [HttpGet("cycles/{cycleId:int}/export/csv")]
    public async Task<IActionResult> ExportCsv(int cycleId)
    {
        var csv = await _auditService.ExportAuditCsvAsync(cycleId);
        return File(Encoding.UTF8.GetBytes(csv), "text/csv", $"NCBA_Audit_Trail_Cycle_{cycleId}.csv");
    }
}
