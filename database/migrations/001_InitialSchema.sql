-- ============================================================
-- NCBA Budget Platform – Initial Schema
-- Migration: 001_InitialSchema
-- Target: SQL Server 2019+
-- ============================================================

SET NOCOUNT ON;
GO

-- ──────────────────────────────────────────────
-- SECTION 1: REFERENCE / LOOKUP TABLES
-- ──────────────────────────────────────────────

-- Departments
CREATE TABLE Departments (
    Id          INT IDENTITY(1,1) NOT NULL,
    Name        NVARCHAR(200)     NOT NULL,
    Code        NVARCHAR(20)      NOT NULL,
    HeadUserId  NVARCHAR(100)     NULL,       -- Azure AD object ID
    CONSTRAINT PK_Departments PRIMARY KEY (Id),
    CONSTRAINT UQ_Departments_Code UNIQUE (Code)
);
CREATE INDEX IX_Departments_HeadUserId ON Departments (HeadUserId);
GO

-- TaxTreatments
CREATE TABLE TaxTreatments (
    Id              INT IDENTITY(1,1) NOT NULL,
    Country         NVARCHAR(100)     NOT NULL,
    TreatmentCode   NVARCHAR(50)      NOT NULL,
    Description     NVARCHAR(500)     NOT NULL,
    Rate            DECIMAL(7,4)      NOT NULL,
    IsWithholding   BIT               NOT NULL DEFAULT 0,
    IsDta           BIT               NOT NULL DEFAULT 0,
    EffectiveFrom   DATE              NOT NULL,
    EffectiveTo     DATE              NULL,
    CreatedBy       NVARCHAR(100)     NOT NULL,
    ApprovedBy      NVARCHAR(100)     NULL,
    CONSTRAINT PK_TaxTreatments PRIMARY KEY (Id),
    CONSTRAINT UQ_TaxTreatments_Code UNIQUE (TreatmentCode)
);
GO

-- FxRates
CREATE TABLE FxRates (
    Id              INT IDENTITY(1,1) NOT NULL,
    FromCurrency    NCHAR(3)          NOT NULL,
    ToCurrency      NCHAR(3)          NOT NULL,
    Rate            DECIMAL(18,6)     NOT NULL,
    RateDate        DATE              NOT NULL,
    Source          NVARCHAR(200)     NULL,
    CreatedBy       NVARCHAR(100)     NOT NULL,
    CONSTRAINT PK_FxRates PRIMARY KEY (Id)
);
CREATE INDEX IX_FxRates_FromTo_Date ON FxRates (FromCurrency, ToCurrency, RateDate DESC);
GO

-- Vendors
CREATE TABLE Vendors (
    Id                INT IDENTITY(1,1) NOT NULL,
    VendorName        NVARCHAR(300)     NOT NULL,
    SapVendorNumber   NVARCHAR(50)      NULL,
    Country           NVARCHAR(100)     NOT NULL,
    Status            NVARCHAR(20)      NOT NULL DEFAULT 'Active',
    CreatedAt         DATETIME2(7)      NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Vendors PRIMARY KEY (Id),
    CONSTRAINT CHK_Vendors_Status CHECK (Status IN ('Active','Inactive','PendingApproval'))
);
GO

-- ──────────────────────────────────────────────
-- SECTION 2: BUDGET CYCLE TABLES
-- ──────────────────────────────────────────────

-- BudgetCycles
CREATE TABLE BudgetCycles (
    Id              INT IDENTITY(1,1) NOT NULL,
    Name            NVARCHAR(300)     NOT NULL,
    Year            INT               NOT NULL,
    Status          NVARCHAR(30)      NOT NULL DEFAULT 'Draft',
    StartDate       DATETIME2(7)      NOT NULL,
    EndDate         DATETIME2(7)      NOT NULL,
    BaselineYear    INT               NOT NULL,
    DefaultCpiPct   DECIMAL(7,4)      NOT NULL DEFAULT 0,
    CreatedBy       NVARCHAR(100)     NOT NULL,
    CreatedAt       DATETIME2(7)      NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_BudgetCycles PRIMARY KEY (Id),
    CONSTRAINT CHK_BudgetCycles_Status CHECK (Status IN ('Draft','Published','InProgress','Closed','Archived')),
    CONSTRAINT CHK_BudgetCycles_Year CHECK (Year BETWEEN 2000 AND 2100)
);
CREATE INDEX IX_BudgetCycles_Status ON BudgetCycles (Status);
CREATE INDEX IX_BudgetCycles_Year   ON BudgetCycles (Year);
GO

