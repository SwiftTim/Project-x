using Microsoft.AspNetCore.Mvc;
using NCBABudget.API.DTOs;
using NCBABudget.API.Services;

namespace NCBABudget.API.Controllers;

[ApiController]
[Route("api/cycles/{cycleId:int}/[controller]")]
public class ScenariosController : ControllerBase
{
    private readonly IScenarioService _scenarioService;

    public ScenariosController(IScenarioService scenarioService)
    {
        _scenarioService = scenarioService;
    }

    /// <summary>
    /// Lists all challenge scenarios for the cycle.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ScenarioDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetScenarios(int cycleId)
    {
        var scenarios = await _scenarioService.GetScenariosAsync(cycleId);
        return Ok(scenarios);
    }

    /// <summary>
    /// Creates a new reduction scenario based on target ceiling and fairness allocation metrics.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ScenarioDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateScenario(int cycleId, [FromBody] CreateScenarioDto dto)
    {
        var userId = User.Identity?.Name ?? "HeadCommercialServices";
        var scenario = await _scenarioService.CreateScenarioAsync(cycleId, dto, userId);
        return Ok(scenario);
    }

    /// <summary>
    /// Gets detailed scenario with department cuts and suggested line reductions.
    /// </summary>
    [HttpGet("{scenarioId:int}")]
    [ProducesResponseType(typeof(ScenarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetScenarioById(int cycleId, int scenarioId)
    {
        var scenario = await _scenarioService.GetScenarioByIdAsync(cycleId, scenarioId);
        if (scenario == null) return NotFound();
        return Ok(scenario);
    }

    /// <summary>
    /// Publishes scenario to department heads for the 3-day response window.
    /// </summary>
    [HttpPost("{scenarioId:int}/publish")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> PublishScenario(int cycleId, int scenarioId)
    {
        var userId = User.Identity?.Name ?? "HeadCommercialServices";
        var success = await _scenarioService.PublishScenarioAsync(cycleId, scenarioId, userId);
        return Ok(new { success });
    }

    /// <summary>
    /// Raises an appeal from a department against suggested cuts.
    /// </summary>
    [HttpPost("{scenarioId:int}/departments/{deptId:int}/appeals")]
    [ProducesResponseType(typeof(AppealDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> RaiseAppeal(int cycleId, int scenarioId, int deptId, [FromBody] CreateAppealDto dto)
    {
        var userId = User.Identity?.Name ?? "DepartmentHead";
        var appeal = await _scenarioService.RaiseAppealAsync(cycleId, scenarioId, deptId, dto, userId);
        return Ok(appeal);
    }

    /// <summary>
    /// Commercial Services / Group Director decision on an appeal.
    /// </summary>
    [HttpPut("{scenarioId:int}/appeals/{appealId:int}/decide")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> DecideAppeal(int cycleId, int scenarioId, int appealId, [FromBody] DecideAppealDto dto)
    {
        var userId = User.Identity?.Name ?? "HeadCommercialServices";
        var success = await _scenarioService.DecideAppealAsync(cycleId, scenarioId, appealId, dto.Decision, dto.Notes ?? string.Empty, userId);
        return Ok(new { success });
    }

    /// <summary>
    /// Gets department head responses to scenario targets.
    /// </summary>
    [HttpGet("{scenarioId:int}/responses")]
    [ProducesResponseType(typeof(IEnumerable<DeptResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetResponses(int cycleId, int scenarioId)
    {
        var responses = await _scenarioService.GetDeptResponsesAsync(cycleId, scenarioId);
        return Ok(responses);
    }
}
