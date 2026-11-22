namespace NCBABudget.API.DTOs;

/// <summary>A department budget proposal returned from the API.</summary>
public class ProposalDto
{
    public int Id { get; set; }
    public int SubmissionId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string? SuggestedVendor { get; set; }
    public decimal CostEstimate { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Rationale { get; set; } = string.Empty;
    public string? Benefits { get; set; }
    public string? RoiEstimate { get; set; }
    public string? ArchitecturePlacement { get; set; }
    public string? RiskOfNotProceeding { get; set; }
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
}

/// <summary>Payload for creating a new proposal.</summary>
public class CreateProposalDto
{
    public string ServiceName { get; set; } = string.Empty;
    public string? SuggestedVendor { get; set; }
    public decimal CostEstimate { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Rationale { get; set; } = string.Empty;
    public string? Benefits { get; set; }
    public string? RoiEstimate { get; set; }
    public string? ArchitecturePlacement { get; set; }
    public string? RiskOfNotProceeding { get; set; }
    public string Priority { get; set; } = "Should";
}

/// <summary>Department submission summary.</summary>
public class DepartmentSubmissionDto
{
    public int Id { get; set; }
    public int CycleId { get; set; }
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? SubmittedBy { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public DateTime? AttestedAt { get; set; }
    public List<ProposalDto> Proposals { get; set; } = new();
}

/// <summary>Payload for submitting a department's budget with attestation.</summary>
public class SubmitAttestationDto
{
    public string AttestationText { get; set; } = string.Empty;
    public string AttestationStatement { get => AttestationText; set => AttestationText = value; }
    public bool Confirmed { get; set; }
}

/// <summary>Payload for appointing a delegate for a department.</summary>
public class AppointDelegateDto
{
    public string UserId { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string UserName { get => DisplayName; set => DisplayName = value; }
    public string UserEmail { get; set; } = string.Empty;
}

/// <summary>Department list item.</summary>
public class DepartmentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? HeadUserId { get; set; }
}
