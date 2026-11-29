using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NCBABudget.API.DTOs;
using NCBABudget.API.Security;
using NCBABudget.API.Services;

namespace NCBABudget.API.Controllers;

[ApiController]
[Route("api/cycles/{cycleId:int}/entry")]
[Authorize(Policy = PolicyNames.RequireCommercialServices)]
public class EntryController : ControllerBase
{
    private readonly IEntryService _entryService;
    private readonly ICurrentUserService _currentUser;

    public EntryController(IEntryService entryService, ICurrentUserService currentUser)
    {
        _entryService = entryService;
        _currentUser = currentUser;
    }

    [HttpGet("progress")]
    public async Task<ActionResult<EntryProgressDto>> GetProgress(int cycleId)
    {
        try
        {
            return Ok(await _entryService.GetEntryProgressAsync(cycleId));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("vendors")]
    public async Task<ActionResult<List<VendorQueueDto>>> GetVendorQueue(int cycleId, [FromQuery] string? search)
    {
        try
        {
            return Ok(await _entryService.GetVendorQueueAsync(cycleId, search));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("vendors/{vendorId:int}")]
    public async Task<ActionResult<VendorEntryDto>> GetVendorLines(int cycleId, int vendorId)
    {
        try
        {
            var result = await _entryService.GetVendorLinesAsync(cycleId, vendorId);
            if (result == null) return NotFound(new { message = $"Vendor {vendorId} not found." });
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("proposals")]
    public async Task<ActionResult<List<ProposalEntryDto>>> GetOpenProposals(int cycleId)
    {
        try
        {
            return Ok(await _entryService.GetOpenProposalsAsync(cycleId));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPut("lines/{lineId:int}/confirm")]
    public async Task<ActionResult<CostLineEntryDto>> ConfirmLine(int cycleId, int lineId, [FromBody] ConfirmLineDto dto)
    {
        try
        {
            var userId = string.IsNullOrWhiteSpace(_currentUser.Email) ? "unknown" : _currentUser.Email;
            return Ok(await _entryService.ConfirmLineAsync(cycleId, lineId, dto, userId));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("proposals/{proposalId:int}/resolve")]
    public async Task<ActionResult<ProposalMatchResultDto>> ResolveProposal(int cycleId, int proposalId, [FromBody] ResolveProposalDto dto)
    {
        try
        {
            var userId = string.IsNullOrWhiteSpace(_currentUser.Email) ? "unknown" : _currentUser.Email;
            return Ok(await _entryService.ResolveProposalAsync(cycleId, proposalId, dto, userId));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("completion-check")]
    public async Task<ActionResult<EntryCompletionCheckDto>> GetCompletionCheck(int cycleId)
    {
        try
        {
            return Ok(await _entryService.GetCompletionCheckAsync(cycleId));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