-- CycleStages
CREATE TABLE CycleStages (
    Id              INT IDENTITY(1,1) NOT NULL,
    CycleId         INT               NOT NULL,
    StageNumber     INT               NOT NULL,
    Name            NVARCHAR(200)     NOT NULL,
    Status          NVARCHAR(30)      NOT NULL DEFAULT 'Pending',
    OpenDate        DATETIME2(7)      NULL,
    CloseDate       DATETIME2(7)      NULL,
    OwnerId         NVARCHAR(100)     NULL,
    CONSTRAINT PK_CycleStages PRIMARY KEY (Id),
    CONSTRAINT FK_CycleStages_BudgetCycles FOREIGN KEY (CycleId) REFERENCES BudgetCycles (Id) ON DELETE CASCADE,
    CONSTRAINT CHK_CycleStages_StageNumber CHECK (StageNumber BETWEEN 0 AND 8),
    CONSTRAINT CHK_CycleStages_Status CHECK (Status IN ('Pending','Open','Closed','Skipped')),
    CONSTRAINT UQ_CycleStages_CycleStage UNIQUE (CycleId, StageNumber)
);
CREATE INDEX IX_CycleStages_CycleId ON CycleStages (CycleId);
CREATE INDEX IX_CycleStages_Status  ON CycleStages (Status);
GO

-- CycleSnapshots
CREATE TABLE CycleSnapshots (
    Id              INT IDENTITY(1,1) NOT NULL,
    CycleId         INT               NOT NULL,
    StageNumber     INT               NOT NULL,
    SnapshotData    NVARCHAR(MAX)     NOT NULL,   -- JSON blob
    CreatedAt       DATETIME2(7)      NOT NULL DEFAULT SYSUTCDATETIME(),
    CreatedBy       NVARCHAR(100)     NOT NULL,
    CONSTRAINT PK_CycleSnapshots PRIMARY KEY (Id),
    CONSTRAINT FK_CycleSnapshots_BudgetCycles FOREIGN KEY (CycleId) REFERENCES BudgetCycles (Id) ON DELETE CASCADE
);
CREATE INDEX IX_CycleSnapshots_CycleId ON CycleSnapshots (CycleId);
GO

-- ──────────────────────────────────────────────
-- SECTION 3: VENDOR & SERVICE TABLES
-- ──────────────────────────────────────────────

-- VendorServices
CREATE TABLE VendorServices (
    Id                      INT IDENTITY(1,1) NOT NULL,
    VendorId                INT               NOT NULL,
    ServiceName             NVARCHAR(300)     NOT NULL,
    ShortDescription        NVARCHAR(500)     NULL,
    FullDescription         NVARCHAR(MAX)     NULL,
    ArchitecturePlacement   NVARCHAR(200)     NULL,
    Status                  NVARCHAR(30)      NOT NULL DEFAULT 'Active',
    OwnerId                 NVARCHAR(100)     NULL,
    DepartmentId            INT               NULL,
    RenewalDate             DATETIME2(7)      NULL,
    CONSTRAINT PK_VendorServices PRIMARY KEY (Id),
    CONSTRAINT FK_VendorServices_Vendors     FOREIGN KEY (VendorId)     REFERENCES Vendors (Id),
    CONSTRAINT FK_VendorServices_Departments FOREIGN KEY (DepartmentId) REFERENCES Departments (Id),
    CONSTRAINT CHK_VendorServices_Status CHECK (Status IN ('Active','Inactive','PendingReview'))
);
CREATE INDEX IX_VendorServices_VendorId     ON VendorServices (VendorId);
CREATE INDEX IX_VendorServices_DepartmentId ON VendorServices (DepartmentId);
GO

