using Microsoft.EntityFrameworkCore;
using NCBABudget.API.Data;
using NCBABudget.API.DTOs;
using NCBABudget.API.Models;
using VendorServiceEntity = NCBABudget.API.Models.VendorService;

namespace NCBABudget.API.Services;

public class VendorService : IVendorService
{
    private readonly ApplicationDbContext _db;

    public VendorService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PaginatedResult<VendorDto>> GetVendorsAsync(int page, int pageSize, string? country, string? status, string? search)
    {
        var query = _db.Vendors.Include(v => v.Services).AsQueryable();

        if (!string.IsNullOrEmpty(country))
            query = query.Where(v => v.Country == country);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(v => v.Status == status);

        if (!string.IsNullOrEmpty(search))
            query = query.Where(v => v.VendorName.Contains(search) || (v.SapVendorNumber != null && v.SapVendorNumber.Contains(search)));

        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PaginatedResult<VendorDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            Items = items.Select(v => new VendorDto
            {
                Id = v.Id,
                VendorName = v.VendorName,
                SapVendorNumber = v.SapVendorNumber,
                Country = v.Country,
                Status = v.Status,
                CreatedAt = v.CreatedAt,
                ServiceCount = v.Services.Count,
                Services = v.Services.Select(s => new VendorServiceDto
                {
                    Id = s.Id,
                    VendorId = s.VendorId,
                    ServiceName = s.ServiceName,
                    ShortDescription = s.ShortDescription,
                    Category = s.Category,
                    DepartmentId = s.DepartmentId,
                    Status = s.Status
                }).ToList()
            }).ToList()
        };
    }

    public async Task<VendorDto?> GetVendorByIdAsync(int id)
    {
        var v = await _db.Vendors.Include(x => x.Services).FirstOrDefaultAsync(x => x.Id == id);
        if (v == null) return null;

        return new VendorDto
        {
            Id = v.Id,
            VendorName = v.VendorName,
            SapVendorNumber = v.SapVendorNumber,
            Country = v.Country,
            Status = v.Status,
            CreatedAt = v.CreatedAt,
            ServiceCount = v.Services.Count,
            Services = v.Services.Select(s => new VendorServiceDto
            {
                Id = s.Id,
                VendorId = s.VendorId,
                ServiceName = s.ServiceName,
                ShortDescription = s.ShortDescription,
                Category = s.Category,
                DepartmentId = s.DepartmentId,
                Status = s.Status
            }).ToList()
        };
    }

    public async Task<VendorDto> CreateVendorAsync(CreateVendorDto dto)
    {
        var vendor = new Vendor
        {
            VendorName = dto.VendorName,
            SapVendorNumber = dto.SapVendorNumber ?? "PENDING",
            Country = dto.Country,
            Status = "Active",
            CreatedAt = DateTime.UtcNow
        };

        _db.Vendors.Add(vendor);
        await _db.SaveChangesAsync();

        return (await GetVendorByIdAsync(vendor.Id))!;
    }

    public async Task<VendorDto?> UpdateVendorAsync(int id, CreateVendorDto dto)
    {
        var v = await _db.Vendors.FindAsync(id);
        if (v == null) return null;

        v.VendorName = dto.VendorName;
        v.SapVendorNumber = dto.SapVendorNumber ?? v.SapVendorNumber;
        v.Country = dto.Country;

        await _db.SaveChangesAsync();
        return (await GetVendorByIdAsync(id))!;
    }

    public async Task<IEnumerable<VendorServiceDto>> GetServicesForVendorAsync(int vendorId)
    {
        return await _db.VendorServices
            .Where(s => s.VendorId == vendorId)
            .Select(s => new VendorServiceDto
            {
                Id = s.Id,
                VendorId = s.VendorId,
                ServiceName = s.ServiceName,
                ShortDescription = s.ShortDescription,
                Category = s.Category,
                DepartmentId = s.DepartmentId,
                Status = s.Status
            }).ToListAsync();
    }

    public async Task<VendorServiceDto> CreateServiceAsync(int vendorId, CreateVendorServiceDto dto)
    {
        var svc = new VendorServiceEntity
        {
            VendorId = vendorId,
            ServiceName = dto.ServiceName,
            ShortDescription = dto.ShortDescription,
            FullDescription = dto.FullDescription ?? string.Empty,
            Category = dto.Category ?? "General IT",
            DepartmentId = dto.DepartmentId,
            Status = "Active"
        };

        _db.VendorServices.Add(svc);
        await _db.SaveChangesAsync();

        return new VendorServiceDto
        {
            Id = svc.Id,
            VendorId = svc.VendorId,
            ServiceName = svc.ServiceName,
            ShortDescription = svc.ShortDescription,
            Category = svc.Category,
            DepartmentId = svc.DepartmentId,
            Status = svc.Status
        };
    }

    public async Task<VendorServiceDto?> UpdateServiceAsync(int vendorId, int serviceId, CreateVendorServiceDto dto)
    {
        var s = await _db.VendorServices.FirstOrDefaultAsync(x => x.Id == serviceId && x.VendorId == vendorId);
        if (s == null) return null;

        s.ServiceName = dto.ServiceName;
        s.ShortDescription = dto.ShortDescription;
        s.FullDescription = dto.FullDescription ?? s.FullDescription;
        s.Category = dto.Category ?? s.Category;
        s.DepartmentId = dto.DepartmentId;

        await _db.SaveChangesAsync();

        return new VendorServiceDto
        {
            Id = s.Id,
            VendorId = s.VendorId,
            ServiceName = s.ServiceName,
            ShortDescription = s.ShortDescription,
            Category = s.Category,
            DepartmentId = s.DepartmentId,
            Status = s.Status
        };
    }
}

