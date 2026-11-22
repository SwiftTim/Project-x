namespace NCBABudget.API.Models;

/// <summary>Lifecycle status of a Budget Cycle.</summary>
public enum BudgetCycleStatus
{
    Draft = 0,
    Active = 1,
    Open = 1,
    Published = 1,
    PendingApproval = 2,
    InValidation = 2,
    InReview = 2,
    Approved = 3,
    Archived = 4,
    Closed = 4
}

/// <summary>Status of a CycleStage gate.</summary>
public enum StageStatus
{
    Pending = 0,
    Open = 1,
    Closed = 2,
    Skipped = 3
}

/// <summary>Finance validation outcome for a CostLine.</summary>
public enum FinanceValidationStatus
{
    Pending = 0,
    Validated = 1,
    PendingQuery = 2,
    Queried = 2,
    Waived = 3,
    Rejected = 4
}

/// <summary>Status of a RoleAppointment.</summary>
public enum AppointmentStatus
{
    Proposed = 0,
    Pending = 0,
    Confirmed = 1,
    Active = 1,
    Revoked = 2,
    Expired = 2
}

/// <summary>MoSCoW priority for a new-service Proposal.</summary>
public enum ProposalPriority
{
    Must = 1,
    Should = 2,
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
    CPI = 0,
    Fixed = 1,
    Contracted = 2
}

/// <summary>Status of a budget challenge Appeal.</summary>
public enum AppealStatus
{
    Pending = 0,
    UnderReview = 1,
    Accepted = 2,
    Approved = 2,
    Rejected = 3,
    PartlyAccepted = 4
}

/// <summary>Status of a ChallengeScenario.</summary>
public enum ScenarioStatus
{
    Draft = 0,
    Published = 1,
    Issued = 1,
    Responded = 2,
    Closed = 2,
    Final = 3,
    Superseded = 4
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
    Draft = 1,
    InProgress = 1,
    Submitted = 2,
    Attested = 3,
    Returned = 4,
    Locked = 5
}

/// <summary>Roles that can be appointed within a cycle.</summary>
public enum CycleRole
{
    CycleAdministrator = 0,
    BudgetController = 0,
    CommercialPreparer = 1,
    BudgetPreparer = 1,
    FinanceResource = 2,
    FinanceReviewer = 2,
    DepartmentDelegate = 3,
    Delegate = 3,
    TaxRuleSteward = 4,
    TaxSpecialist = 4,
    DepartmentHead = 5,
    GroupDirector = 6,
    FinanceDirector = 7,
    BusinessPerformance = 8,
    Auditor = 9,
    ReadOnly = 10
}
