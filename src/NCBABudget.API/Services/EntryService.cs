using Microsoft.EntityFrameworkCore;
using NCBABudget.API.Data;
using NCBABudget.API.DTOs;
using NCBABudget.API.Models;

namespace NCBABudget.API.Services;

public interface IEntryService
{
    Task<EntryProgressDto> GetEntryProgressAsync(int cycleId);
    Task<List<VendorQueueDto>> GetVendorQueueAsync(int cycleId, string? search);
    Task<VendorEntryDto?> GetVendorLinesAsync(int cycleId, int vendorId);
    Task<List<ProposalEntryDto>> GetOpenProposalsAsync(int cycleId);
    Task<CostLineEntryDto> ConfirmLineAsync(int cycleId, int lineId, ConfirmLineDto dto, string userId);
    Task<ProposalMatchResultDto> ResolveProposalAsync(int cycleId, int proposalId, ResolveProposalDto dto, string userId);
    Task<EntryCompletionCheckDto> GetCompletionCheckAsync(int cycleId);
}

public class EntryService : IEntryService
{
    private readonly ApplicationDbContext _db;

    public EntryService(ApplicationDbContext db)
    {
        _db = db;
    }

    private async Task EnsureCycleExistsAsync(int cycleId)
    {
        var exists = await _db.BudgetCycles.AnyAsync(c => c.Id == cycleId);
        if (!exists)
            throw new KeyNotFoundException($"Budget cycle {cycleId} was not found.");
    }

    private async Task<decimal> ResolveFxRateAsync(string currency)
    {
        if (string.Equals(currency, "KES", StringComparison.OrdinalIgnoreCase))
            return 1m;

        var fx = await _db.FxRates
            .Where(r => r.FromCurrency == currency.ToUpperInvariant() && r.ToCurrency == "KES")
            .OrderByDescending(r => r.RateDate)
            .FirstOrDefaultAsync();

        if (fx == null)
            throw new InvalidOperationException($"No approved FX rate found in database for currency '{currency}'.");

        return fx.Rate;
    }

    public async Task<EntryProgressDto> GetEntryProgressAsync(int cycleId)
    {
        var cycle = await _db.BudgetCycles.FirstOrDefaultAsync(c => c.Id == cycleId)
            ?? throw new KeyNotFoundException($"Budget cycle {cycleId} was not found.");

        var lines = await _db.CostLines
            .Where(l => l.CycleId == cycleId)
            .Select(l => new { l.EntryStatus, VendorId = l.VendorService.VendorId })
            .ToListAsync();

        var vendorGroups = lines.GroupBy(l => l.VendorId).ToList();
        var confirmedVendors = vendorGroups.Count(g => g.All(x => x.EntryStatus == "Confirmed"));

        var openProposals = await _db.Proposals
            .Where(p => p.Submission.CycleId == cycleId &&
                        (p.Status == ProposalStatus.Submitted || p.Status == ProposalStatus.UnderReview) &&
                        (p.ProposalMatch == null || p.ProposalMatch.Decision == "Returned"))
            .CountAsync();

        var totalLines = lines.Count;
        var confirmedLines = lines.Count(l => l.EntryStatus == "Confirmed");

        return new EntryProgressDto
        {
            CycleId = cycleId,
            CycleName = cycle.Name,
            TotalLines = totalLines,
            ConfirmedLines = confirmedLines,
            UnconfirmedLines = totalLines - confirmedLines,
            OpenProposals = openProposals,
            TotalVendors = vendorGroups.Count,
            ConfirmedVendors = confirmedVendors
        };
    }

    public async Task<List<VendorQueueDto>> GetVendorQueueAsync(int cycleId, string? search)
    {
        await EnsureCycleExistsAsync(cycleId);

        var query = _db.CostLines
            .Where(l => l.CycleId == cycleId)
            .Select(l => new
            {
                l.VendorService.Vendor.Id,
                l.VendorService.Vendor.VendorName,
                l.VendorService.Vendor.Country,
                l.VendorService.Vendor.Status,
                l.EntryStatus,
                l.CostInKes
            });

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(x => x.VendorName.ToLower().Contains(term) || x.Country.ToLower().Contains(term));
        }

        var rows = await query.ToListAsync();

