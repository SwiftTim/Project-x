namespace NCBABudget.API.Models;

// ─────────────────────────────────────────────
//  Enums
// ─────────────────────────────────────────────

/// <summary>Lifecycle status of a Budget Cycle.</summary>
public enum BudgetCycleStatus
{
    /// <summary>Cycle created but not yet published to stakeholders.</summary>
    Draft = 0,
    /// <summary>Cycle is active and stages are running.</summary>
    Active = 1,
    /// <summary>All stages completed; awaiting Board approval.</summary>
    PendingApproval = 2,
    /// <summary>Board has approved the budget.</summary>
    Approved = 3,
    /// <summary>Cycle has been archived.</summary>
    Archived = 4
}

/// <summary>Status of a CycleStage gate.</summary>
public enum StageStatus
{
    /// <summary>Stage has not been opened yet.</summary>
    Pending = 0,
    /// <summary>Stage is open and accepting input.</summary>
    Open = 1,
    /// <summary>Stage has been closed; snapshot taken.</summary>
    Closed = 2,
    /// <summary>Stage was skipped (admin decision).</summary>
    Skipped = 3
}

/// <summary>Finance validation outcome for a CostLine.</summary>
public enum FinanceValidationStatus
{
    /// <summary>Awaiting finance review.</summary>
    Pending = 0,
    /// <summary>Finance has validated the line.</summary>
    Validated = 1,
    /// <summary>A query has been raised against this line.</summary>
    PendingQuery = 2,
    /// <summary>Finance has waived detailed review (small-value sampling).</summary>
    Waived = 3,
    /// <summary>Line has been rejected by finance.</summary>
    Rejected = 4
}

/// <summary>Status of a RoleAppointment.</summary>
public enum AppointmentStatus
{
    /// <summary>Appointment proposed but not yet accepted.</summary>
    Proposed = 0,
    /// <summary>User has confirmed acceptance of the role.</summary>
    Confirmed = 1,
    /// <summary>Appointment has expired or been revoked.</summary>
    Revoked = 2
}

/// <summary>MoSCoW priority for a new-service Proposal.</summary>
public enum ProposalPriority
{
    /// <summary>Must have — mandatory for operations or compliance.</summary>
    Must = 1,
    /// <summary>Should have — high value but not critical.</summary>
    Should = 2,
    /// <summary>Could have — desirable if budget allows.</summary>
    Could = 3
}

/// <summary>Lifecycle status of a Proposal.</summary>
public enum ProposalStatus
{
    Draft = 0,
    Submitted = 1,
    UnderReview = 2,
    Approved = 3,
    Rejected = 4,
    Deferred = 5
}

/// <summary>Pricing basis used to calculate a CostLine.</summary>
public enum PricingBasis
{
    /// <summary>Cost escalates by a CPI percentage from baseline.</summary>
    CPI = 0,
    /// <summary>Fixed negotiated price independent of CPI.</summary>
    Fixed = 1,
    /// <summary>Rate set by an existing contracted agreement.</summary>
    Contracted = 2
}

/// <summary>Status of a budget challenge Appeal.</summary>
public enum AppealStatus
{
    Pending = 0,
    UnderReview = 1,
    Accepted = 2,
    Rejected = 3
}

/// <summary>Status of a ChallengeScenario.</summary>
public enum ScenarioStatus
{
    Draft = 0,
    /// <summary>Issued to department heads for response.</summary>
    Issued = 1,
    /// <summary>All departments have responded.</summary>
    Closed = 2,
    /// <summary>Scenario was superseded by a revised run.</summary>
    Superseded = 3
}

/// <summary>Status of a TaxQuery.</summary>
public enum TaxQueryStatus
{
    Open = 0,
    InProgress = 1,
    Resolved = 2,
    Escalated = 3
}

/// <summary>Department submission lifecycle status.</summary>
public enum SubmissionStatus
{
    NotStarted = 0,
    InProgress = 1,
    Submitted = 2,
    /// <summary>Dept head has attested to the accuracy of the submission.</summary>
    Attested = 3
}

/// <summary>Roles that can be appointed within a cycle.</summary>
public enum CycleRole
{
    BudgetController = 0,
    BudgetPreparer = 1,
    DepartmentDelegate = 2,
    FinanceReviewer = 3,
    TaxSpecialist = 4,
    ReadOnly = 5
}