-- ──────────────────────────────────────────────
-- SECTION 4: COST LINES
-- ──────────────────────────────────────────────

CREATE TABLE CostLines (
    Id                      INT IDENTITY(1,1) NOT NULL,
    CycleId                 INT               NOT NULL,
    VendorServiceId         INT               NOT NULL,
    PricingBasis            NVARCHAR(20)      NOT NULL DEFAULT 'Fixed',
    CpiPct                  DECIMAL(7,4)      NULL,
    BaseCost                DECIMAL(18,4)     NOT NULL,
    TaxTreatmentId          INT               NULL,
    TaxAmount               DECIMAL(18,4)     NOT NULL DEFAULT 0,
    TotalCostInclTax        DECIMAL(18,4)     NOT NULL,
    Currency                NCHAR(3)          NOT NULL DEFAULT 'KES',
    FxRate                  DECIMAL(18,6)     NOT NULL DEFAULT 1,
    CostInKes               DECIMAL(18,4)     NOT NULL,
    IsProtected             BIT               NOT NULL DEFAULT 0,   -- contractual/regulatory
    IsAddition              BIT               NOT NULL DEFAULT 0,   -- new this cycle
    FinanceStatus           NVARCHAR(30)      NOT NULL DEFAULT 'Pending',
    FinanceValidatedBy      NVARCHAR(100)     NULL,
    FinanceValidatedAt      DATETIME2(7)      NULL,
    EvidenceUrl             NVARCHAR(2000)    NULL,
    CONSTRAINT PK_CostLines PRIMARY KEY (Id),
    CONSTRAINT FK_CostLines_BudgetCycles   FOREIGN KEY (CycleId)         REFERENCES BudgetCycles (Id),
    CONSTRAINT FK_CostLines_VendorServices FOREIGN KEY (VendorServiceId) REFERENCES VendorServices (Id),
    CONSTRAINT FK_CostLines_TaxTreatments  FOREIGN KEY (TaxTreatmentId)  REFERENCES TaxTreatments (Id),
    CONSTRAINT CHK_CostLines_PricingBasis  CHECK (PricingBasis IN ('CPI','Fixed','Contracted')),
    CONSTRAINT CHK_CostLines_FinanceStatus CHECK (FinanceStatus IN ('Pending','UnderReview','PendingQuery','Validated','Waived','Rejected'))
);
CREATE INDEX IX_CostLines_CycleId         ON CostLines (CycleId);
CREATE INDEX IX_CostLines_FinanceStatus    ON CostLines (FinanceStatus);
CREATE INDEX IX_CostLines_VendorServiceId  ON CostLines (VendorServiceId);
GO

-- ──────────────────────────────────────────────
-- SECTION 5: DEPARTMENT SUBMISSIONS & PROPOSALS
-- ──────────────────────────────────────────────

CREATE TABLE DepartmentSubmissions (
    Id              INT IDENTITY(1,1) NOT NULL,
    CycleId         INT               NOT NULL,
    DepartmentId    INT               NOT NULL,
    Status          NVARCHAR(30)      NOT NULL DEFAULT 'Draft',
    SubmittedBy     NVARCHAR(100)     NULL,
    SubmittedAt     DATETIME2(7)      NULL,
    AttestedAt      DATETIME2(7)      NULL,
    CONSTRAINT PK_DepartmentSubmissions PRIMARY KEY (Id),
    CONSTRAINT FK_DeptSubmissions_BudgetCycles  FOREIGN KEY (CycleId)      REFERENCES BudgetCycles (Id),
    CONSTRAINT FK_DeptSubmissions_Departments   FOREIGN KEY (DepartmentId) REFERENCES Departments (Id),
    CONSTRAINT CHK_DeptSubmissions_Status CHECK (Status IN ('Draft','Submitted','Attested','Rejected','Approved')),
    CONSTRAINT UQ_DeptSubmissions_CycleDept UNIQUE (CycleId, DepartmentId)
);
CREATE INDEX IX_DepartmentSubmissions_CycleId ON DepartmentSubmissions (CycleId);
CREATE INDEX IX_DepartmentSubmissions_Status  ON DepartmentSubmissions (Status);
GO

