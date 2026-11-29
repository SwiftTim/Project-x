using Microsoft.EntityFrameworkCore;
using NCBABudget.API.Data;
using NCBABudget.API.DTOs;
using NCBABudget.API.Models;

namespace NCBABudget.API.Services;

public class CycleService : ICycleService
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<CycleService> _logger;

    public CycleService(ApplicationDbContext db, ILogger<CycleService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IEnumerable<CycleDto>> GetAllCyclesAsync(int? year, string? status)
    {
        var query = _db.BudgetCycles.Include(c => c.Stages).AsQueryable();

        if (year.HasValue)
            query = query.Where(c => c.Year == year.Value);

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<BudgetCycleStatus>(status, true, out var cycleStatus))
            query = query.Where(c => c.Status == cycleStatus);

        var cycles = await query.OrderByDescending(c => c.Year).ToListAsync();

        return cycles.Select(c => new CycleDto
        {
            Id = c.Id,
            Name = c.Name,
            Year = c.Year,
            Status = c.Status.ToString(),
            StartDate = c.StartDate,
            EndDate = c.EndDate,
            BaselineYear = c.BaselineYear,
            DefaultCpiPct = c.DefaultCpiPct,
            CreatedBy = c.CreatedBy,
            CreatedAt = c.CreatedAt,
            Stages = c.Stages.OrderBy(s => s.StageNumber).Select(s => new CycleStageDto
            {
                Id = s.Id,
                CycleId = s.CycleId,
                StageNumber = s.StageNumber,
                Name = s.Name,
                Status = s.Status.ToString(),
                OpenDate = s.OpenDate,
                CloseDate = s.CloseDate,
                OwnerId = s.OwnerId
            }).ToList()
        });
    }

    public async Task<CycleDto?> GetCycleByIdAsync(int id)
    {
        var c = await _db.BudgetCycles.Include(x => x.Stages).FirstOrDefaultAsync(x => x.Id == id);
        if (c == null) return null;

        return new CycleDto
        {
            Id = c.Id,
            Name = c.Name,
            Year = c.Year,
            Status = c.Status.ToString(),
            StartDate = c.StartDate,
            EndDate = c.EndDate,
            BaselineYear = c.BaselineYear,
            DefaultCpiPct = c.DefaultCpiPct,
            CreatedBy = c.CreatedBy,
            CreatedAt = c.CreatedAt,
            Stages = c.Stages.OrderBy(s => s.StageNumber).Select(s => new CycleStageDto
            {
                Id = s.Id,
                CycleId = s.CycleId,
                StageNumber = s.StageNumber,
                Name = s.Name,
                Status = s.Status.ToString(),
                OpenDate = s.OpenDate,
                CloseDate = s.CloseDate,
                OwnerId = s.OwnerId
            }).ToList()
        };
    }

    public async Task<CycleDto> CreateCycleAsync(CreateCycleDto dto, string userId)
    {
        var cycle = new BudgetCycle
        {
            Name = dto.Name,
            Year = dto.Year,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            BaselineYear = dto.BaselineYear,
            DefaultCpiPct = dto.DefaultCpiPct,
            Status = BudgetCycleStatus.Draft,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };

        // Standard 9-stage workflow from Concept Paper
        var stageNames = new[]
        {
            "0. Cycle Configuration",
            "1. Department Review & Proposals",
            "2. Commercial & Finance Validation",
            "3. Business Performance Review",
            "4. Group Director Challenge",
            "5. Finance Challenge",
            "6. Scenario Design & Dept Response",
            "7. Final Reconciliation & Approval",
            "8. Publish & Archive"
        };

        for (int i = 0; i < stageNames.Length; i++)
        {
            cycle.Stages.Add(new CycleStage
            {
                StageNumber = i,
                Name = stageNames[i],
                Status = i == 0 ? StageStatus.Open : StageStatus.Pending,
                OpenDate = i == 0 ? dto.StartDate : null,
                CloseDate = i == 0 ? dto.StartDate.AddDays(7) : null
            });
        }

        _db.BudgetCycles.Add(cycle);
        await _db.SaveChangesAsync();

        return (await GetCycleByIdAsync(cycle.Id))!;
    }

    public async Task<bool> PublishCycleAsync(int id, string userId)
    {
        var cycle = await _db.BudgetCycles.Include(c => c.Stages).FirstOrDefaultAsync(c => c.Id == id);
        if (cycle == null) return false;

        cycle.Status = BudgetCycleStatus.Open;
        // Advance stage 1
        var stage1 = cycle.Stages.FirstOrDefault(s => s.StageNumber == 1);
        if (stage1 != null)
        {
            stage1.Status = StageStatus.Open;
            stage1.OpenDate = DateTime.UtcNow;
            stage1.CloseDate = DateTime.UtcNow.AddDays(14); // 2-week window as per Concept Paper
        }

        var stage0 = cycle.Stages.FirstOrDefault(s => s.StageNumber == 0);
        if (stage0 != null)
        {
            stage0.Status = StageStatus.Closed;
        }

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> OpenStageAsync(int cycleId, int stageNum, string userId)
    {
        var stage = await _db.CycleStages.FirstOrDefaultAsync(s => s.CycleId == cycleId && s.StageNumber == stageNum);
        if (stage == null) return false;

        stage.Status = StageStatus.Open;
        stage.OpenDate = DateTime.UtcNow;
        stage.CloseDate = DateTime.UtcNow.AddDays(stageNum == 6 ? 3 : 14); // Stage 6 is 3-day turnaround

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CloseStageAsync(int cycleId, int stageNum, string userId)
    {
        var stage = await _db.CycleStages.FirstOrDefaultAsync(s => s.CycleId == cycleId && s.StageNumber == stageNum);
        if (stage == null) return false;

        if (stageNum == 2)
        {
            var unconfirmed = await _db.CostLines
                .CountAsync(l => l.CycleId == cycleId && l.EntryStatus != "Confirmed");
            var unmatchedProposals = await _db.Proposals
                .CountAsync(p => p.Submission.CycleId == cycleId &&
                                 (p.Status == ProposalStatus.Submitted || p.Status == ProposalStatus.UnderReview) &&
                                 (p.ProposalMatch == null || p.ProposalMatch.Decision == "Returned"));
            var missingJustification = await _db.CostLines
                .CountAsync(l => l.CycleId == cycleId &&
                                 l.IsCustom &&
                                 !l.Adjustments.Any(a => !string.IsNullOrWhiteSpace(a.Justification)));

            var blockers = new List<string>();
            if (unconfirmed > 0) blockers.Add($"{unconfirmed} cost line(s) are unconfirmed");
            if (unmatchedProposals > 0) blockers.Add($"{unmatchedProposals} submitted proposal(s) are unmatched");
            if (missingJustification > 0) blockers.Add($"{missingJustification} custom line(s) lack justification");

            if (blockers.Count > 0)
                throw new InvalidOperationException($"Cannot close Stage 2: {string.Join("; ", blockers)}.");
        }

        stage.Status = StageStatus.Closed;
        stage.CloseDate = DateTime.UtcNow;

        // Create immutable stage snapshot
        var lines = await _db.CostLines.Where(l => l.CycleId == cycleId).ToListAsync();
        var snapshot = new CycleSnapshot
        {
            CycleId = cycleId,
            StageNumber = stageNum,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId,
            SnapshotData = System.Text.Json.JsonSerializer.Serialize(lines)
        };
        _db.CycleSnapshots.Add(snapshot);

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<DashboardDto> GetDashboardAsync(int cycleId)
    {
        var lines = await _db.CostLines
            .Include(l => l.VendorService)
                .ThenInclude(s => s.Vendor)
            .Include(l => l.VendorService)
                .ThenInclude(s => s.Department)
            .Include(l => l.TaxTreatment)
            .Where(l => l.CycleId == cycleId)
            .ToListAsync();

        var totalKes = lines.Sum(l => l.CostInKes);
        var totalLines = lines.Count;
        var validatedLines = lines.Count(l => l.FinanceStatus == FinanceValidationStatus.Validated);
        var pendingLines = lines.Count(l => l.FinanceStatus == FinanceValidationStatus.Pending);

        var byDept = lines
            .GroupBy(l => l.VendorService.Department?.Name ?? "Unassigned")
            .Select(g => new DeptSpendDto
            {
                DepartmentName = g.Key,
                TotalKes = g.Sum(x => x.CostInKes),
                LineCount = g.Count()
            }).OrderByDescending(d => d.TotalKes).ToList();

        var byVendor = lines
            .GroupBy(l => l.VendorService.Vendor.VendorName)
            .Select(g => new VendorSpendDto
            {
                VendorName = g.Key,
                TotalKes = g.Sum(x => x.CostInKes),
                ServiceCount = g.Count()
            }).OrderByDescending(v => v.TotalKes).Take(10).ToList();

        var byCurrency = lines
            .GroupBy(l => l.Currency)
            .Select(g => new CurrencySpendDto
            {
                Currency = g.Key,
                NativeTotal = g.Sum(x => x.TotalCostInclTax),
                KesEquivalent = g.Sum(x => x.CostInKes)
            }).ToList();

        var byTax = lines
            .GroupBy(l => l.TaxTreatment?.TreatmentCode ?? "None")
            .Select(g => new TaxTreatmentSpendDto
            {
                TreatmentCode = g.Key,
                TotalTaxKes = g.Sum(x => x.TaxAmount * x.FxRate),
                LineCount = g.Count()
            }).ToList();

        return new DashboardDto
        {
            CycleId = cycleId,
            TotalKes = totalKes,
            TotalLines = totalLines,
            ValidatedLines = validatedLines,
            PendingValidationLines = pendingLines,
            ByDepartment = byDept,
            ByVendor = byVendor,
            ByCurrency = byCurrency,
            ByTaxTreatment = byTax,
            GrowthDrivers = new List<GrowthDriverDto>
            {
                new() { DriverName = "Contract Indexation / CPI", AmountKes = totalKes * 0.03m, Percentage = 3.0m },
                new() { DriverName = "New Discretionary Additions", AmountKes = totalKes * 0.12m, Percentage = 12.0m },
                new() { DriverName = "FX Currency Fluctuations", AmountKes = totalKes * 0.04m, Percentage = 4.0m },
                new() { DriverName = "Scope Expansion", AmountKes = totalKes * 0.05m, Percentage = 5.0m }
            }
        };
    }

    public async Task<IEnumerable<CycleSnapshotDto>> GetSnapshotsAsync(int cycleId)
    {
        return await _db.CycleSnapshots
            .Where(s => s.CycleId == cycleId)
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new CycleSnapshotDto
            {
                Id = s.Id,
                CycleId = s.CycleId,
                StageNumber = s.StageNumber,
                CreatedAt = s.CreatedAt,
                CreatedBy = s.CreatedBy
            }).ToListAsync();
    }

    public async Task<bool> RollForwardAsync(int sourceCycleId, CreateCycleDto newCycleDto, string userId)
    {
        var newCycle = await CreateCycleAsync(newCycleDto, userId);

        var prevLines = await _db.CostLines
            .Include(l => l.TaxTreatment)
            .Where(l => l.CycleId == sourceCycleId)
            .ToListAsync();

        var latestRates = await _db.FxRates
            .Where(r => r.ToCurrency == "KES")
            .OrderByDescending(r => r.RateDate)
            .ToListAsync();
        var rateByCurrency = latestRates
            .GroupBy(r => r.FromCurrency.ToUpperInvariant())
            .ToDictionary(g => g.Key, g => g.First().Rate);

        foreach (var old in prevLines)
        {
            // Only apply CPI to CPI-priced lines; Fixed and Contracted stay at prior-year base
            var baseCost = old.PricingBasis == PricingBasis.CPI
                ? Math.Round(old.BaseCost * (1m + (newCycleDto.DefaultCpiPct / 100m)), 2)
                : old.BaseCost;

            var taxRate = old.TaxTreatment?.Rate ?? 0m;
            var taxAmt = Math.Round(baseCost * taxRate, 2);
            var total = baseCost + taxAmt;

            decimal fxRate;
            if (string.Equals(old.Currency, "KES", StringComparison.OrdinalIgnoreCase))
            {
                fxRate = 1m;
            }
            else if (rateByCurrency.TryGetValue(old.Currency.ToUpperInvariant(), out var dbRate))
            {
                fxRate = dbRate;
            }
            else
            {
                throw new InvalidOperationException($"No approved FX rate found in database for currency '{old.Currency}'.");
            }

            var kes = Math.Round(total * fxRate, 2);

            var newLine = new CostLine
            {
                CycleId = newCycle.Id,
                VendorServiceId = old.VendorServiceId,
                PricingBasis = old.PricingBasis,
                CpiPct = old.PricingBasis == PricingBasis.CPI ? newCycleDto.DefaultCpiPct : 0m,
                PriorYearBaseNative = old.BaseCost,
                ComputedBaseNative = baseCost,
                BaseCost = baseCost,
                TaxTreatmentId = old.TaxTreatmentId,
                TaxAmount = taxAmt,
                TotalCostInclTax = total,
                Currency = old.Currency,
                FxRate = fxRate,
                CostInKes = kes,
                EntryStatus = "Unconfirmed",
                FinanceStatus = FinanceValidationStatus.Pending,
                EvidenceUrl = old.EvidenceUrl
            };
            _db.CostLines.Add(newLine);
        }

        await _db.SaveChangesAsync();
        return true;
    }
}
