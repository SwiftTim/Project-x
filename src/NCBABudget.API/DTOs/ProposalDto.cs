namespace NCBABudget.API.DTOs;

/// <summary>A department budget proposal returned from the API.</summary>
public class ProposalDto
{
    /// <summary>Unique identifier.</summary>
    public int Id { get; set; }

    /// <summary>Parent submission ID.</summary>
    public int SubmissionId { get; set; }

    /// <summary>Service name being proposed.</summary>
    public string ServiceName { get; set; } = string.Empty;

    /// <summary>Suggested vendor name.</summary>
    public string? SuggestedVendor { get; set; }

    /// <summary>Estimated cost.</summary>
    public decimal CostEstimate { get; set; }

    /// <summary>Currency of the cost estimate.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Rationale for the proposal.</summary>
    public string Rationale { get; set; } = string.Empty;

    /// <summary>Expected benefits.</summary>
    public string? Benefits { get; set; }

    /// <summary>Estimated return on investment.</summary>
    public decimal? RoiEstimate { get; set; }

    /// <summary>Architecture tier / placement.</summary>
    public string? ArchitecturePlacement { get; set; }

    /// <summary>Risk description if the proposal is not approved.</summary>
    public string? RiskOfNotProceeding { get; set; }

    /// <summary>Priority: Must, Should, or Could.</summary>
    public string Priority { get; set; } = string.Empty;

    /// <summary>Proposal status.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Azure AD object ID of the creator.</summary>
    public string CreatedBy { get; set; } = string.Empty;
}

/// <summary>Payload for creating a new proposal.</summary>
public class CreateProposalDto
{
    /// <summary>Service name being proposed.</summary>
    public string ServiceName { get; set; } = string.Empty;

    /// <summary>Suggested vendor name.</summary>
    public string? SuggestedVendor { get; set; }

    /// <summary>Estimated cost.</summary>
    public decimal CostEstimate { get; set; }

    /// <summary>Currency of the cost estimate.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Rationale for the proposal.</summary>
    public string Rationale { get; set; } = string.Empty;

    /// <summary>Expected benefits.</summary>
    public string? Benefits { get; set; }

    /// <summary>Estimated return on investment.</summary>
    public decimal? RoiEstimate { get; set; }

    /// <summary>Architecture tier / placement.</summary>
    public string? ArchitecturePlacement { get; set; }

    /// <summary>Risk description if not approved.</summary>
    public string? RiskOfNotProceeding { get; set; }

    /// <summary>Priority: Must, Should, or Could.</summary>
    public string Priority { get; set; } = "Should";
}

/// <summary>Department submission summary.</summary>
public class DepartmentSubmissionDto
{
    /// <summary>Submission ID.</summary>
    public int Id { get; set; }

    /// <summary>Cycle ID.</summary>
    public int CycleId { get; set; }

    /// <summary>Department ID.</summary>
    public int DepartmentId { get; set; }

    /// <summary>Department name.</summary>
    public string DepartmentName { get; set; } = string.Empty;

    /// <summary>Submission status.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Azure AD object ID of submitter.</summary>
    public string? SubmittedBy { get; set; }

    /// <summary>UTC time of submission.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>UTC time of attestation.</summary>
    public DateTime? AttestedAt { get; set; }

    /// <summary>Proposals under this submission.</summary>
    public List<ProposalDto> Proposals { get; set; } = new();
}

/// <summary>Payload for submitting a department's budget with attestation.</summary>
public class SubmitAttestationDto
{
    /// <summary>Attestation statement confirmed by the dept head.</summary>
    public string AttestationText { get; set; } = string.Empty;

    /// <summary>Whether the head has checked the attestation box.</summary>
    public bool Confirmed { get; set; }
}

/// <summary>Payload for appointing a delegate for a department.</summary>
public class AppointDelegateDto
{
    /// <summary>Azure AD object ID of the delegate user.</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>Display name (for audit purposes).</summary>
    public string DisplayName { get; set; } = string.Empty;
}

/// <summary>Department list item.</summary>
public class DepartmentDto
{
    /// <summary>Department ID.</summary>
    public int Id { get; set; }

    /// <summary>Department name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Short code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Azure AD object ID of the department head.</summary>
    public string? HeadUserId { get; set; }
}