CREATE TABLE Proposals (
    Id                      INT IDENTITY(1,1) NOT NULL,
    SubmissionId            INT               NOT NULL,
    ServiceName             NVARCHAR(300)     NOT NULL,
    SuggestedVendor         NVARCHAR(300)     NULL,
    CostEstimate            DECIMAL(18,4)     NOT NULL,
    Currency                NCHAR(3)          NOT NULL DEFAULT 'KES',
    Rationale               NVARCHAR(MAX)     NULL,
    Benefits                NVARCHAR(MAX)     NULL,
    RoiEstimate             DECIMAL(18,4)     NULL,
    ArchitecturePlacement   NVARCHAR(200)     NULL,
    RiskOfNotProceeding     NVARCHAR(MAX)     NULL,
    Priority                NVARCHAR(10)      NOT NULL DEFAULT 'Could',
    Status                  NVARCHAR(30)      NOT NULL DEFAULT 'Pending',
    CreatedBy               NVARCHAR(100)     NOT NULL,
    CONSTRAINT PK_Proposals PRIMARY KEY (Id),
    CONSTRAINT FK_Proposals_DeptSubmissions FOREIGN KEY (SubmissionId) REFERENCES DepartmentSubmissions (Id) ON DELETE CASCADE,
    CONSTRAINT CHK_Proposals_Priority CHECK (Priority IN ('Must','Should','Could')),
    CONSTRAINT CHK_Proposals_Status   CHECK (Status IN ('Pending','UnderReview','Approved','Rejected','Deferred'))
);
CREATE INDEX IX_Proposals_SubmissionId ON Proposals (SubmissionId);
GO

-- ──────────────────────────────────────────────
-- SECTION 6: CHALLENGE SCENARIOS
-- ──────────────────────────────────────────────

CREATE TABLE ChallengeScenarios (
    Id                  INT IDENTITY(1,1) NOT NULL,
    CycleId             INT               NOT NULL,
    TargetAmount        DECIMAL(18,4)     NOT NULL,
    AllocationMethod    NVARCHAR(100)     NOT NULL DEFAULT 'WeightedMetrics',
    Status              NVARCHAR(30)      NOT NULL DEFAULT 'Draft',
    CreatedBy           NVARCHAR(100)     NOT NULL,
    CreatedAt           DATETIME2(7)      NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_ChallengeScenarios PRIMARY KEY (Id),
    CONSTRAINT FK_ChallengeScenarios_BudgetCycles FOREIGN KEY (CycleId) REFERENCES BudgetCycles (Id),
    CONSTRAINT CHK_ChallengeScenarios_Status CHECK (Status IN ('Draft','Issued','Closed','Superseded'))
);
CREATE INDEX IX_ChallengeScenarios_CycleId ON ChallengeScenarios (CycleId);
CREATE INDEX IX_ChallengeScenarios_Status  ON ChallengeScenarios (Status);
GO

CREATE TABLE ScenarioLines (
    Id              INT IDENTITY(1,1) NOT NULL,
    ScenarioId      INT               NOT NULL,
    CostLineId      INT               NOT NULL,
    SuggestedCut    DECIMAL(18,4)     NOT NULL DEFAULT 0,
    Rationale       NVARCHAR(1000)    NULL,
    IsProtected     BIT               NOT NULL DEFAULT 0,
    CONSTRAINT PK_ScenarioLines PRIMARY KEY (Id),
    CONSTRAINT FK_ScenarioLines_ChallengeScenarios FOREIGN KEY (ScenarioId) REFERENCES ChallengeScenarios (Id) ON DELETE CASCADE,
    CONSTRAINT FK_ScenarioLines_CostLines          FOREIGN KEY (CostLineId) REFERENCES CostLines (Id)
);
CREATE INDEX IX_ScenarioLines_ScenarioId ON ScenarioLines (ScenarioId);
CREATE INDEX IX_ScenarioLines_CostLineId ON ScenarioLines (CostLineId);
GO

