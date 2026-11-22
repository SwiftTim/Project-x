namespace NCBABudget.API.Models;

/// <summary>An NCBA business department participating in budget planning.</summary>
public class Department
{
    /// <summary>Primary key.</summary>
    public int Id { get; set; }

    /// <summary>Full department name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Short alphanumeric code (e.g. "IT", "FIN", "OPS").</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Azure AD object ID of the department head.</summary>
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
    /// <summary>Primary key.</summary>
    public int Id { get; set; }

    /// <summary>Foreign key to BudgetCycle.</summary>
    public int CycleId { get; set; }

    /// <summary>Foreign key to Department.</summary>
    public int DepartmentId { get; set; }

    /// <summary>Lifecycle status of this submission.</summary>
    public SubmissionStatus Status { get; set; } = SubmissionStatus.NotStarted;

    /// <summary>Azure AD object ID of the user who clicked Submit.</summary>
    public string? SubmittedBy { get; set; }

    /// <summary>UTC timestamp of submission.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>UTC timestamp when the department head attested to the submission.</summary>
    public DateTime? AttestedAt { get; set; }

    // Navigation
    public BudgetCycle Cycle { get; set; } = null!;
    public Department Department { get; set; } = null!;
    public ICollection<Proposal> Proposals { get; set; } = new List<Proposal>();
}

/// <summary>A new-service or new-spend proposal submitted by a department.</summary>
public class Proposal
{
    /// <summary>Primary key.</summary>
    public int Id { get; set; }

    /// <summary>Foreign key to DepartmentSubmission.</summary>
    public int SubmissionId { get; set; }

    /// <summary>Proposed service name.</summary>
    public string ServiceName { get; set; } = string.Empty;

    /// <summary>Suggested vendor (free text).</summary>
    public string? SuggestedVendor { get; set; }

    /// <summary>Estimated annual cost.</summary>
    public decimal CostEstimate { get; set; }

    /// <summary>ISO 4217 currency code for the cost estimate.</summary>
    public string Currency { get; set; } = "KES";

    /// <summary>Business rationale for the spend.</summary>
    public string? Rationale { get; set; }

    /// <summary>Expected benefits/outcomes.</summary>
    public string? Benefits { get; set; }

    /// <summary>Estimated return on investment description.</summary>
    public string? RoiEstimate { get; set; }

    /// <summary>IT architecture tier placement.</summary>
    public string? ArchitecturePlacement { get; set; }

    /// <summary>Description of risk if proposal is not approved.</summary>
    public string? RiskOfNotProceeding { get; set; }

    /// <summary>MoSCoW priority.</summary>
    public ProposalPriority Priority { get; set; } = ProposalPriority.Could;

    /// <summary>Approval status of the proposal.</summary>
    public ProposalStatus Status { get; set; } = ProposalStatus.Draft;

    /// <summary>Azure AD object ID of the submitter.</summary>
    public string CreatedBy { get; set; } = string.Empty;

    // Navigation
    public DepartmentSubmission Submission { get; set; } = null!;
}
