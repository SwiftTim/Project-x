-- 003_EntryAndProposalMatch.sql
-- Adds vendor data-entry tracking fields, CostLineAdjustments, and ProposalMatches

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('CostLines') AND name = 'EntryStatus')
    ALTER TABLE CostLines ADD EntryStatus NVARCHAR(20) NOT NULL DEFAULT 'Unconfirmed';
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('CostLines') AND name = 'PriorYearBaseNative')
    ALTER TABLE CostLines ADD PriorYearBaseNative DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('CostLines') AND name = 'ComputedBaseNative')
    ALTER TABLE CostLines ADD ComputedBaseNative DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('CostLines') AND name = 'IsCustom')
    ALTER TABLE CostLines ADD IsCustom BIT NOT NULL DEFAULT 0;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('CostLines') AND name = 'IsAddition')
    ALTER TABLE CostLines ADD IsAddition BIT NOT NULL DEFAULT 0;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('CostLines') AND name = 'IsProtected')
    ALTER TABLE CostLines ADD IsProtected BIT NOT NULL DEFAULT 0;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('CostLines') AND name = 'SourceProposalId')
    ALTER TABLE CostLines ADD SourceProposalId INT NULL;

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Proposals') AND name = 'ReturnedReason')
    ALTER TABLE Proposals ADD ReturnedReason NVARCHAR(1000) NULL;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Proposals') AND name = 'ReturnedBy')
    ALTER TABLE Proposals ADD ReturnedBy NVARCHAR(200) NULL;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Proposals') AND name = 'ReturnedAt')
    ALTER TABLE Proposals ADD ReturnedAt DATETIME2 NULL;

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CostLineAdjustments')
BEGIN
    CREATE TABLE CostLineAdjustments (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        CostLineId INT NOT NULL,
        ComputedBaseNative DECIMAL(18,2) NOT NULL,
        CustomBaseNative DECIMAL(18,2) NOT NULL,
        FinalCostInKes DECIMAL(18,2) NOT NULL,
        Justification NVARCHAR(1000) NOT NULL,
        CreatedBy NVARCHAR(200) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_CostLineAdjustments_CostLines FOREIGN KEY (CostLineId) REFERENCES CostLines(Id) ON DELETE CASCADE
    );
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ProposalMatches')
BEGIN
    CREATE TABLE ProposalMatches (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ProposalId INT NOT NULL,
        Decision NVARCHAR(20) NOT NULL, -- Merged, NewService, NewVendor, Returned
        TargetVendorServiceId INT NULL,
        CreatedCostLineId INT NULL,
        Note NVARCHAR(1000) NULL,
        DecidedBy NVARCHAR(200) NOT NULL,
        DecidedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_ProposalMatches_Proposals FOREIGN KEY (ProposalId) REFERENCES Proposals(Id) ON DELETE CASCADE,
        CONSTRAINT FK_ProposalMatches_VendorServices FOREIGN KEY (TargetVendorServiceId) REFERENCES VendorServices(Id) ON DELETE SET NULL,
        CONSTRAINT FK_ProposalMatches_CostLines FOREIGN KEY (CreatedCostLineId) REFERENCES CostLines(Id) ON DELETE SET NULL,
        CONSTRAINT UQ_ProposalMatches_Proposal UNIQUE (ProposalId)
    );
END
GO
