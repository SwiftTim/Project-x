using Microsoft.EntityFrameworkCore;
using NCBABudget.API.Data;
using NCBABudget.API.DTOs;
using NCBABudget.API.Models;

namespace NCBABudget.API.Services;

public class ScenarioService : IScenarioService
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<ScenarioService> _logger;

    public ScenarioService(ApplicationDbContext db, ILogger<ScenarioService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IEnumerable<ScenarioDto>> GetScenariosAsync(int cycleId)
    {
        var scenarios = await _db.ChallengeScenarios
            .Include(s => s.ScenarioLines)
            .Include(s => s.Appeals)
            .Where(s => s.CycleId == cycleId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();

        return scenarios.Select(s => new ScenarioDto
        {
            Id = s.Id,
            CycleId = s.CycleId,
            TargetAmount = s.TargetAmount,
            AllocationMethod = s.AllocationMethod,
            Status = s.Status.ToString(),
            CreatedAt = s.CreatedAt,
            CreatedBy = s.CreatedBy,
            TotalCutsProposed = s.ScenarioLines.Sum(l => l.SuggestedCut),
            LineCount = s.ScenarioLines.Count,
            PendingAppealsCount = s.Appeals.Count(a => a.Status == AppealStatus.Pending)
        });
    }

    public async Task<ScenarioDto> CreateScenarioAsync(int cycleId, CreateScenarioDto dto, string userId)
    {
        var allLines = await _db.CostLines
            .Include(l => l.VendorService)
                .ThenInclude(s => s.Department)
            .Include(l => l.VendorService)
                .ThenInclude(s => s.Vendor)
            .Where(l => l.CycleId == cycleId)
            .ToListAsync();

        var totalBudget = allLines.Sum(l => l.CostInKes);
        var gap = totalBudget - dto.TargetAmount;

        var scenario = new ChallengeScenario
        {
            CycleId = cycleId,
            TargetAmount = dto.TargetAmount,
            AllocationMethod = dto.AllocationMethod ?? "FairnessWeighted (FlexibleSpend + Additions)",
            Status = ScenarioStatus.Draft,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };

        if (gap <= 0)
        {
            // Already at or under target
            _db.ChallengeScenarios.Add(scenario);
            await _db.SaveChangesAsync();
            return (await GetScenarioByIdAsync(cycleId, scenario.Id))!;
        }

        // 1. Separate protected lines vs flexible lines
        // Lines with PricingBasis == Contracted or critical systems are protected
        var protectedLines = allLines.Where(l => l.PricingBasis == PricingBasis.Contracted).ToList();
        var flexibleLines = allLines.Where(l => l.PricingBasis != PricingBasis.Contracted).ToList();

        // 2. Department groupings for fair allocation
        var deptGroups = flexibleLines
            .GroupBy(l => l.VendorService.DepartmentId ?? 0)
            .Select(g => new
            {
                DeptId = g.Key,
                DeptName = g.First().VendorService.Department?.Name ?? "General Tech",
                FlexibleSpend = g.Sum(x => x.CostInKes),
                Lines = g.ToList()
            }).ToList();

        var totalFlexibleSpend = deptGroups.Sum(d => d.FlexibleSpend);
        decimal remainingGapToAllocate = gap;

        // Allocation step: cut proportional to flexible spend & discretionary additions
        foreach (var group in deptGroups)
        {
            var deptShareRatio = totalFlexibleSpend > 0 ? (group.FlexibleSpend / totalFlexibleSpend) : 0;
            var deptCutTarget = gap * deptShareRatio;

            // Cut from within department's lines: highest cost non-protected lines first
            var sortedDeptLines = group.Lines.OrderByDescending(l => l.CostInKes).ToList();
            var accumulatedDeptCut = 0m;

            foreach (var line in sortedDeptLines)
            {
                if (accumulatedDeptCut >= deptCutTarget) break;

                // Max 25% safe reduction per line
                var safeCutForLine = Math.Min(line.CostInKes * 0.25m, deptCutTarget - accumulatedDeptCut);
                accumulatedDeptCut += safeCutForLine;

                scenario.ScenarioLines.Add(new ScenarioLine
                {
                    CostLineId = line.Id,
                    SuggestedCut = safeCutForLine,
                    Rationale = $"Fair-share allocation ({deptShareRatio:P1} of flexible pool). Prioritises discretionary elements.",
                    IsProtected = false
                });
            }
        }

        _db.ChallengeScenarios.Add(scenario);
        await _db.SaveChangesAsync();

        return (await GetScenarioByIdAsync(cycleId, scenario.Id))!;
    }

    public async Task<ScenarioDto?> GetScenarioByIdAsync(int cycleId, int scenarioId)
    {
        var s = await _db.ChallengeScenarios
            .Include(x => x.ScenarioLines)
                .ThenInclude(l => l.CostLine)
                    .ThenInclude(cl => cl.VendorService)
                        .ThenInclude(vs => vs.Department)
            .Include(x => x.ScenarioLines)
                .ThenInclude(l => l.CostLine)
                    .ThenInclude(cl => cl.VendorService)
                        .ThenInclude(vs => vs.Vendor)
            .Include(x => x.Appeals)
            .FirstOrDefaultAsync(x => x.Id == scenarioId && x.CycleId == cycleId);

        if (s == null) return null;

        var deptImpacts = s.ScenarioLines
            .GroupBy(l => l.CostLine.VendorService.Department?.Name ?? "Unassigned")
            .Select(g => new DeptImpactDto
            {
                DepartmentName = g.Key,
                TotalCutKes = g.Sum(x => x.SuggestedCut),
                AffectedLinesCount = g.Count()
            }).ToList();

        return new ScenarioDto
        {
            Id = s.Id,
            CycleId = s.CycleId,
            TargetAmount = s.TargetAmount,
            AllocationMethod = s.AllocationMethod,
            Status = s.Status.ToString(),
            CreatedAt = s.CreatedAt,
            CreatedBy = s.CreatedBy,
            TotalCutsProposed = s.ScenarioLines.Sum(l => l.SuggestedCut),
            LineCount = s.ScenarioLines.Count,
            PendingAppealsCount = s.Appeals.Count(a => a.Status == AppealStatus.Pending),
            DepartmentImpacts = deptImpacts,
            Lines = s.ScenarioLines.Select(l => new ScenarioLineDto
            {
                Id = l.Id,
                CostLineId = l.CostLineId,
                ServiceName = l.CostLine.VendorService.ServiceName,
                VendorName = l.CostLine.VendorService.Vendor.VendorName,
                OriginalCostKes = l.CostLine.CostInKes,
                SuggestedCutKes = l.SuggestedCut,
                RevisedCostKes = l.CostLine.CostInKes - l.SuggestedCut,
                Rationale = l.Rationale,
                IsProtected = l.IsProtected
            }).ToList()
        };
    }

    public async Task<bool> PublishScenarioAsync(int cycleId, int scenarioId, string userId)
    {
        var scenario = await _db.ChallengeScenarios.FirstOrDefaultAsync(s => s.Id == scenarioId && s.CycleId == cycleId);
        if (scenario == null) return false;

        scenario.Status = ScenarioStatus.Published;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<AppealDto> RaiseAppealAsync(int cycleId, int scenarioId, int deptId, CreateAppealDto dto, string userId)
    {
        var appeal = new Appeal
        {
            ScenarioId = scenarioId,
            DepartmentId = deptId,
            Reason = dto.Reason,
            Evidence = dto.Evidence ?? string.Empty,
            Status = AppealStatus.Pending,
            DecidedBy = string.Empty,
            DecisionNotes = string.Empty
        };

        _db.Appeals.Add(appeal);
        await _db.SaveChangesAsync();

        return new AppealDto
        {
            Id = appeal.Id,
            ScenarioId = appeal.ScenarioId,
            DepartmentId = appeal.DepartmentId,
            Reason = appeal.Reason,
            Evidence = appeal.Evidence,
            Status = appeal.Status.ToString()
        };
    }

    public async Task<bool> DecideAppealAsync(int cycleId, int scenarioId, int appealId, string decision, string notes, string userId)
    {
        var appeal = await _db.Appeals.FirstOrDefaultAsync(a => a.Id == appealId && a.ScenarioId == scenarioId);
        if (appeal == null) return false;

        if (Enum.TryParse<AppealStatus>(decision, true, out var status))
        {
            appeal.Status = status;
        }
        else
        {
            appeal.Status = decision.Equals("Accept", StringComparison.OrdinalIgnoreCase) ? AppealStatus.Approved : AppealStatus.Rejected;
        }

        appeal.DecidedBy = userId;
        appeal.DecidedAt = DateTime.UtcNow;
        appeal.DecisionNotes = notes;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<DeptResponseDto>> GetDeptResponsesAsync(int cycleId, int scenarioId)
    {
        return await _db.DeptChallengeResponses
            .Include(r => r.Department)
            .Where(r => r.ScenarioId == scenarioId)
            .Select(r => new DeptResponseDto
            {
                Id = r.Id,
                ScenarioId = r.ScenarioId,
                DepartmentId = r.DepartmentId,
                DepartmentName = r.Department.Name,
                ResponseStatus = r.ResponseStatus,
                RespondedBy = r.RespondedBy,
                RespondedAt = r.RespondedAt
            }).ToListAsync();
    }
}
