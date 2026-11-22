using System.Text;
using Microsoft.EntityFrameworkCore;
using NCBABudget.API.Data;
using NCBABudget.API.DTOs;
using NCBABudget.API.Models;

namespace NCBABudget.API.Services;

public class DepartmentService : IDepartmentService
{
    private readonly ApplicationDbContext _db;

    public DepartmentService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<DepartmentDto>> GetDepartmentsAsync()
    {
        return await _db.Departments
            .Select(d => new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name,
                Code = d.Code,
                HeadUserId = d.HeadUserId
            }).ToListAsync();
    }

    public async Task<DepartmentSubmissionDto?> GetSubmissionAsync(int cycleId, int deptId)
    {
        var sub = await _db.DepartmentSubmissions
            .Include(s => s.Department)
            .Include(s => s.Proposals)
            .FirstOrDefaultAsync(s => s.CycleId == cycleId && s.DepartmentId == deptId);

        if (sub == null)
        {
            var dept = await _db.Departments.FindAsync(deptId);
            if (dept == null) return null;

            return new DepartmentSubmissionDto
            {
                Id = 0,
                CycleId = cycleId,
                DepartmentId = deptId,
                DepartmentName = dept.Name,
                Status = "Draft",
                Proposals = new List<ProposalDto>()
            };
        }

        return new DepartmentSubmissionDto
        {
            Id = sub.Id,
            CycleId = sub.CycleId,
            DepartmentId = sub.DepartmentId,
            DepartmentName = sub.Department.Name,
            Status = sub.Status.ToString(),
            SubmittedBy = sub.SubmittedBy,
            SubmittedAt = sub.SubmittedAt,
            AttestedAt = sub.AttestedAt,
            Proposals = sub.Proposals.Select(p => new ProposalDto
            {
                Id = p.Id,
                ServiceName = p.ServiceName,
                SuggestedVendor = p.SuggestedVendor,
                CostEstimate = p.CostEstimate,
                Currency = p.Currency,
                Rationale = p.Rationale ?? string.Empty,
                Benefits = p.Benefits,
                RoiEstimate = p.RoiEstimate,
                ArchitecturePlacement = p.ArchitecturePlacement,
                RiskOfNotProceeding = p.RiskOfNotProceeding,
                Priority = p.Priority.ToString(),
                Status = p.Status.ToString()
            }).ToList()
        };
    }

    public async Task<ProposalDto> CreateProposalAsync(int cycleId, int deptId, CreateProposalDto dto, string userId)
    {
        var submission = await _db.DepartmentSubmissions
            .FirstOrDefaultAsync(s => s.CycleId == cycleId && s.DepartmentId == deptId);

        if (submission == null)
        {
            submission = new DepartmentSubmission
            {
                CycleId = cycleId,
                DepartmentId = deptId,
                Status = SubmissionStatus.Draft
            };
            _db.DepartmentSubmissions.Add(submission);
            await _db.SaveChangesAsync();
        }

        var priority = Enum.TryParse<ProposalPriority>(dto.Priority, true, out var p) ? p : ProposalPriority.Should;

        var proposal = new Proposal
        {
            DepartmentSubmissionId = submission.Id,
            ServiceName = dto.ServiceName,
            SuggestedVendor = dto.SuggestedVendor ?? string.Empty,
            CostEstimate = dto.CostEstimate,
            Currency = dto.Currency ?? "KES",
            Rationale = dto.Rationale,
            Benefits = dto.Benefits,
            RoiEstimate = dto.RoiEstimate ?? string.Empty,
            ArchitecturePlacement = dto.ArchitecturePlacement ?? string.Empty,
            RiskOfNotProceeding = dto.RiskOfNotProceeding ?? string.Empty,
            Priority = priority,
            Status = ProposalStatus.Draft,
            CreatedBy = userId
        };

        _db.Proposals.Add(proposal);
        await _db.SaveChangesAsync();

        return new ProposalDto
        {
            Id = proposal.Id,
            ServiceName = proposal.ServiceName,
            SuggestedVendor = proposal.SuggestedVendor,
            CostEstimate = proposal.CostEstimate,
            Currency = proposal.Currency,
            Rationale = proposal.Rationale,
            Benefits = proposal.Benefits,
            RoiEstimate = proposal.RoiEstimate,
            ArchitecturePlacement = proposal.ArchitecturePlacement,
            RiskOfNotProceeding = proposal.RiskOfNotProceeding,
            Priority = proposal.Priority.ToString(),
            Status = proposal.Status.ToString()
        };
    }

    public async Task<ProposalDto?> UpdateProposalAsync(int cycleId, int deptId, int proposalId, CreateProposalDto dto, string userId)
    {
        var prop = await _db.Proposals.FindAsync(proposalId);
        if (prop == null) return null;

        prop.ServiceName = dto.ServiceName;
        prop.SuggestedVendor = dto.SuggestedVendor ?? prop.SuggestedVendor;
        prop.CostEstimate = dto.CostEstimate;
        prop.Currency = dto.Currency ?? prop.Currency;
        prop.Rationale = dto.Rationale;
        prop.Benefits = dto.Benefits;
        prop.RoiEstimate = dto.RoiEstimate ?? prop.RoiEstimate;
        prop.ArchitecturePlacement = dto.ArchitecturePlacement ?? prop.ArchitecturePlacement;
        prop.RiskOfNotProceeding = dto.RiskOfNotProceeding ?? prop.RiskOfNotProceeding;

        if (Enum.TryParse<ProposalPriority>(dto.Priority, true, out var p))
            prop.Priority = p;

        await _db.SaveChangesAsync();

        return new ProposalDto
        {
            Id = prop.Id,
            ServiceName = prop.ServiceName,
            SuggestedVendor = prop.SuggestedVendor,
            CostEstimate = prop.CostEstimate,
            Currency = prop.Currency,
            Rationale = prop.Rationale,
            Benefits = prop.Benefits,
            RoiEstimate = prop.RoiEstimate,
            ArchitecturePlacement = prop.ArchitecturePlacement,
            RiskOfNotProceeding = prop.RiskOfNotProceeding,
            Priority = prop.Priority.ToString(),
            Status = prop.Status.ToString()
        };
    }

    public async Task<bool> SubmitDepartmentAsync(int cycleId, int deptId, string userId, string attestation)
    {
        var submission = await _db.DepartmentSubmissions.FirstOrDefaultAsync(s => s.CycleId == cycleId && s.DepartmentId == deptId);
        if (submission == null) return false;

        submission.Status = SubmissionStatus.Submitted;
        submission.SubmittedBy = userId;
        submission.SubmittedAt = DateTime.UtcNow;
        submission.AttestedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AppointDelegateAsync(int cycleId, int deptId, string userId, string userEmail, string userName, string appointedBy)
    {
        var count = await _db.RoleAppointments.CountAsync(a => a.CycleId == cycleId && a.Role == CycleRole.Delegate && a.Scope == deptId.ToString() && a.Status == AppointmentStatus.Active);
        if (count >= 2) return false; // Enforce max 2 delegates rule from Concept Paper

        var appt = new RoleAppointment
        {
            CycleId = cycleId,
            UserId = userId,
            UserEmail = userEmail,
            UserName = userName,
            Role = CycleRole.Delegate,
            Scope = deptId.ToString(),
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddMonths(3),
            Status = AppointmentStatus.Active,
            AppointedBy = appointedBy,
            ConfirmedAt = DateTime.UtcNow
        };

        _db.RoleAppointments.Add(appt);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveDelegateAsync(int cycleId, int deptId, string userId)
    {
        var appt = await _db.RoleAppointments.FirstOrDefaultAsync(a => a.CycleId == cycleId && a.UserId == userId && a.Scope == deptId.ToString());
        if (appt == null) return false;

        appt.Status = AppointmentStatus.Revoked;
        await _db.SaveChangesAsync();
        return true;
    }
}

public class AuditService : IAuditService
{
    private readonly ApplicationDbContext _db;

    public AuditService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PaginatedResult<AuditLog>> GetAuditTrailAsync(int? cycleId, string? entityType, string? entityId, int page, int pageSize)
    {
        var query = _db.AuditLogs.AsQueryable();

        if (cycleId.HasValue)
            query = query.Where(a => a.CycleId == cycleId.Value);

        if (!string.IsNullOrEmpty(entityType))
            query = query.Where(a => a.EntityType == entityType);

        if (!string.IsNullOrEmpty(entityId))
            query = query.Where(a => a.EntityId == entityId);

        var total = await query.CountAsync();
        var items = await query.OrderByDescending(a => a.Timestamp).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PaginatedResult<AuditLog>
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            Items = items
        };
    }

    public async Task<string> ExportAuditCsvAsync(int cycleId)
    {
        var logs = await _db.AuditLogs.Where(l => l.CycleId == cycleId).OrderByDescending(l => l.Timestamp).ToListAsync();
        var sb = new StringBuilder();
        sb.AppendLine("Id,Timestamp,Action,EntityType,EntityId,UserId,UserName,IpAddress");

        foreach (var l in logs)
        {
            sb.AppendLine($"{l.Id},{l.Timestamp:O},\"{l.Action}\",\"{l.EntityType}\",\"{l.EntityId}\",\"{l.UserId}\",\"{l.UserName}\",\"{l.IpAddress}\"");
        }

        return sb.ToString();
    }
}

public class NotificationService : INotificationService
{
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }

    public Task SendNotificationAsync(string recipientEmail, string subject, string message)
    {
        _logger.LogInformation("Sending email notification to {Email}: {Subject}", recipientEmail, subject);
        return Task.CompletedTask;
    }

    public Task SendTeamsWebhookAsync(string message)
    {
        _logger.LogInformation("Posting adaptive card notification to Microsoft Teams: {Message}", message);
        return Task.CompletedTask;
    }

    public Task NotifyStageChangeAsync(int cycleId, int stageNum, string stageName, string status)
    {
        _logger.LogInformation("Cycle {CycleId} Stage {StageNum} ({StageName}) is now {Status}", cycleId, stageNum, stageName, status);
        return Task.CompletedTask;
    }
}
