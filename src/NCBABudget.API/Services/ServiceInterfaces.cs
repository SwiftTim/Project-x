using NCBABudget.API.DTOs;
using NCBABudget.API.Models;

namespace NCBABudget.API.Services;

public interface ICycleService
{
    Task<IEnumerable<CycleDto>> GetAllCyclesAsync(int? year, string? status);
    Task<CycleDto?> GetCycleByIdAsync(int id);
    Task<CycleDto> CreateCycleAsync(CreateCycleDto dto, string userId);
    Task<bool> PublishCycleAsync(int id, string userId);
    Task<bool> OpenStageAsync(int cycleId, int stageNum, string userId);
    Task<bool> CloseStageAsync(int cycleId, int stageNum, string userId);
    Task<DashboardDto> GetDashboardAsync(int cycleId);
    Task<IEnumerable<CycleSnapshotDto>> GetSnapshotsAsync(int cycleId);
    Task<bool> RollForwardAsync(int sourceCycleId, CreateCycleDto newCycleDto, string userId);
}

public interface IVendorService
{
    Task<PaginatedResult<VendorDto>> GetVendorsAsync(int page, int pageSize, string? country, string? status, string? search);
    Task<VendorDto?> GetVendorByIdAsync(int id);
    Task<VendorDto> CreateVendorAsync(CreateVendorDto dto);
    Task<VendorDto?> UpdateVendorAsync(int id, CreateVendorDto dto);
    Task<IEnumerable<VendorServiceDto>> GetServicesForVendorAsync(int vendorId);
    Task<VendorServiceDto> CreateServiceAsync(int vendorId, CreateVendorServiceDto dto);
    Task<VendorServiceDto?> UpdateServiceAsync(int vendorId, int serviceId, CreateVendorServiceDto dto);
}

public interface ICostLineService
{
    Task<PaginatedResult<CostLineDto>> GetCostLinesAsync(int cycleId, int page, int pageSize, int? deptId, int? vendorId, string? financeStatus, string? currency);
    Task<CostLineDto?> UpdateCostLineAsync(int cycleId, int id, UpdateCostLineDto dto, string userId);
    Task<bool> AttachEvidenceAsync(int cycleId, int id, string evidenceUrl, string userId);
    Task<byte[]> ExportToExcelAsync(int cycleId);
}

public interface IFinanceService
{
    Task<FinanceWorkbenchDto> GetWorkbenchAsync(int cycleId);
    Task<bool> ValidateLineAsync(int cycleId, int costLineId, string userId, string? notes);
    Task<bool> RaiseTaxQueryAsync(int cycleId, int costLineId, string queryText, string userId);
    Task<bool> BulkValidateAsync(int cycleId, IEnumerable<int> lineIds, string userId);
    Task<FinanceCertificateDto> IssueCertificateAsync(int cycleId, string userId);
    Task<FinanceCertificateDto?> GetCertificateAsync(int cycleId);
}

public interface IDepartmentService
{
    Task<IEnumerable<DepartmentDto>> GetDepartmentsAsync();
    Task<DepartmentSubmissionDto?> GetSubmissionAsync(int cycleId, int deptId);
    Task<ProposalDto> CreateProposalAsync(int cycleId, int deptId, CreateProposalDto dto, string userId);
    Task<ProposalDto?> UpdateProposalAsync(int cycleId, int deptId, int proposalId, CreateProposalDto dto, string userId);
    Task<bool> SubmitDepartmentAsync(int cycleId, int deptId, string userId, string attestation);
    Task<bool> AppointDelegateAsync(int cycleId, int deptId, string userId, string userEmail, string userName, string appointedBy);
    Task<bool> RemoveDelegateAsync(int cycleId, int deptId, string userId);
}

public interface IScenarioService
{
    Task<IEnumerable<ScenarioDto>> GetScenariosAsync(int cycleId);
    Task<ScenarioDto> CreateScenarioAsync(int cycleId, CreateScenarioDto dto, string userId);
    Task<ScenarioDto?> GetScenarioByIdAsync(int cycleId, int scenarioId);
    Task<bool> PublishScenarioAsync(int cycleId, int scenarioId, string userId);
    Task<AppealDto> RaiseAppealAsync(int cycleId, int scenarioId, int deptId, CreateAppealDto dto, string userId);
    Task<bool> DecideAppealAsync(int cycleId, int scenarioId, int appealId, string decision, string notes, string userId);
    Task<IEnumerable<DeptResponseDto>> GetDeptResponsesAsync(int cycleId, int scenarioId);
}

public interface INotificationService
{
    Task SendNotificationAsync(string recipientEmail, string subject, string message);
    Task SendTeamsWebhookAsync(string message);
    Task NotifyStageChangeAsync(int cycleId, int stageNum, string stageName, string status);
}

public interface IAuditService
{
    Task<PaginatedResult<AuditLog>> GetAuditTrailAsync(int? cycleId, string? entityType, string? entityId, int page, int pageSize);
    Task<string> ExportAuditCsvAsync(int cycleId);
}
