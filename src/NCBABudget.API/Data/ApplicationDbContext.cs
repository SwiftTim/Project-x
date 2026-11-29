using Microsoft.EntityFrameworkCore;
using NCBABudget.API.Models;

namespace NCBABudget.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<BudgetCycle> BudgetCycles => Set<BudgetCycle>();
    public DbSet<CycleStage> CycleStages => Set<CycleStage>();
    public DbSet<CycleSnapshot> CycleSnapshots => Set<CycleSnapshot>();
    public DbSet<Vendor> Vendors => Set<Vendor>();
    public DbSet<VendorService> VendorServices => Set<VendorService>();
    public DbSet<CostLine> CostLines => Set<CostLine>();
    public DbSet<TaxTreatment> TaxTreatments => Set<TaxTreatment>();
    public DbSet<FxRate> FxRates => Set<FxRate>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<DepartmentSubmission> DepartmentSubmissions => Set<DepartmentSubmission>();
    public DbSet<Proposal> Proposals => Set<Proposal>();
    public DbSet<ChallengeScenario> ChallengeScenarios => Set<ChallengeScenario>();
    public DbSet<ScenarioLine> ScenarioLines => Set<ScenarioLine>();
    public DbSet<DeptChallengeResponse> DeptChallengeResponses => Set<DeptChallengeResponse>();
    public DbSet<Appeal> Appeals => Set<Appeal>();
    public DbSet<RoleAppointment> RoleAppointments => Set<RoleAppointment>();
    public DbSet<FinanceValidation> FinanceValidations => Set<FinanceValidation>();
    public DbSet<TaxQuery> TaxQueries => Set<TaxQuery>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<ApplicationUser> ApplicationUsers => Set<ApplicationUser>();
    public DbSet<UserRoleAssignment> UserRoleAssignments => Set<UserRoleAssignment>();
    public DbSet<CostLineAdjustment> CostLineAdjustments => Set<CostLineAdjustment>();
    public DbSet<ProposalMatch> ProposalMatches => Set<ProposalMatch>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // BudgetCycle
        // BudgetCycle