public class CostLineService : ICostLineService
{
    private readonly ApplicationDbContext _db;

    public CostLineService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PaginatedResult<CostLineDto>> GetCostLinesAsync(int cycleId, int page, int pageSize, int? deptId, int? vendorId, string? financeStatus, string? currency)
    {
        var query = _db.CostLines
            .Include(l => l.VendorService).ThenInclude(s => s.Vendor)
            .Include(l => l.VendorService).ThenInclude(s => s.Department)
            .Include(l => l.TaxTreatment)
            .Where(l => l.CycleId == cycleId)
            .AsQueryable();

        if (deptId.HasValue)
            query = query.Where(l => l.VendorService.DepartmentId == deptId.Value);

        if (vendorId.HasValue)
            query = query.Where(l => l.VendorService.VendorId == vendorId.Value);

        if (!string.IsNullOrEmpty(currency))
            query = query.Where(l => l.Currency == currency);

        if (!string.IsNullOrEmpty(financeStatus) && Enum.TryParse<FinanceValidationStatus>(financeStatus, true, out var status))
            query = query.Where(l => l.FinanceStatus == status);

        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PaginatedResult<CostLineDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            Items = items.Select(l => new CostLineDto
            {
                Id = l.Id,
                CycleId = l.CycleId,
                VendorServiceId = l.VendorServiceId,
                ServiceName = l.VendorService.ServiceName,
                VendorName = l.VendorService.Vendor.VendorName,
                SapVendorNumber = l.VendorService.Vendor.SapVendorNumber,
                DepartmentName = l.VendorService.Department?.Name ?? "Unassigned",
                PricingBasis = l.PricingBasis.ToString(),
                CpiPct = l.CpiPct,
                BaseCost = l.BaseCost,
                TaxTreatmentId = l.TaxTreatmentId,
                TaxTreatmentCode = l.TaxTreatment?.TreatmentCode,
                TaxAmount = l.TaxAmount,
                TotalCostInclTax = l.TotalCostInclTax,
                Currency = l.Currency,
                FxRate = l.FxRate,
                CostInKes = l.CostInKes,
                FinanceStatus = l.FinanceStatus.ToString(),
                EvidenceUrl = l.EvidenceUrl
            }).ToList()
        };
    }

    public async Task<CostLineDto?> UpdateCostLineAsync(int cycleId, int id, UpdateCostLineDto dto, string userId)
    {
        var l = await _db.CostLines
            .Include(x => x.VendorService).ThenInclude(s => s.Vendor)
            .Include(x => x.VendorService).ThenInclude(s => s.Department)
            .Include(x => x.TaxTreatment)
            .FirstOrDefaultAsync(x => x.Id == id && x.CycleId == cycleId);

        if (l == null) return null;

        if (Enum.TryParse<PricingBasis>(dto.PricingBasis, true, out var pb))
            l.PricingBasis = pb;

        l.CpiPct = dto.CpiPct;
        l.BaseCost = dto.BaseCost;
        l.TaxTreatmentId = dto.TaxTreatmentId;

        // Calculate tax
        if (l.TaxTreatmentId.HasValue)
        {
            var taxRule = await _db.TaxTreatments.FindAsync(l.TaxTreatmentId.Value);
            if (taxRule != null)
            {
                l.TaxAmount = l.BaseCost * (taxRule.Rate / 100m);
            }
        }

        l.TotalCostInclTax = l.BaseCost + l.TaxAmount;
        if (!string.IsNullOrEmpty(dto.Currency)) l.Currency = dto.Currency;
        if (dto.FxRate > 0) l.FxRate = dto.FxRate;

        l.CostInKes = l.TotalCostInclTax * l.FxRate;
        l.FinanceStatus = FinanceValidationStatus.Pending; // Reset validation on modification

        await _db.SaveChangesAsync();

        return new CostLineDto
        {
            Id = l.Id,
            CycleId = l.CycleId,
            VendorServiceId = l.VendorServiceId,
            ServiceName = l.VendorService.ServiceName,
            VendorName = l.VendorService.Vendor.VendorName,
            SapVendorNumber = l.VendorService.Vendor.SapVendorNumber,
            DepartmentName = l.VendorService.Department?.Name ?? "Unassigned",
            PricingBasis = l.PricingBasis.ToString(),
            CpiPct = l.CpiPct,
            BaseCost = l.BaseCost,
            TaxTreatmentId = l.TaxTreatmentId,
            TaxTreatmentCode = l.TaxTreatment?.TreatmentCode,
            TaxAmount = l.TaxAmount,
            TotalCostInclTax = l.TotalCostInclTax,
            Currency = l.Currency,
            FxRate = l.FxRate,
            CostInKes = l.CostInKes,
            FinanceStatus = l.FinanceStatus.ToString(),
            EvidenceUrl = l.EvidenceUrl
        };
    }

    public async Task<bool> AttachEvidenceAsync(int cycleId, int id, string evidenceUrl, string userId)
    {
        var line = await _db.CostLines.FirstOrDefaultAsync(l => l.Id == id && l.CycleId == cycleId);
        if (line == null) return false;

        line.EvidenceUrl = evidenceUrl;
        await _db.SaveChangesAsync();
        return true;
    }

    public Task<byte[]> ExportToExcelAsync(int cycleId)
    {
        // Placeholder returning empty byte array
        return Task.FromResult(Array.Empty<byte>());
    }
}
