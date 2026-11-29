using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NCBABudget.API.DTOs;
using NCBABudget.API.Security;
using NCBABudget.API.Services;

namespace NCBABudget.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = PolicyNames.RequireDepartmentParticipant)]
public class CyclesController : ControllerBase
{
    private readonly ICycleService _cycleService;
    private readonly ILogger<CyclesController> _logger;

    public CyclesController(ICycleService cycleService, ILogger<CyclesController> logger)
    {
        _cycleService = cycleService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CycleDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int? year, [FromQuery] string? status)
    {
        var cycles = await _cycleService.GetAllCyclesAsync(year, status);
        return Ok(cycles);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CycleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var cycle = await _cycleService.GetCycleByIdAsync(id);
        if (cycle == null) return NotFound();
        return Ok(cycle);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.RequireHeadOfCS)]
    [ProducesResponseType(typeof(CycleDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateCycleDto dto)
    {
        var userId = User.Identity?.Name ?? "Administrator";
        var cycle = await _cycleService.CreateCycleAsync(dto, userId);
        return CreatedAtAction(nameof(GetById), new { id = cycle.Id }, cycle);
    }

    [HttpPut("{id:int}/publish")]
    [Authorize(Policy = PolicyNames.RequireHeadOfCS)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Publish(int id)
    {
        var userId = User.Identity?.Name ?? "Administrator";
        var success = await _cycleService.PublishCycleAsync(id, userId);
        if (!success) return NotFound();
        return Ok(new { success = true });
    }

    [HttpPut("{id:int}/stages/{stageNum:int}/open")]
    [Authorize(Policy = PolicyNames.RequireHeadOfCS)]
    public async Task<IActionResult> OpenStage(int id, int stageNum)
    {
        var userId = User.Identity?.Name ?? "Administrator";
        var success = await _cycleService.OpenStageAsync(id, stageNum, userId);
        return Ok(new { success });
    }

    [HttpPut("{id:int}/stages/{stageNum:int}/close")]
    [Authorize(Policy = PolicyNames.RequireHeadOfCS)]
    public async Task<IActionResult> CloseStage(int id, int stageNum)
    {
        try
        {
            var userId = User.Identity?.Name ?? "Administrator";
            var success = await _cycleService.CloseStageAsync(id, stageNum, userId);
            return Ok(new { success });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id:int}/dashboard")]
    [ProducesResponseType(typeof(DashboardDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDashboard(int id)
    {
        var dash = await _cycleService.GetDashboardAsync(id);
        return Ok(dash);
    }

    [HttpGet("{id:int}/snapshots")]
    [ProducesResponseType(typeof(IEnumerable<CycleSnapshotDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSnapshots(int id)
    {
        var snaps = await _cycleService.GetSnapshotsAsync(id);
        return Ok(snaps);
    }

    [HttpPost("{id:int}/rollforward")]
    [Authorize(Policy = PolicyNames.RequireHeadOfCS)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> RollForward(int id, [FromBody] CreateCycleDto newCycleDto)
    {
        var userId = User.Identity?.Name ?? "Administrator";
        var success = await _cycleService.RollForwardAsync(id, newCycleDto, userId);
        return Ok(new { success });
    }
}
