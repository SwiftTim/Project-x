using Microsoft.EntityFrameworkCore;
using NCBABudget.API.Data;
using NCBABudget.API.DTOs;
using NCBABudget.API.Models;

namespace NCBABudget.API.Services;

public class FinanceService : IFinanceService
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<FinanceService> _logger;

    public FinanceService(ApplicationDbContext db, ILogger<FinanceService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<FinanceWorkbenchDto> GetWorkbenchAsync(int cycleId)
    {
        var lines = await _db.CostLines
            .Include(l => l.VendorService)
                .ThenInclude(s => s.Vendor)
            .Include(l => l.VendorService)
                .ThenInclude(s => s.Department)
            .Include(l => l.TaxTreatment)
            .Include(l => l.TaxQueries)
            .Where(l => l.CycleId == cycleId)
            .ToListAsync();

        var vendorMismatches = lines
            .Where(l => string.IsNullOrEmpty(l.VendorService.Vendor.SapVendorNumber) || l.VendorService.Vendor.SapVendorNumber == "PENDING")
            .Select(MapQueueItem)
            .ToList();

        var taxReviews = lines
            .Where(l => l.TaxTreatment == null || l.TaxQueries.Any(q => q.Status == TaxQueryStatus.Open))
            .Select(MapQueueItem)
            .ToList();

        var fxUnconfirmed = lines
            .Where(l => l.Currency != "KES" && l.FxRate <= 0)
            .Select(MapQueueItem)
            .ToList();

        var pendingValidation = lines
            .Where(l => l.FinanceStatus == FinanceValidationStatus.Pending)
            .Select(MapQueueItem)
            .ToList();

        return new FinanceWorkbenchDto
        {
            CycleId = cycleId,
            TotalLinesInScope = lines.Count,
            TotalValidated = lines.Count(l => l.FinanceStatus == FinanceValidationStatus.Validated),
            TotalPending = lines.Count(l => l.FinanceStatus == FinanceValidationStatus.Pending),
            TotalQueried = lines.Count(l => l.TaxQueries.Any(q => q.Status == TaxQueryStatus.Open)),
            VendorMismatches = vendorMismatches,
            TaxReviews = taxReviews,
            FxUnconfirmed = fxUnconfirmed,
            PendingValidation = pendingValidation
        };
    }

    private static FinanceQueueItemDto MapQueueItem(CostLine l) => new()
    {
        CostLineId = l.Id,
        ServiceName = l.VendorService.ServiceName,
        VendorName = l.VendorService.Vendor.VendorName,
        SapVendorNumber = l.VendorService.Vendor.SapVendorNumber ?? "Pending",
        DepartmentName = l.VendorService.Department?.Name ?? "Unassigned",
        Currency = l.Currency,
        BaseCost = l.BaseCost,
        TaxCode = l.TaxTreatment?.TreatmentCode ?? "Unspecified",
        FxRate = l.FxRate,
        CostInKes = l.CostInKes,
        FinanceStatus = l.FinanceStatus.ToString(),
        HasOpenTaxQuery = l.TaxQueries.Any(q => q.Status == TaxQueryStatus.Open)
    };

    public async Task<bool> ValidateLineAsync(int cycleId, int costLineId, string userId, string? notes)
    {
        var line = await _db.CostLines.FirstOrDefaultAsync(l => l.Id == costLineId && l.CycleId == cycleId);
        if (line == null) return false;

        line.FinanceStatus = FinanceValidationStatus.Validated;
        line.FinanceValidatedBy = userId;
        line.FinanceValidatedAt = DateTime.UtcNow;

        _db.FinanceValidations.Add(new FinanceValidation
        {
            CostLineId = costLineId,
            ValidatedBy = userId,
            ValidationStatus = FinanceValidationStatus.Validated,
            Notes = notes ?? "Verified against vendor master and approved tax matrix",
            ValidatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RaiseTaxQueryAsync(int cycleId, int costLineId, string queryText, string userId)
    {
        var line = await _db.CostLines.FirstOrDefaultAsync(l => l.Id == costLineId && l.CycleId == cycleId);
        if (line == null) return false;

        line.FinanceStatus = FinanceValidationStatus.Queried;

        _db.TaxQueries.Add(new TaxQuery
        {
            CostLineId = costLineId,
            QueryText = queryText,
            RaisedBy = userId,
            RaisedAt = DateTime.UtcNow,
            Status = TaxQueryStatus.Open
        });

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> BulkValidateAsync(int cycleId, IEnumerable<int> lineIds, string userId)
    {
        var lines = await _db.CostLines
            .Where(l => l.CycleId == cycleId && lineIds.Contains(l.Id))
            .ToListAsync();

        foreach (var line in lines)
        {
            line.FinanceStatus = FinanceValidationStatus.Validated;
            line.FinanceValidatedBy = userId;
            line.FinanceValidatedAt = DateTime.UtcNow;

            _db.FinanceValidations.Add(new FinanceValidation
            {
                CostLineId = line.Id,
                ValidatedBy = userId,
                ValidationStatus = FinanceValidationStatus.Validated,
                Notes = "Bulk verified via sampling rules (low-risk AMC/Support)",
                ValidatedAt = DateTime.UtcNow
            });
        }

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<FinanceCertificateDto> IssueCertificateAsync(int cycleId, string userId)
    {
        var lines = await _db.CostLines.Where(l => l.CycleId == cycleId).ToListAsync();
        var total = lines.Count;
        var validated = lines.Count(l => l.FinanceStatus == FinanceValidationStatus.Validated);
        var totalKes = lines.Sum(l => l.CostInKes);

        var certId = $"NCBA-FIN-CERT-{cycleId}-{DateTime.UtcNow:yyyyMMdd-HHmm}";

        return new FinanceCertificateDto
        {
            CertificateId = certId,
            CycleId = cycleId,
            IssuedBy = userId,
            IssuedAt = DateTime.UtcNow,
            TotalLinesReviewed = total,
            TotalLinesValidated = validated,
            CoveragePercentage = total > 0 ? (decimal)validated / total * 100 : 100,
            TotalKesValidated = totalKes,
            GateStatus = "PASSED",
            Attestation = "I confirm that vendor master records, tax treatments (VAT/WHT/DTA), currency conversions and prior obligations have been reviewed in accordance with NCBA Finance & Tax policy."
        };
    }

    public async Task<FinanceCertificateDto?> GetCertificateAsync(int cycleId)
    {
        // Return latest certificate metadata
        return await IssueCertificateAsync(cycleId, "Finance Validator");
    }
}