modelBuilder.Entity<BudgetCycle>(b =>
{
    b.HasKey(e => e.Id);
    b.Property(e => e.Name).HasMaxLength(150).IsRequired();
    b.Property(e => e.Status).HasConversion<string>();
    b.Property(e => e.DefaultCpiPct).HasPrecision(5, 2);

    b.HasMany(e => e.Stages).WithOne(s => s.Cycle).HasForeignKey(s => s.CycleId).OnDelete(DeleteBehavior.Cascade);
    b.HasMany(e => e.Snapshots).WithOne(s => s.Cycle).HasForeignKey(s => s.CycleId).OnDelete(DeleteBehavior.Cascade);
    b.HasMany(e => e.RoleAppointments).WithOne(a => a.Cycle).HasForeignKey(a => a.CycleId).OnDelete(DeleteBehavior.Cascade);
    b.HasMany(e => e.CostLines).WithOne(c => c.Cycle).HasForeignKey(c => c.CycleId).OnDelete(DeleteBehavior.Cascade);
    b.HasMany(e => e.DepartmentSubmissions).WithOne(s => s.Cycle).HasForeignKey(s => s.CycleId).OnDelete(DeleteBehavior.Cascade);
    b.HasMany(e => e.ChallengeScenarios).WithOne(s => s.Cycle).HasForeignKey(s => s.CycleId).OnDelete(DeleteBehavior.Cascade);
});

        // CycleStage
        modelBuilder.Entity<CycleStage>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.Name).HasMaxLength(100).IsRequired();
            b.HasIndex(e => new { e.CycleId, e.StageNumber }).IsUnique();
        });

        // Vendor
        modelBuilder.Entity<Vendor>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.VendorName).HasMaxLength(200).IsRequired();
            b.Property(e => e.SapVendorNumber).HasMaxLength(50);
            b.Property(e => e.Country).HasMaxLength(100).IsRequired();
            b.HasMany(e => e.Services).WithOne(s => s.Vendor).HasForeignKey(s => s.VendorId).OnDelete(DeleteBehavior.Restrict);
        });

        // VendorService
        modelBuilder.Entity<VendorService>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.ServiceName).HasMaxLength(200).IsRequired();
            b.Property(e => e.ShortDescription).HasMaxLength(500);
            b.Property(e => e.Category).HasMaxLength(100);
            b.HasOne(e => e.Department).WithMany(d => d.VendorServices).HasForeignKey(e => e.DepartmentId).OnDelete(DeleteBehavior.SetNull);
        });

        // CostLine
        modelBuilder.Entity<CostLine>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.BaseCost).HasPrecision(18, 2);
            b.Property(e => e.PriorYearBaseNative).HasPrecision(18, 2);
            b.Property(e => e.ComputedBaseNative).HasPrecision(18, 2);
            b.Property(e => e.TaxAmount).HasPrecision(18, 2);
            b.Property(e => e.TotalCostInclTax).HasPrecision(18, 2);
            b.Property(e => e.FxRate).HasPrecision(12, 4);
            b.Property(e => e.CostInKes).HasPrecision(18, 2);
            b.Property(e => e.CpiPct).HasPrecision(5, 2);
            b.Property(e => e.Currency).HasMaxLength(10);
            b.Property(e => e.EntryStatus).HasMaxLength(20);
            b.HasOne(e => e.Cycle).WithMany(c => c.CostLines).HasForeignKey(e => e.CycleId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne(e => e.VendorService).WithMany(v => v.CostLines).HasForeignKey(e => e.VendorServiceId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(e => e.TaxTreatment).WithMany(t => t.CostLines).HasForeignKey(e => e.TaxTreatmentId).OnDelete(DeleteBehavior.SetNull);
            b.HasMany(e => e.FinanceValidations).WithOne(v => v.CostLine).HasForeignKey(v => v.CostLineId).OnDelete(DeleteBehavior.Cascade);
            b.HasMany(e => e.TaxQueries).WithOne(q => q.CostLine).HasForeignKey(q => q.CostLineId).OnDelete(DeleteBehavior.Cascade);
            b.HasMany(e => e.Adjustments).WithOne(a => a.CostLine).HasForeignKey(a => a.CostLineId).OnDelete(DeleteBehavior.Cascade);
        });

        // TaxTreatment
        modelBuilder.Entity<TaxTreatment>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.Country).HasMaxLength(100).IsRequired();
            b.Property(e => e.TreatmentCode).HasMaxLength(50).IsRequired();
            b.Property(e => e.Description).HasMaxLength(250);
            b.Property(e => e.Rate).HasPrecision(5, 2);
        });

        // FxRate
        modelBuilder.Entity<FxRate>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.FromCurrency).HasMaxLength(10).IsRequired();
            b.Property(e => e.ToCurrency).HasMaxLength(10).IsRequired();
            b.Property(e => e.Rate).HasPrecision(12, 4);
            b.Property(e => e.Source).HasMaxLength(100);
        });

        // Department
        modelBuilder.Entity<Department>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.Name).HasMaxLength(150).IsRequired();
            b.Property(e => e.Code).HasMaxLength(20).IsRequired();
            b.HasIndex(e => e.Code).IsUnique();
        });

        // DepartmentSubmission
        modelBuilder.Entity<DepartmentSubmission>(b =>
        {
            b.HasKey(e => e.Id);
            b.HasOne(e => e.Cycle).WithMany(c => c.DepartmentSubmissions).HasForeignKey(e => e.CycleId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne(e => e.Department).WithMany(d => d.Submissions).HasForeignKey(e => e.DepartmentId).OnDelete(DeleteBehavior.Restrict);
            b.HasMany(e => e.Proposals).WithOne(p => p.Submission).HasForeignKey(p => p.SubmissionId).OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(e => new { e.CycleId, e.DepartmentId }).IsUnique();
        });

        // Proposal
        modelBuilder.Entity<Proposal>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.ServiceName).HasMaxLength(200).IsRequired();
            b.Property(e => e.CostEstimate).HasPrecision(18, 2);
            b.Property(e => e.Currency).HasMaxLength(10);
            b.Property(e => e.RoiEstimate).HasMaxLength(250);
        });

        // ChallengeScenario
        modelBuilder.Entity<ChallengeScenario>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.TargetAmount).HasPrecision(18, 2);
            b.Property(e => e.AllocationMethod).HasMaxLength(100);
            b.HasOne(e => e.Cycle).WithMany(c => c.ChallengeScenarios).HasForeignKey(e => e.CycleId).OnDelete(DeleteBehavior.Cascade);
            b.HasMany(e => e.ScenarioLines).WithOne(s => s.Scenario).HasForeignKey(s => s.ScenarioId).OnDelete(DeleteBehavior.Cascade);
            b.HasMany(e => e.DeptResponses).WithOne(r => r.Scenario).HasForeignKey(r => r.ScenarioId).OnDelete(DeleteBehavior.Cascade);
            b.HasMany(e => e.Appeals).WithOne(a => a.Scenario).HasForeignKey(a => a.ScenarioId).OnDelete(DeleteBehavior.Cascade);
        });

        // ScenarioLine
        modelBuilder.Entity<ScenarioLine>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.SuggestedCut).HasPrecision(18, 2);
            b.HasOne(e => e.CostLine).WithMany(c => c.ScenarioLines).HasForeignKey(e => e.CostLineId).OnDelete(DeleteBehavior.Restrict);
        });

        // DeptChallengeResponse
        modelBuilder.Entity<DeptChallengeResponse>(b =>
        {
            b.HasKey(e => e.Id);
            b.HasOne(e => e.Scenario).WithMany(s => s.DeptResponses).HasForeignKey(e => e.ScenarioId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne(e => e.Department).WithMany(d => d.ChallengeResponses).HasForeignKey(e => e.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        });

        // Appeal
        modelBuilder.Entity<Appeal>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.Reason).IsRequired();
            b.HasOne(e => e.Scenario).WithMany(s => s.Appeals).HasForeignKey(e => e.ScenarioId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne(e => e.Department).WithMany(d => d.Appeals).HasForeignKey(e => e.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        });

        // AuditLog
        modelBuilder.Entity<AuditLog>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.EntityType).HasMaxLength(100).IsRequired();
            b.Property(e => e.Action).HasMaxLength(50).IsRequired();
            b.HasIndex(e => e.Timestamp);
            b.HasIndex(e => e.UserId);
            b.HasIndex(e => e.CycleId);
        });

        // ApplicationUser
        modelBuilder.Entity<ApplicationUser>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.EntraObjectId).HasMaxLength(100).IsRequired();
            b.Property(e => e.Email).HasMaxLength(200).IsRequired();
            b.Property(e => e.DisplayName).HasMaxLength(150).IsRequired();
            b.HasIndex(e => e.Email).IsUnique();
            b.HasIndex(e => e.EntraObjectId).IsUnique();
        });

        // UserRoleAssignment
        modelBuilder.Entity<UserRoleAssignment>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.Role).HasConversion<string>().HasMaxLength(50);
            b.HasOne(e => e.User).WithMany(u => u.RoleAssignments).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne(e => e.Department).WithMany().HasForeignKey(e => e.DepartmentId).OnDelete(DeleteBehavior.SetNull);
            b.HasOne(e => e.Cycle).WithMany().HasForeignKey(e => e.CycleId).OnDelete(DeleteBehavior.SetNull);
            b.HasIndex(e => new { e.UserId, e.Role, e.DepartmentId, e.IsActive });
        });

        // CostLineAdjustment
        modelBuilder.Entity<CostLineAdjustment>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.ComputedBaseNative).HasPrecision(18, 2);
            b.Property(e => e.CustomBaseNative).HasPrecision(18, 2);
            b.Property(e => e.FinalCostInKes).HasPrecision(18, 2);
            b.Property(e => e.Justification).HasMaxLength(1000).IsRequired();
            b.Property(e => e.CreatedBy).HasMaxLength(200).IsRequired();
        });

        // ProposalMatch
        modelBuilder.Entity<ProposalMatch>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.Decision).HasMaxLength(20).IsRequired();
            b.Property(e => e.Note).HasMaxLength(1000);
            b.Property(e => e.DecidedBy).HasMaxLength(200).IsRequired();
            b.HasIndex(e => e.ProposalId).IsUnique();
            b.HasOne(e => e.Proposal).WithOne(p => p.ProposalMatch).HasForeignKey<ProposalMatch>(e => e.ProposalId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne(e => e.TargetVendorService).WithMany().HasForeignKey(e => e.TargetVendorServiceId).OnDelete(DeleteBehavior.SetNull);
            b.HasOne(e => e.CreatedCostLine).WithMany().HasForeignKey(e => e.CreatedCostLineId).OnDelete(DeleteBehavior.SetNull);
        });
    }
}
