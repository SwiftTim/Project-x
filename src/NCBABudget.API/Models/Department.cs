using System.ComponentModel.DataAnnotations.Schema;

namespace NCBABudget.API.Models;

/// <summary>An NCBA business department participating in budget planning.</summary>
public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? HeadUserId { get; set; }

    // Navigation
    public ICollection<VendorService> VendorServices { get; set; } = new List<VendorService>();
    public ICollection<DepartmentSubmission> Submissions { get; set; } = new List<DepartmentSubmission>();
    public ICollection<DeptChallengeResponse> ChallengeResponses { get; set; } = new List<DeptChallengeResponse>();
    public ICollection<Appeal> Appeals { get; set; } = new List<Appeal>();
}

/// <summary>A department's formal budget submission for a cycle.</summary>
public class DepartmentSubmission
{
    public int Id { get; set; }
    public int CycleId { get; set; }
    public int DepartmentId { get; set; }
    public SubmissionStatus Status { get; set; } = SubmissionStatus.NotStarted;
    public string? SubmittedBy { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public DateTime? AttestedAt { get; set; }

    // Navigation
    public BudgetCycle Cycle { get; set; } = null!;
    public Department Department { get; set; } = null!;
    public ICollection<Proposal> Proposals { get; set; } = new List<Proposal>();
}

/// <summary>A new-service or new-spend proposal submitted by a department.</summary>
public class Proposal
{
    public int Id { get; set; }
    public int SubmissionId { get; set; }
    [NotMapped]
    public int DepartmentSubmissionId { get => SubmissionId; set => SubmissionId = value; }
    public string ServiceName { get; set; } = string.Empty;
    public string? SuggestedVendor { get; set; }
    public decimal CostEstimate { get; set; }
    public string Currency { get; set; } = "KES";
    public string? Rationale { get; set; }
    public string? Benefits { get; set; }
    public string? RoiEstimate { get; set; }
    public string? ArchitecturePlacement { get; set; }
    public string? RiskOfNotProceeding { get; set; }
    public ProposalPriority Priority { get; set; } = ProposalPriority.Could;
    public ProposalStatus Status { get; set; } = ProposalStatus.Draft;
    public string CreatedBy { get; set; } = string.Empty;
    public string? ReturnedReason { get; set; }
    public string? ReturnedBy { get; set; }
    public DateTime? ReturnedAt { get; set; }

    // Navigation
    public DepartmentSubmission Submission { get; set; } = null!;
    [NotMapped]
    public DepartmentSubmission DepartmentSubmission { get => Submission; set => Submission = value; }
    public ProposalMatch? ProposalMatch { get; set; }
}