CREATE TABLE DeptChallengeResponses (
    Id              INT IDENTITY(1,1) NOT NULL,
    ScenarioId      INT               NOT NULL,
    DepartmentId    INT               NOT NULL,
    ResponseStatus  NVARCHAR(30)      NOT NULL DEFAULT 'Pending',
    RespondedBy     NVARCHAR(100)     NULL,
    RespondedAt     DATETIME2(7)      NULL,
    CONSTRAINT PK_DeptChallengeResponses PRIMARY KEY (Id),
    CONSTRAINT FK_DeptChallengeResp_Scenarios   FOREIGN KEY (ScenarioId)   REFERENCES ChallengeScenarios (Id),
    CONSTRAINT FK_DeptChallengeResp_Departments FOREIGN KEY (DepartmentId) REFERENCES Departments (Id),
    CONSTRAINT CHK_DeptChallengeResponses_Status CHECK (ResponseStatus IN ('Pending','Accepted','Contested','PartialAccept')),
    CONSTRAINT UQ_DeptChallengeResp_ScenarDept UNIQUE (ScenarioId, DepartmentId)
);
CREATE INDEX IX_DeptChallengeResponses_ScenarioId ON DeptChallengeResponses (ScenarioId);
GO

-- ──────────────────────────────────────────────
-- SECTION 7: APPEALS
-- ──────────────────────────────────────────────

CREATE TABLE Appeals (
    Id              INT IDENTITY(1,1) NOT NULL,
    ScenarioId      INT               NOT NULL,
    DepartmentId    INT               NOT NULL,
    Reason          NVARCHAR(MAX)     NOT NULL,
    Evidence        NVARCHAR(2000)    NULL,     -- URL/reference
    Status          NVARCHAR(20)      NOT NULL DEFAULT 'Submitted',
    DecidedBy       NVARCHAR(100)     NULL,
    DecidedAt       DATETIME2(7)      NULL,
    DecisionNotes   NVARCHAR(MAX)     NULL,
    CONSTRAINT PK_Appeals PRIMARY KEY (Id),
    CONSTRAINT FK_Appeals_ChallengeScenarios FOREIGN KEY (ScenarioId)   REFERENCES ChallengeScenarios (Id),
    CONSTRAINT FK_Appeals_Departments        FOREIGN KEY (DepartmentId) REFERENCES Departments (Id),
    CONSTRAINT CHK_Appeals_Status CHECK (Status IN ('Submitted','UnderReview','Accepted','Rejected','PartiallyAccepted'))
);
CREATE INDEX IX_Appeals_ScenarioId   ON Appeals (ScenarioId);
CREATE INDEX IX_Appeals_DepartmentId ON Appeals (DepartmentId);
CREATE INDEX IX_Appeals_Status       ON Appeals (Status);
GO

-- ──────────────────────────────────────────────
-- SECTION 8: ROLE APPOINTMENTS
-- ──────────────────────────────────────────────

CREATE TABLE RoleAppointments (
    Id              INT IDENTITY(1,1) NOT NULL,
    CycleId         INT               NOT NULL,
    UserId          NVARCHAR(100)     NOT NULL,
    Role            NVARCHAR(50)      NOT NULL,
    Scope           NVARCHAR(200)     NULL,       -- e.g. department code
    StartDate       DATETIME2(7)      NOT NULL,
    EndDate         DATETIME2(7)      NULL,
    Status          NVARCHAR(20)      NOT NULL DEFAULT 'Active',
    AppointedBy     NVARCHAR(100)     NOT NULL,
    ConfirmedAt     DATETIME2(7)      NULL,
    CONSTRAINT PK_RoleAppointments PRIMARY KEY (Id),
    CONSTRAINT FK_RoleAppointments_BudgetCycles FOREIGN KEY (CycleId) REFERENCES BudgetCycles (Id),
    CONSTRAINT CHK_RoleAppointments_Role   CHECK (Role IN ('BudgetManager','DepartmentHead','FinanceAnalyst','TaxSpecialist','ChallengeCommittee','Viewer')),
    CONSTRAINT CHK_RoleAppointments_Status CHECK (Status IN ('Active','Revoked','Expired'))
);
CREATE INDEX IX_RoleAppointments_CycleId ON RoleAppointments (CycleId);
CREATE INDEX IX_RoleAppointments_UserId  ON RoleAppointments (UserId);
CREATE INDEX IX_RoleAppointments_Role    ON RoleAppointments (Role);
GO