        return rows
            .GroupBy(r => new { r.Id, r.VendorName, r.Country, r.Status })
            .Select(g => new VendorQueueDto
            {
                VendorId = g.Key.Id,
                VendorName = g.Key.VendorName,
                Country = g.Key.Country,
                Status = g.Key.Status,
                TotalLines = g.Count(),
                ConfirmedLines = g.Count(x => x.EntryStatus == "Confirmed"),
                TotalKes = g.Sum(x => x.CostInKes)
            })
            .OrderBy(v => v.ConfirmedLines == v.TotalLines ? 1 : 0)
            .ThenBy(v => v.VendorName)
            .ToList();
    }

    public async Task<VendorEntryDto?> GetVendorLinesAsync(int cycleId, int vendorId)
    {
        await EnsureCycleExistsAsync(cycleId);

        var vendor = await _db.Vendors.FirstOrDefaultAsync(v => v.Id == vendorId);
        if (vendor == null) return null;

        var lines = await _db.CostLines
            .Include(l => l.VendorService).ThenInclude(vs => vs.Department)
            .Include(l => l.TaxTreatment)
            .Include(l => l.Adjustments)
            .Where(l => l.CycleId == cycleId && l.VendorService.VendorId == vendorId)
            .OrderBy(l => l.VendorService.ServiceName)
            .ToListAsync();

        return new VendorEntryDto
        {
            VendorId = vendor.Id,
            VendorName = vendor.VendorName,
            Country = vendor.Country,
            Lines = lines.Select(MapCostLineDto).ToList()
        };
    }

    public async Task<List<ProposalEntryDto>> GetOpenProposalsAsync(int cycleId)
    {
        await EnsureCycleExistsAsync(cycleId);

        var proposals = await _db.Proposals
            .Include(p => p.Submission).ThenInclude(s => s.Department)
            .Include(p => p.ProposalMatch)
            .Where(p => p.Submission.CycleId == cycleId &&
                        (p.Status == ProposalStatus.Submitted || p.Status == ProposalStatus.UnderReview) &&
                        (p.ProposalMatch == null || p.ProposalMatch.Decision == "Returned"))
            .OrderBy(p => p.Priority)
            .ThenBy(p => p.Id)
            .ToListAsync();

        return proposals.Select(p => new ProposalEntryDto
        {
            Id = p.Id,
            DepartmentId = p.Submission.DepartmentId,
            DepartmentName = p.Submission.Department.Name,
            ServiceName = p.ServiceName,
            SuggestedVendor = p.SuggestedVendor,
            CostEstimate = p.CostEstimate,
            Currency = p.Currency,
            Rationale = p.Rationale,
            Benefits = p.Benefits,
            RoiEstimate = p.RoiEstimate,
            Priority = p.Priority.ToString(),
            Status = p.Status.ToString(),
            CreatedBy = p.CreatedBy
        }).ToList();
    }

    public async Task<CostLineEntryDto> ConfirmLineAsync(int cycleId, int lineId, ConfirmLineDto dto, string userId)
    {
        await EnsureCycleExistsAsync(cycleId);

        var line = await _db.CostLines
            .Include(l => l.VendorService).ThenInclude(vs => vs.Vendor)
            .Include(l => l.VendorService).ThenInclude(vs => vs.Department)
            .Include(l => l.TaxTreatment)
            .Include(l => l.Adjustments)
            .FirstOrDefaultAsync(l => l.Id == lineId && l.CycleId == cycleId)
            ?? throw new KeyNotFoundException($"Cost line {lineId} not found in cycle {cycleId}.");

        var fxRate = await ResolveFxRateAsync(line.Currency);
        var taxRate = line.TaxTreatment?.Rate ?? 0m;

        decimal computedBase;
        if (line.ComputedBaseNative.HasValue)
        {
            computedBase = line.ComputedBaseNative.Value;
        }
        else if (line.PricingBasis == PricingBasis.CPI && line.PriorYearBaseNative.HasValue)
        {
            var cpiPct = line.CpiPct ?? 0m;
            computedBase = Math.Round(line.PriorYearBaseNative.Value * (1m + (cpiPct / 100m)), 2);
        }
        else
        {
            // Fixed and Contracted lines never apply CPI
            computedBase = line.PriorYearBaseNative ?? line.BaseCost;
        }

        line.ComputedBaseNative = computedBase;
        decimal finalBase = computedBase;

        if (dto.CustomBaseNative.HasValue)
        {
            if (line.IsProtected)
                throw new InvalidOperationException("This cost line has a locked/protected price and cannot be overridden with a custom amount.");

            if (string.IsNullOrWhiteSpace(dto.Justification))
                throw new InvalidOperationException("A written justification is required when entering a custom price.");

            finalBase = Math.Round(dto.CustomBaseNative.Value, 2);
            line.IsCustom = true;
            line.BaseCost = finalBase;
        }
        else
        {
            line.IsCustom = false;
            line.BaseCost = computedBase;
        }

        line.FxRate = fxRate;
        line.TaxAmount = Math.Round(finalBase * taxRate, 2);
        line.TotalCostInclTax = finalBase + line.TaxAmount;
        line.CostInKes = Math.Round(line.TotalCostInclTax * fxRate, 2);

        if (!string.IsNullOrWhiteSpace(dto.EvidenceUrl))
            line.EvidenceUrl = dto.EvidenceUrl.Trim();

        line.EntryStatus = "Confirmed";
        // Note: Do NOT reset FinanceStatus on confirmation alone.

        if (dto.CustomBaseNative.HasValue)
        {
            _db.CostLineAdjustments.Add(new CostLineAdjustment
            {
                CostLineId = line.Id,
                ComputedBaseNative = computedBase,
                CustomBaseNative = finalBase,
                FinalCostInKes = line.CostInKes,
                Justification = dto.Justification!.Trim(),
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            });
        }

        _db.AuditLogs.Add(new AuditLog
        {
            CycleId = cycleId,
            EntityType = "CostLine",
            EntityId = line.Id.ToString(),
            Action = line.IsCustom ? "ConfirmCustomLine" : "ConfirmLine",
            NewValue = $"Base={finalBase} {line.Currency}, KES={line.CostInKes}, IsCustom={line.IsCustom}",
            UserId = userId,
            UserName = userId,
            Timestamp = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        return MapCostLineDto(line);
    }

    public async Task<ProposalMatchResultDto> ResolveProposalAsync(int cycleId, int proposalId, ResolveProposalDto dto, string userId)
    {
        await EnsureCycleExistsAsync(cycleId);

        var proposal = await _db.Proposals
            .Include(p => p.Submission).ThenInclude(s => s.Department)
            .Include(p => p.ProposalMatch)
            .FirstOrDefaultAsync(p => p.Id == proposalId && p.Submission.CycleId == cycleId)
            ?? throw new KeyNotFoundException($"Proposal {proposalId} not found in cycle {cycleId}.");

        if (proposal.Status != ProposalStatus.Submitted && proposal.Status != ProposalStatus.UnderReview)
            throw new InvalidOperationException("Only Submitted or UnderReview proposals can be resolved.");

        if (proposal.ProposalMatch != null && proposal.ProposalMatch.Decision != "Returned")
            throw new InvalidOperationException("Proposal has already been matched.");

        var decision = dto.Decision?.Trim() ?? string.Empty;
        var validDecisions = new[] { "Merged", "NewService", "NewVendor", "Returned" };
        if (!validDecisions.Contains(decision))
            throw new InvalidOperationException($"Invalid decision '{decision}'. Allowed: Merged, NewService, NewVendor, Returned.");

        await using var tx = await _db.Database.BeginTransactionAsync();

        int? targetServiceId = null;
        int? createdCostLineId = null;

        if (decision == "Returned")
        {
            if (string.IsNullOrWhiteSpace(dto.ReturnedReason))
                throw new InvalidOperationException("A return reason is required when returning a proposal.");

            proposal.Status = ProposalStatus.Draft;
            proposal.ReturnedReason = dto.ReturnedReason.Trim();
            proposal.ReturnedBy = userId;
            proposal.ReturnedAt = DateTime.UtcNow;
        }
        else
        {
            var fxRate = await ResolveFxRateAsync(proposal.Currency);

            if (decision == "Merged")
            {
                if (!dto.TargetVendorServiceId.HasValue)
                    throw new InvalidOperationException("TargetVendorServiceId is required for Merged decision.");

                var existingService = await _db.VendorServices.FirstOrDefaultAsync(vs => vs.Id == dto.TargetVendorServiceId.Value)
                    ?? throw new KeyNotFoundException($"VendorService {dto.TargetVendorServiceId.Value} not found.");
                targetServiceId = existingService.Id;
            }
            else if (decision == "NewService")
            {
                int vendorId;
                if (dto.TargetVendorId.HasValue)
                {
                    vendorId = dto.TargetVendorId.Value;
                }
                else if (dto.TargetVendorServiceId.HasValue)
                {
                    var refSvc = await _db.VendorServices.FirstOrDefaultAsync(vs => vs.Id == dto.TargetVendorServiceId.Value)
                        ?? throw new KeyNotFoundException($"VendorService {dto.TargetVendorServiceId.Value} not found.");
                    vendorId = refSvc.VendorId;
                }
                else
                {
                    throw new InvalidOperationException("TargetVendorId is required for NewService decision.");
                }

                var newSvc = new Models.VendorService
                {
                    VendorId = vendorId,
                    ServiceName = string.IsNullOrWhiteSpace(dto.NewServiceName) ? proposal.ServiceName : dto.NewServiceName.Trim(),
                    ShortDescription = proposal.Rationale,
                    DepartmentId = proposal.Submission.DepartmentId,
                    Status = "Active"
                };
                _db.VendorServices.Add(newSvc);
                await _db.SaveChangesAsync();
                targetServiceId = newSvc.Id;
            }
            else if (decision == "NewVendor")
            {
                if (string.IsNullOrWhiteSpace(dto.NewVendorName))
                    throw new InvalidOperationException("NewVendorName is required for NewVendor decision.");

                var newVendor = new Vendor
                {
                    VendorName = dto.NewVendorName.Trim(),
                    Country = string.IsNullOrWhiteSpace(dto.NewVendorCountry) ? "KE" : dto.NewVendorCountry.Trim(),
                    Status = "PendingApproval",
                    CreatedAt = DateTime.UtcNow
                };
                _db.Vendors.Add(newVendor);
                await _db.SaveChangesAsync();

                var newSvc = new Models.VendorService
                {
                    VendorId = newVendor.Id,
                    ServiceName = string.IsNullOrWhiteSpace(dto.NewServiceName) ? proposal.ServiceName : dto.NewServiceName.Trim(),
                    ShortDescription = proposal.Rationale,
                    DepartmentId = proposal.Submission.DepartmentId,
                    Status = "Active"
                };
                _db.VendorServices.Add(newSvc);
                await _db.SaveChangesAsync();
                targetServiceId = newSvc.Id;
            }

            var newLine = new CostLine
            {
                CycleId = cycleId,
                VendorServiceId = targetServiceId!.Value,
                PricingBasis = PricingBasis.Fixed,
                BaseCost = proposal.CostEstimate,
                ComputedBaseNative = proposal.CostEstimate,
                TaxAmount = 0m,
                TotalCostInclTax = proposal.CostEstimate,
                Currency = proposal.Currency,
                FxRate = fxRate,
                CostInKes = Math.Round(proposal.CostEstimate * fxRate, 2),
                EntryStatus = "Unconfirmed",
                IsAddition = true,
                SourceProposalId = proposal.Id,
                FinanceStatus = FinanceValidationStatus.Pending
            };
            _db.CostLines.Add(newLine);
            await _db.SaveChangesAsync();
            createdCostLineId = newLine.Id;

            proposal.Status = ProposalStatus.Approved;
        }

        if (proposal.ProposalMatch != null)
        {
            proposal.ProposalMatch.Decision = decision;
            proposal.ProposalMatch.TargetVendorServiceId = targetServiceId;
            proposal.ProposalMatch.CreatedCostLineId = createdCostLineId;
            proposal.ProposalMatch.Note = dto.Note?.Trim() ?? dto.ReturnedReason?.Trim();
            proposal.ProposalMatch.DecidedBy = userId;
            proposal.ProposalMatch.DecidedAt = DateTime.UtcNow;
        }
        else
        {
            _db.ProposalMatches.Add(new ProposalMatch
            {
                ProposalId = proposal.Id,
                Decision = decision,
                TargetVendorServiceId = targetServiceId,
                CreatedCostLineId = createdCostLineId,
                Note = dto.Note?.Trim() ?? dto.ReturnedReason?.Trim(),
                DecidedBy = userId,
                DecidedAt = DateTime.UtcNow
            });
        }

        _db.AuditLogs.Add(new AuditLog
        {
            CycleId = cycleId,
            EntityType = "Proposal",
            EntityId = proposal.Id.ToString(),
            Action = $"ResolveProposal:{decision}",
            NewValue = $"TargetServiceId={targetServiceId}, CreatedCostLineId={createdCostLineId}",
            UserId = userId,
            UserName = userId,
            Timestamp = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return new ProposalMatchResultDto
        {
            ProposalId = proposal.Id,
            Decision = decision,
            TargetVendorServiceId = targetServiceId,
            CreatedCostLineId = createdCostLineId,
            DecidedBy = userId,
            DecidedAt = DateTime.UtcNow
        };
    }

    public async Task<EntryCompletionCheckDto> GetCompletionCheckAsync(int cycleId)
    {
        await EnsureCycleExistsAsync(cycleId);

        var unconfirmedCount = await _db.CostLines
            .CountAsync(l => l.CycleId == cycleId && l.EntryStatus != "Confirmed");

        var unmatchedProposalsCount = await _db.Proposals
            .CountAsync(p => p.Submission.CycleId == cycleId &&
                             (p.Status == ProposalStatus.Submitted || p.Status == ProposalStatus.UnderReview) &&
                             (p.ProposalMatch == null || p.ProposalMatch.Decision == "Returned"));

        var customMissingJustificationCount = await _db.CostLines
            .CountAsync(l => l.CycleId == cycleId &&
                             l.IsCustom &&
                             !l.Adjustments.Any(a => !string.IsNullOrWhiteSpace(a.Justification)));

        var reasons = new List<string>();
        if (unconfirmedCount > 0)
            reasons.Add($"{unconfirmedCount} cost line(s) are still Unconfirmed.");
        if (unmatchedProposalsCount > 0)
            reasons.Add($"{unmatchedProposalsCount} submitted proposal(s) have not been matched or returned.");
        if (customMissingJustificationCount > 0)
            reasons.Add($"{customMissingJustificationCount} custom-priced line(s) are missing a written justification.");

        return new EntryCompletionCheckDto
        {
            CycleId = cycleId,
            IsReadyToClose = reasons.Count == 0,
            UnconfirmedLinesCount = unconfirmedCount,
            UnmatchedProposalsCount = unmatchedProposalsCount,
            CustomLinesMissingJustificationCount = customMissingJustificationCount,
            BlockingReasons = reasons
        };
    }

    private static CostLineEntryDto MapCostLineDto(CostLine l)
    {
        var computed = l.ComputedBaseNative
            ?? (l.PricingBasis == PricingBasis.CPI && l.PriorYearBaseNative.HasValue
                ? Math.Round(l.PriorYearBaseNative.Value * (1m + ((l.CpiPct ?? 0m) / 100m)), 2)
                : l.BaseCost);

        return new CostLineEntryDto
        {
            Id = l.Id,
            VendorServiceId = l.VendorServiceId,
            VendorName = l.VendorService?.Vendor?.VendorName ?? string.Empty,
            ServiceName = l.VendorService?.ServiceName ?? string.Empty,
            DepartmentName = l.VendorService?.Department?.Name ?? "Unassigned",
            PricingBasis = l.PricingBasis.ToString(),
            CpiPct = l.CpiPct,
            PriorYearBaseNative = l.PriorYearBaseNative,
            ComputedBaseNative = computed,
            BaseCost = l.BaseCost,
            IsCustom = l.IsCustom,
            IsAddition = l.IsAddition,
            IsProtected = l.IsProtected,
            Currency = l.Currency,
            FxRate = l.FxRate,
            TaxTreatmentId = l.TaxTreatmentId,
            TaxTreatmentCode = l.TaxTreatment?.TreatmentCode,
            TaxRate = l.TaxTreatment?.Rate ?? 0m,
            TaxAmount = l.TaxAmount,
            TotalCostInclTax = l.TotalCostInclTax,
            CostInKes = l.CostInKes,
            EntryStatus = l.EntryStatus,
            FinanceStatus = l.FinanceStatus.ToString(),
            EvidenceUrl = l.EvidenceUrl,
            LastAdjustmentJustification = l.Adjustments?
                .OrderByDescending(a => a.CreatedAt)
                .FirstOrDefault()?.Justification
        };
    }
}
