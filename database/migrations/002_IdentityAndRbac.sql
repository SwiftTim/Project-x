-- Migration 002: User Identity, Role-Based Access Control & Department Delegation

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ApplicationUsers')
BEGIN
    CREATE TABLE ApplicationUsers (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        EntraObjectId NVARCHAR(100) NOT NULL,
        Email NVARCHAR(200) NOT NULL,
        DisplayName NVARCHAR(150) NOT NULL,
        JobTitle NVARCHAR(150) NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
    );
    CREATE UNIQUE INDEX IX_ApplicationUsers_Email ON ApplicationUsers(Email);
    CREATE UNIQUE INDEX IX_ApplicationUsers_EntraObjectId ON ApplicationUsers(EntraObjectId);
END;

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UserRoleAssignments')
BEGIN
    CREATE TABLE UserRoleAssignments (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        Role NVARCHAR(50) NOT NULL,
        DepartmentId INT NULL,
        CycleId INT NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        AssignedBy NVARCHAR(150) NOT NULL,
        AssignedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        RevokedBy NVARCHAR(150) NULL,
        RevokedAt DATETIME2 NULL,
        Notes NVARCHAR(500) NULL,
        CONSTRAINT FK_UserRoleAssignments_Users FOREIGN KEY (UserId) REFERENCES ApplicationUsers(Id) ON DELETE CASCADE,
        CONSTRAINT FK_UserRoleAssignments_Departments FOREIGN KEY (DepartmentId) REFERENCES Departments(Id) ON DELETE SET NULL,
        CONSTRAINT FK_UserRoleAssignments_Cycles FOREIGN KEY (CycleId) REFERENCES BudgetCycles(Id) ON DELETE SET NULL
    );
    CREATE INDEX IX_UserRoleAssignments_Lookup ON UserRoleAssignments(UserId, Role, DepartmentId, IsActive);
END;