-- ──────────────────────────────────────────────
-- SECTION 9: FINANCE VALIDATIONS & TAX QUERIES
-- ──────────────────────────────────────────────

CREATE TABLE FinanceValidations (
    Id                  INT IDENTITY(1,1) NOT NULL,
    CostLineId          INT               NOT NULL,
    ValidatedBy         NVARCHAR(100)     NOT NULL,
    ValidationStatus    NVARCHAR(30)      NOT NULL DEFAULT 'Pending',
    Notes               NVARCHAR(2000)    NULL,
    ValidatedAt         DATETIME2(7)      NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_FinanceValidations PRIMARY KEY (Id),
    CONSTRAINT FK_FinanceValidations_CostLines FOREIGN KEY (CostLineId) REFERENCES CostLines (Id),
    CONSTRAINT CHK_FinanceValidations_Status CHECK (ValidationStatus IN ('Pending','Validated','Waived','Rejected','Sampled'))
);
CREATE INDEX IX_FinanceValidations_CostLineId ON FinanceValidations (CostLineId);
CREATE INDEX IX_FinanceValidations_Status     ON FinanceValidations (ValidationStatus);
GO

CREATE TABLE TaxQueries (
    Id              INT IDENTITY(1,1) NOT NULL,
    CostLineId      INT               NOT NULL,
    RaisedBy        NVARCHAR(100)     NOT NULL,
    RaisedAt        DATETIME2(7)      NOT NULL DEFAULT SYSUTCDATETIME(),
    AssignedTo      NVARCHAR(100)     NULL,
    Status          NVARCHAR(30)      NOT NULL DEFAULT 'Open',
    Resolution      NVARCHAR(MAX)     NULL,
    ResolvedAt      DATETIME2(7)      NULL,
    CONSTRAINT PK_TaxQueries PRIMARY KEY (Id),
    CONSTRAINT FK_TaxQueries_CostLines FOREIGN KEY (CostLineId) REFERENCES CostLines (Id),
    CONSTRAINT CHK_TaxQueries_Status CHECK (Status IN ('Open','InProgress','Resolved','Closed','Escalated'))
);
CREATE INDEX IX_TaxQueries_CostLineId ON TaxQueries (CostLineId);
CREATE INDEX IX_TaxQueries_Status     ON TaxQueries (Status);
GO

-- ──────────────────────────────────────────────
-- SECTION 10: AUDIT LOG
-- ──────────────────────────────────────────────

CREATE TABLE AuditLog (
    Id          BIGINT IDENTITY(1,1) NOT NULL,
    EntityType  NVARCHAR(100)        NOT NULL,
    EntityId    NVARCHAR(50)         NOT NULL,
    Action      NVARCHAR(50)         NOT NULL,
    OldValue    NVARCHAR(MAX)        NULL,   -- JSON
    NewValue    NVARCHAR(MAX)        NULL,   -- JSON
    UserId      NVARCHAR(100)        NOT NULL,
    Timestamp   DATETIME2(7)         NOT NULL DEFAULT SYSUTCDATETIME(),
    IpAddress   NVARCHAR(45)         NULL,
    CONSTRAINT PK_AuditLog PRIMARY KEY (Id)
);
CREATE INDEX IX_AuditLog_EntityType_EntityId ON AuditLog (EntityType, EntityId);
CREATE INDEX IX_AuditLog_UserId              ON AuditLog (UserId);
CREATE INDEX IX_AuditLog_Timestamp           ON AuditLog (Timestamp DESC);
GO

PRINT 'Migration 001_InitialSchema completed successfully.';
GO
