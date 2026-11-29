using Microsoft.EntityFrameworkCore;
using NCBABudget.API.Models;

namespace NCBABudget.API.Data;

public static class SeedData
{
    private static async Task EnsureSchemaUpdatesAsync(ApplicationDbContext db, ILogger logger)
    {
        await db.Database.EnsureCreatedAsync();

        var sql = @"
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
END;

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ProposalMatches')
BEGIN
    CREATE TABLE ProposalMatches (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ProposalId INT NOT NULL,
        Decision NVARCHAR(20) NOT NULL,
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
END;";

        await db.Database.ExecuteSqlRawAsync(sql);
        logger.LogInformation("Verified database schema updates (002_IdentityAndRbac & 003_EntryAndProposalMatch).");
    }

    private record SeedRow(
        string SapNumber, string VendorName, string ServiceName, string MgmtLine,
        string Segment, string Owner, string Notes, string Country,
        string Cur26, decimal Base26, decimal Fcy26, decimal Kes26, decimal Fx26,
        string Cur27, decimal Base27, decimal Fcy27, decimal Kes27, decimal Fx27,
        string Classification);

    public static async Task InitializeAsync(ApplicationDbContext db, ILogger logger)
    {
        await EnsureSchemaUpdatesAsync(db, logger);

        if (await db.BudgetCycles.AnyAsync())
        {
            var existingDepts = await db.Departments.ToDictionaryAsync(d => d.Name, d => d, StringComparer.OrdinalIgnoreCase);
            var activeCycle = await db.BudgetCycles
                .OrderByDescending(c => c.Year)
                .FirstOrDefaultAsync();
            if (activeCycle != null && existingDepts.Count > 0)
            {
                await SeedIdentityAsync(db, existingDepts, activeCycle.Id);
            }
            return;
        }

        // 1. Departments (mapped from IT Segments)
        var deptNames = new[] { "Applications", "BPM", "BanqTech", "Channels", "Commercial Services", "DMO", "Data Management", "EPM", "Elma App Fees", "INVESTMENT BANK", "InfoSec", "Infrastructure", "LOOP", "Leasing", "Outsourced", "Trade Finance" };
        var depts = new Dictionary<string, Department>();
        foreach (var name in deptNames)
        {
            var code = new string(name.ToUpperInvariant().Where(char.IsLetterOrDigit).Take(16).ToArray());
            var existing = await db.Departments.FirstOrDefaultAsync(d => d.Code == code);
            if (existing != null) { depts[name] = existing; continue; }
            var dept = new Department { Name = name, Code = code, HeadUserId = "seed-owner" };
            db.Departments.Add(dept);
            depts[name] = dept;
        }

        // 2. Tax Treatments
        if (!await db.TaxTreatments.AnyAsync())
        {
            db.TaxTreatments.AddRange(
                new TaxTreatment { Country = "Kenya", TreatmentCode = "VAT-16", Description = "Kenya Standard VAT (16%)", Rate = 16.0m, EffectiveFrom = new DateTime(2025, 1, 1), CreatedBy = "seed" },
                new TaxTreatment { Country = "Kenya", TreatmentCode = "WHT-5", Description = "Kenya Professional Services Withholding (5%)", Rate = 5.0m, IsWithholding = true, EffectiveFrom = new DateTime(2025, 1, 1), CreatedBy = "seed" },
                new TaxTreatment { Country = "Kenya", TreatmentCode = "WHT-20", Description = "Kenya Maintenance / Exported Services Withholding (20%)", Rate = 20.0m, IsWithholding = true, EffectiveFrom = new DateTime(2025, 1, 1), CreatedBy = "seed" },
                new TaxTreatment { Country = "United Kingdom", TreatmentCode = "DTA-UK", Description = "UK Double Taxation Agreement", Rate = 0.0m, IsDta = true, EffectiveFrom = new DateTime(2025, 1, 1), CreatedBy = "seed" }
            );
        }

        // 3. FX Rates
        if (!await db.FxRates.AnyAsync())
        {
            db.FxRates.AddRange(
                new FxRate { FromCurrency = "USD", ToCurrency = "KES", Rate = 134.0000m, RateDate = new DateTime(2026, 10, 1), Source = "Seed-2027", CreatedBy = "seed" },
                new FxRate { FromCurrency = "EUR", ToCurrency = "KES", Rate = 149.9200m, RateDate = new DateTime(2026, 10, 1), Source = "Seed-2027", CreatedBy = "seed" },
                new FxRate { FromCurrency = "GBP", ToCurrency = "KES", Rate = 175.1400m, RateDate = new DateTime(2026, 10, 1), Source = "Seed-2027", CreatedBy = "seed" },
                new FxRate { FromCurrency = "KES", ToCurrency = "KES", Rate = 1.0000m, RateDate = new DateTime(2026, 10, 1), Source = "Seed-2027", CreatedBy = "seed" }
            );
        }

        // 4. Budget Cycles (FY2027 Active + FY2026 Baseline)
        var cycle2027 = new BudgetCycle
        {
            Name = "FY2027 OPEX Budget Cycle",
            Year = 2027,
            Status = BudgetCycleStatus.Published,
            StartDate = new DateTime(2026, 10, 1),
            EndDate = new DateTime(2026, 12, 15),
            BaselineYear = 2026,
            DefaultCpiPct = 3.0m,
            CreatedBy = "seed"
        };
        var cycle2026 = new BudgetCycle
        {
            Name = "FY2026 OPEX Budget (Approved Baseline)",
            Year = 2026,
            Status = BudgetCycleStatus.Closed,
            StartDate = new DateTime(2025, 10, 1),
            EndDate = new DateTime(2025, 12, 10),
            BaselineYear = 2025,
            DefaultCpiPct = 3.0m,
            CreatedBy = "seed"
        };
        db.BudgetCycles.AddRange(cycle2027, cycle2026);
        await db.SaveChangesAsync();

        // 5. Vendors, Services & Cost Lines
        var rows = GetSeedRows();
        var vendorLookup = new Dictionary<string, Vendor>();
        foreach (var r in rows)
        {
            var vKey = $"{r.SapNumber}||{r.VendorName}";
            if (!vendorLookup.TryGetValue(vKey, out var vendor))
            {
                vendor = new Vendor
                {
                    VendorName = r.VendorName,
                    SapVendorNumber = string.IsNullOrEmpty(r.SapNumber) || r.SapNumber == "PENDING" ? null : r.SapNumber,
                    Country = r.Country,
                    Status = "Active"
                };
                db.Vendors.Add(vendor);
                vendorLookup[vKey] = vendor;
            }

            var svc = new VendorService
            {
                Vendor = vendor,
                ServiceName = r.ServiceName.Length > 200 ? r.ServiceName[..200] : r.ServiceName,
                ShortDescription = $"{r.MgmtLine} | {r.Classification} | {r.Notes}",
                Category = r.MgmtLine,
                ArchitecturePlacement = r.Segment,
                OwnerId = r.Owner,
                Department = depts[r.Segment],
                Status = "Active"
            };
            db.VendorServices.Add(svc);

            var isNew = r.Notes.Contains("New", StringComparison.OrdinalIgnoreCase);
            var isTba = r.VendorName == "TBA" || r.SapNumber == "PENDING";
            var finStatus = isTba && r.Kes27 > 0 ? FinanceValidationStatus.Queried : (isNew ? FinanceValidationStatus.Pending : FinanceValidationStatus.Validated);
            var pricingBasis = r.Classification == "Strategic" ? PricingBasis.Fixed : (isNew ? PricingBasis.Contracted : PricingBasis.CPI);

            if (r.Kes26 > 0 || r.Base26 > 0)
            {
                db.CostLines.Add(new CostLine
                {
                    Cycle = cycle2026,
                    VendorService = svc,
                    PricingBasis = pricingBasis,
                    BaseCost = r.Base26,
                    TaxAmount = Math.Max(0m, r.Fcy26 - r.Base26),
                    TotalCostInclTax = r.Fcy26,
                    Currency = r.Cur26,
                    FxRate = r.Fx26,
                    CostInKes = r.Kes26,
                    FinanceStatus = FinanceValidationStatus.Validated
                });
            }

            db.CostLines.Add(new CostLine
            {
                Cycle = cycle2027,
                VendorService = svc,
                PricingBasis = pricingBasis,
                CpiPct = isNew ? 0m : 3.0m,
                BaseCost = r.Base27,
                TaxAmount = Math.Max(0m, r.Fcy27 - r.Base27),
                TotalCostInclTax = r.Fcy27,
                Currency = r.Cur27,
                FxRate = r.Fx27,
                CostInKes = r.Kes27,
                FinanceStatus = finStatus
            });
        }

        await db.SaveChangesAsync();
        await SeedIdentityAsync(db, depts, cycle2027.Id);
        logger.LogInformation("✅  Seeded {Count} budget service lines across FY2026 & FY2027 cycles.", rows.Count);
    }

    public static async Task SeedIdentityAsync(ApplicationDbContext db, Dictionary<string, Department> depts, int cycleId)
    {
        var appsDeptId = depts.TryGetValue("Applications", out var ad) ? ad.Id : depts.Values.First().Id;
        var infraDeptId = depts.TryGetValue("Infrastructure", out var id) ? id.Id : depts.Values.First().Id;
        var infoSecDeptId = depts.TryGetValue("InfoSec", out var isd) ? isd.Id : depts.Values.First().Id;

        async Task<ApplicationUser> EnsureUserAsync(string oid, string email, string displayName, string jobTitle)
        {
            var existing = await db.ApplicationUsers
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower() || u.EntraObjectId == oid);
            if (existing != null) return existing;

            var user = new ApplicationUser
            {
                EntraObjectId = oid,
                Email = email,
                DisplayName = displayName,
                JobTitle = jobTitle,
                IsActive = true
            };
            db.ApplicationUsers.Add(user);
            await db.SaveChangesAsync();
            return user;
        }

        async Task EnsureRoleAsync(ApplicationUser user, AppRole role, int? deptId, string assignedBy)
        {
            var hasRole = await db.UserRoleAssignments.AnyAsync(r =>
                r.UserId == user.Id &&
                r.Role == role &&
                r.DepartmentId == deptId &&
                r.IsActive);
            if (hasRole) return;

            db.UserRoleAssignments.Add(new UserRoleAssignment
            {
                UserId = user.Id,
                Role = role,
                DepartmentId = deptId,
                CycleId = cycleId,
                IsActive = true,
                AssignedBy = assignedBy
            });
            await db.SaveChangesAsync();
        }

        // Core synthetic test accounts
        var headCs = await EnsureUserAsync("oid-test-head-cs", "head.cs@ncba-test.local", "Head of Commercial Services", "Head of Commercial Services");
        var preparer1 = await EnsureUserAsync("oid-test-preparer-1", "preparer1@ncba-test.local", "Commercial Services Officer 1", "Commercial Services Officer");
        var preparer2 = await EnsureUserAsync("oid-test-preparer-2", "preparer2@ncba-test.local", "Commercial Services Officer 2", "Commercial Services Officer");
        var headApps = await EnsureUserAsync("oid-test-head-apps", "head.apps@ncba-test.local", "Applications Department Head", "Head of Applications");
        var delegateApps = await EnsureUserAsync("oid-test-delegate-apps", "delegate.apps@ncba-test.local", "Applications Representative", "Departmental Representative");
        var headInfra = await EnsureUserAsync("oid-test-head-infra", "head.infra@ncba-test.local", "Infrastructure Department Head", "Head of Infrastructure");
        var groupDir = await EnsureUserAsync("oid-test-group-dir", "group.director@ncba-test.local", "Group Director", "Group Director");
        var sysAdmin = await EnsureUserAsync("oid-test-sysadmin", "sysadmin@ncba-test.local", "System Administrator", "IT Platform Admin");

        // Additional synthetic directory candidates for delegation / capacity tests
        await EnsureUserAsync("oid-test-preparer-3", "preparer3@ncba-test.local", "Commercial Services Candidate 3", "Commercial Analyst");
        await EnsureUserAsync("oid-test-cs-candidate", "cs.candidate@ncba-test.local", "Commercial Services Candidate 4", "Commercial Analyst");
        await EnsureUserAsync("oid-test-delegate-apps-2", "delegate.apps2@ncba-test.local", "Applications Representative Candidate 2", "Solutions Architect");
        var headInfoSec = await EnsureUserAsync("oid-test-head-infosec", "head.infosec@ncba-test.local", "InfoSec Department Head", "Head of InfoSec");

        await EnsureRoleAsync(headCs, AppRole.HeadOfCommercialServices, null, "system");
        await EnsureRoleAsync(preparer1, AppRole.CommercialServicesOfficer, null, headCs.Email);
        await EnsureRoleAsync(preparer2, AppRole.CommercialServicesOfficer, null, headCs.Email);
        await EnsureRoleAsync(headApps, AppRole.DepartmentHead, appsDeptId, "system");
        await EnsureRoleAsync(delegateApps, AppRole.DepartmentalRepresentative, appsDeptId, headApps.Email);
        await EnsureRoleAsync(headInfra, AppRole.DepartmentHead, infraDeptId, "system");
        await EnsureRoleAsync(headInfoSec, AppRole.DepartmentHead, infoSecDeptId, "system");
        await EnsureRoleAsync(groupDir, AppRole.GroupDirector, null, "system");
        await EnsureRoleAsync(sysAdmin, AppRole.SystemAdministrator, null, "system");
    }

    private static List<SeedRow> GetSeedRows() => new()
    {
        new("100069", "Dimension Data Solutions Limited", "Microsoft EA YR3 Subscription -For all Group entities", "IT Expenses", "Infrastructure", "Charles Owala", "Existing with Growth", "Kenya", "USD", 3757841.0m, 3757841.0m, 496035071.0m, 132.0m, "USD", 4232305.0m, 4232305.0m, 567128870.0m, 134.0m, "BAU"),
        new("100256", "Temenos Headquarters Sa", "T24 R18/R17 - AMC", "IT Expenses", "Applications", "Kevin Njuguna", "Existing with Growth", "Geneva-Switzerland", "USD", 2467834.0m, 2976178.4m, 392855549.27m, 132.0m, "USD", 3964687.0m, 3964687.0m, 531268117.0m, 134.0m, "BAU"),
        new("100069", "Dimension Data Solutions Limited", "Microsoft EA Subscription-E5 300 users step up", "IT Expenses", "Infrastructure", "Timothy Seki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 87500.0m, 87500.0m, 11725000.0m, 134.0m, "BAU"),
        new("100069", "Dimension Data Solutions Limited-Azure Cloudcost", "Connect+ /Open Banking/ Pamoja(RIB)/ DevOps/Pezesha/CarDuka/CRM/HUB - Azure Cloud services / SQL", "IT Expenses", "Infrastructure", "Charles Owala", "Existing with Growth", "Kenya", "USD", 1486898.0m, 1486898.0m, 196270554.0m, 132.0m, "USD", 2104265.0m, 2104265.0m, 281971521.0m, 134.0m, "BAU"),
        new("100069", "Dimension Data Solutions Limited-azure/aws cloudcost", "Cloudcost (AI Usecases for BPM[20] & DMO[20]),Microsoft Fabric", "IT Expenses", "Data Management", "Patrick Kariuki/Patrick Muchoki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 1270000.0m, 1270000.0m, 170180000.0m, 134.0m, "Strategic"),
        new("100069", "Dimension Data Solutions Limited-Azure/AWS cloudcost", "Cloud Subscriptions for CAPEX Projects", "IT Expenses", "EPM", "Ngula Wambua", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 300000.0m, 300000.0m, 44976000.0m, 149.92m, "Strategic"),
        new("100257", "Copycat", "VmWare - AMC & SLA", "IT Expenses", "Infrastructure", "Charles Owala", "Existing with Growth", "Kenya", "USD", 631497.0m, 717611.0m, 94724589.0m, 131.9999m, "USD", 1729594.0m, 1729594.0m, 231765596.0m, 134.0m, "BAU"),
        new("100988", "Oracle Technology Systems Kenya", "Oracle Unlimited License Agreement (ULA) and associated Oracle Cloud Infrastructure (OCI) subscription", "IT Expenses", "Infrastructure", "Charles Owala", "Existing with Growth", "Kenya", "USD", 616452.0m, 616452.0m, 81371675.0m, 132.0m, "USD", 1334644.0m, 1548187.0m, 207457021.0m, 134.0m, "BAU"),
        new("101116", "Nasdaq Inc FBO Adenza Inc", "Calypso (Treasury Front Office) AMC & SWIFT MX Subs License 31-Jul-24-30-Jul-25", "IT Expenses", "Applications", "Kevin Njuguna", "Existing with Growth", "USA", "USD", 969804.0m, 969803.52m, 128014064.64m, 132.0m, "USD", 1163764.0m, 1349966.0m, 180895511.0m, 134.0m, "BAU"),
        new("101206", "Infobip Kenya Limited", "Bulk SMS", "Communications", "Channels", "Charles Owala", "Existing with Growth", "Kenya", "KES", 137743779.0m, 137743779.0m, 137743779.0m, 1.0m, "KES", 137743779.0m, 137743779.0m, 137743779.0m, 1.0m, "BAU"),
        new("102155", "M-Tech", "Bulk SMS", "Communications", "Channels", "Charles Owala", "Existing with Growth", "Kenya", "KES", 63754981.0m, 63754981.0m, 63754981.0m, 1.0m, "KES", 112150020.0m, 112150020.0m, 112150020.0m, 1.0m, "BAU"),
        new("100334", "Refinitiv Limited", "Reuters FXT Subscription & DealTrackerAnalyzer FMO", "Reuters/ bloomberg", "Applications", "Kevin Njuguna", "Existing with Growth", "UK", "USD", 43073.0m, 43073.0m, 95163805.0m, 2209.361m, "USD", 901344.0m, 1045559.0m, 140104851.0m, 133.9999m, "BAU"),
        new("101079", "SAP", "SAP (FICO, MM, BI) - AMC (SAP Ariba) S4HANA", "IT Expenses", "Applications", "Kevin Njuguna", "Existing with Growth", "Kenya", "EUR", 781335.0m, 781335.0m, 128920248.0m, 165.0m, "EUR", 1032000.0m, 1032000.0m, 154717440.0m, 149.92m, "BAU"),
        new("100257", "Copycat", "Redhat Enterprise Linux (RHEL) - AMC & SLA,Openshift Licenses", "IT Expenses", "Infrastructure", "Charles Owala", "Existing with Growth", "Kenya", "USD", 503293.0m, 503293.0m, 66434702.0m, 132.0001m, "USD", 983175.0m, 983175.0m, 131745504.0m, 134.0001m, "BAU"),
        new("", "Cloudera", "Master Data Platform cloud running costs", "IT Expenses", "Data Management", "Patrick Kariuki", "New", "South Africa", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 796000.0m, 923360.0m, 123730240.0m, 134.0m, "Strategic"),
        new("100367", "Craft Silicon", "Mpesa B2C", "Elma App Fees", "Elma App Fees", "Collyns Ouko", "Existing with Growth", "Kenya", "KES", 82616021.0m, 82616021.28m, 82616021.28m, 1.0m, "KES", 118513961.28m, 118513961.28m, 118513961.28m, 1.0m, "BAU"),
        new("102151", "Marathon Element Blue", "Outsourced Resources(EPM),(BPM)&(DMO)", "IT Expenses", "Outsourced", "Ngula Wambua/Patrick Muchoki", "Existing", "Kenya", "KES", 34800000.0m, 34800000.0m, 34800000.0m, 1.0m, "KES", 107636400.0m, 107636400.0m, 107636400.0m, 1.0m, "Strategic"),
        new("100069", "Dimension Data Solutions Limited", "Network Equipment Maintenance - AMC & SLA (Cisco, IBM, F5,Fortinet), Unified Communications(Expert flow, Cisco Finesse Contact Centre Solution, Phonex One), Server & Storage (Dell, IBM),SolarWinds NetFlow Traffic Analyzer (NTA) , Managed ISE- Network Access Control (NAC), NTT Support", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "USD", 770469.0m, 770469.0m, 101701924.0m, 132.0m, "USD", 836262.0m, 836262.0m, 112059108.0m, 134.0m, "BAU"),
        new("100069", "Dimension Data Solutions Limited", "Cisco DUO, Cisco ISE, AnyConnect, Umbrella and Data Centre Firewall", "IT Expenses", "Infrastructure", "Charles Owala", "Existing with Growth", "Kenya", "USD", 596233.0m, 596233.0m, 78702756.0m, 132.0m, "USD", 717043.0m, 717043.0m, 96083820.0m, 134.0001m, "BAU"),
        new("100182", "NCR", "ATM Hardware and Software - AMC", "IT Expenses", "Channels", "Charles Owala", "Existing with Growth", "Kenya", "USD", 558090.0m, 558090.0m, 73667864.0m, 132.0m, "USD", 703806.0m, 703806.0m, 94310004.0m, 134.0m, "BAU"),
        new("102871", "SG NewTech Kenya Limited", "Corporate Loan Management System (CQ) - AMC", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "KES", 107889386.0m, 107889386.0m, 107889386.0m, 1.0m, "USD", 691810.0m, 691810.0m, 92702513.0m, 134.0m, "BAU"),
        new("", "Infoflow PTY", "Master Data Management license", "IT Expenses", "Data Management", "Patrick Kariuki", "New", "South Africa", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 540000.0m, 626400.0m, 83937600.0m, 134.0m, "Strategic"),
        new("101141", "Microsoft - EA", "Microsoft Premier Support", "IT Expenses", "Infrastructure", "Charles Owala", "Existing with Growth", "Kenya", "KES", 68272960.0m, 68272960.0m, 68272960.0m, 1.0m, "KES", 84739268.0m, 84739268.0m, 84739268.0m, 1.0m, "BAU"),
        new("101079", "SAP", "Success Factors", "IT Expenses", "Applications", "Kevin Njuguna", "Existing with Growth", "Kenya", "EUR", 507252.5m, 507253.0m, 83696663.0m, 164.9998m, "EUR", 532615.0m, 532615.0m, 79849660.0m, 149.92m, "BAU"),
        new("103228", "Crystal Technologies Limited", "Extended detection and response (XDR) solution (CrowdStrike)", "IT Expenses", "InfoSec", "Timothy Seki", "Existing", "Kenya", "USD", 487301.0m, 487301.0m, 64323732.0m, 132.0m, "USD", 559607.0m, 559607.0m, 74987338.0m, 134.0m, "BAU"),
        new("102691", "Perfios", "Statement Analyzer", "IT Expenses", "Applications", "Kevin Njuguna", "Existing with Growth", "India", "USD", 386220.0m, 448014.82m, 59137955.93m, 132.0m, "USD", 525557.28m, 609646.44m, 81692623.6m, 134.0m, "BAU"),
        new("102190", "Newgen Software Technologies Limite", "IBPS AMC and Process Improvement Initiatives & Innovation", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "India", "USD", 423976.0m, 491812.16m, 64919205.12m, 132.0m, "USD", 505821.0m, 586752.0m, 78624770.0m, 134.0m, "BAU"),
        new("100603", "Bloomberg", "Treasury Trading Terminals(Main Bank ONLY)", "Reuters/ bloomberg", "Applications", "Kevin Njuguna", "Existing with Growth", "USA", "USD", 398419.0m, 398419.0m, 52591354.0m, 132.0001m, "USD", 480220.0m, 557056.0m, 74645443.0m, 133.9999m, "BAU"),
        new("102538", "SI Consult", "Managed SOC Services - Subscription cloud Monitoring Subscription", "IT Expenses", "InfoSec", "Timothy Seki", "Existing with Growth", "UK", "USD", 346065.0m, 401435.0m, 52989413.0m, 132.0m, "USD", 550000.0m, 550000.0m, 73700000.0m, 134.0m, "BAU"),
        new("101165", "Tezza Business Soln", "Outsourced Resources(EPM,RPA)", "IT Expenses", "Outsourced", "Ngula Wambua", "Existing", "Kenya", "KES", 65153999.0m, 65153999.0m, 65153999.0m, 1.0m, "KES", 68411700.0m, 68411700.0m, 68411700.0m, 1.0m, "BAU"),
        new("101725", "Ronford", "Pamoja Support", "IT Expenses", "Channels", "Charles Owala", "New", "Kenya", "KES", 15000000.0m, 15000000.0m, 15000000.0m, 1.0m, "USD", 528000.0m, 528000.0m, 70752000.0m, 134.0m, "Strategic"),
        new("103335", "Simplify3x Software Private Limited", "Offshore Development Centre(ODC)", "IT Expenses", "Outsourced", "Charles Owala", "New", "India", "USD", 100000.0m, 100000.0m, 13200000.0m, 132.0m, "USD", 300000.0m, 300000.0m, 40200000.0m, 134.0m, "Strategic"),
        new("101207", "DOWN TO EARTH TECHNOLOGIES LIMITED", "DexGuard Subscription Year 1 (Mobile App encryption Tool Pamoja and Connect Plus)", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 150000.0m, 150000.0m, 20100000.0m, 134.0m, "Strategic"),
        new("102586", "Nathan Claire Limited", "Dynatrace APM Monitoring & CustomerDigitalExp Bundles", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "USD", 255605.0m, 255605.0m, 33739809.0m, 131.9998m, "USD", 468975.0m, 468975.0m, 62842650.0m, 134.0m, "BAU"),
        new("100225", "Safaricom", "Colocation - Server hosting - iCOLO", "Communications", "Infrastructure", "Charles Owala", "Existing", "Kenya", "KES", 67060947.0m, 67060947.0m, 67060947.0m, 1.0m, "KES", 60000000.0m, 60000000.0m, 60000000.0m, 1.0m, "BAU"),
        new("100069", "Dimension Data Solutions Limited", "MimeCast - Subscription & SLA", "IT Expenses", "InfoSec", "Timothy Seki", "Existing with Growth", "Kenya", "USD", 314802.0m, 314802.0m, 41553927.0m, 132.0002m, "USD", 410478.0m, 410478.0m, 55004010.0m, 133.9999m, "BAU"),
        new("PENDING", "TBA", "Cloud-Native Application Protection Platform (CNAPP)", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 400000.0m, 400000.0m, 53600000.0m, 134.0m, "BAU"),
        new("102705", "DataGear", "SAS AML - SLA & DG - AMC", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "USD", 330349.0m, 330349.0m, 43606088.0m, 132.0001m, "USD", 389746.0m, 389746.0m, 52226007.0m, 134.0001m, "BAU"),
        new("102570", "Intellect", "Corporate Banking System (Intellect) - AMC", "IT Expenses", "Channels", "Charles Owala", "Existing", "Kenya", "USD", 297599.0m, 297599.0m, 39283048.0m, 131.9999m, "USD", 363394.0m, 363394.0m, 48694730.0m, 133.9998m, "BAU"),
        new("PENDING", "TBA", "Reduce, Eliminate or Automate Initiative/Innovation", "IT Expenses", "BPM", "Patrick Muchoki", "New", "Kenya", "USD", 227000.0m, 263320.0m, 34758240.0m, 132.0m, "KES", 227000.0m, 227000.0m, 30418000.0m, 1.0m, "Strategic"),
        new("100385", "Sybyl", "X10- Hardware Support", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "USD", 48747047.0m, 56546574.0m, 56546574.0m, 1.0m, "KES", 48747047.0m, 48747047.0m, 48747047.0m, 1.0m, "BAU"),
        new("100633", "Sensys", "T24 Support (5 Resources)", "IT Expenses", "Outsourced", "Charles Owala", "Existing", "Kenya", "KES", 7860000.0m, 9117600.0m, 9117600.0m, 1.0m, "KES", 47000000.0m, 47000000.0m, 47000000.0m, 1.0m, "BAU"),
        new("PENDING", "TBA", "API Security Management & Testing", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 0.0m, 0.0m, 0.0m, 134.0m, "Strategic"),
        new("102570", "Intellect", "Corporate Banking System (Intellect) - COE", "IT Expenses", "Channels", "Charles Owala", "New", "Kenya", "USD", 235224.0m, 272860.0m, 36563219.0m, 133.9999m, "USD", 299838.0m, 347812.0m, 46606819.0m, 134.0m, "Strategic"),
        new("103264", "NSI RAI LIMITED", "ManageEngine (ADAudit Plus / Patch Manager / Password Pro) - AMC", "IT Expenses", "InfoSec", "Timothy Seki", "Existing", "Kenya", "USD", 234381.0m, 234381.0m, 30938330.0m, 132.0002m, "USD", 250928.0m, 250928.0m, 32620678.0m, 130.0002m, "BAU"),
        new("100988", "Oracle Technology Systems Kenya", "Oracle ACS - SSC Support", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "KES", 46646282.0m, 46646282.0m, 46646282.0m, 1.0m, "KES", 44538261.0m, 44538261.0m, 44538261.0m, 1.0m, "Strategic"),
        new("100069", "Dimension Data Solutions Limited", "Eleveo-Zoom - Subscription & SLA(Renewal of Zoom Call Recording and Quality Management Solution Subscription)", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "USD", 93509.0m, 93509.0m, 12343188.0m, 132.0m, "USD", 326801.0m, 326801.0m, 43791361.0m, 134.0001m, "BAU"),
        new("PENDING", "TBA", "Additional Resources(DMO) 2 additional resources", "IT Expenses", "Outsourced", "Patrick Kariuki", "New", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 12000000.0m, 12000000.0m, 12000000.0m, 1.0m, "Strategic"),
        new("102661", "Konvergenz Network Solutions Ltd", "Beyond Trust Privilege Access Management Subs", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 316800.0m, 316800.0m, 42451200.0m, 134.0m, "BAU"),
        new("103236", "IP River Limited", "Radware Cloud WAF Subscription", "IT Expenses", "InfoSec", "Timothy Seki", "Existing", "Kenya", "USD", 212874.0m, 212874.0m, 28099360.0m, 132.0m, "USD", 242874.0m, 242874.0m, 32545108.0m, 134.0m, "BAU"),
        new("101149", "Isolutions Associates", "Data Loss Prevention Solution(Forcepoint)", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "USD", 441898.0m, 441898.0m, 58330536.0m, 132.0m, "USD", 311273.0m, 311273.0m, 41710630.0m, 134.0002m, "BAU"),
        new("100225", "Safaricom", "Branch Connectivity", "Communications", "Infrastructure", "Charles Owala", "Existing", "Kenya", "KES", 38431407.0m, 38431407.0m, 38431407.0m, 1.0m, "KES", 40739835.0m, 40739835.0m, 40739835.0m, 1.0m, "BAU"),
        new("PENDING", "TBA", "Automated Penetration Testing – Horizon3", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 0.0m, 0.0m, 0.0m, 134.0m, "BAU"),
        new("PENDING", "TBA", "AI Security Initiatives", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 500000.0m, 300000.0m, 40200000.0m, 134.0m, "Strategic"),
        new("PENDING", "TBA", "External & Internal Attack Surface Management", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 300000.0m, 300000.0m, 40200000.0m, 134.0m, "BAU"),
        new("PENDING", "TBA", "Mobile Threat Defense (MTD)", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 300000.0m, 0.0m, 0.0m, 134.0m, "BAU"),
        new("102162", "Internationalcardprocessingservltd", "Prepaid card Support & Hosting", "IT Expenses", "Channels", "Charles Owala", "Existing", "Mauritius", "USD", 266830.0m, 309523.0m, 40857082.0m, 132.0001m, "USD", 250452.0m, 290524.0m, 38930259.0m, 134.0001m, "BAU"),
        new("103451", "Protecht Limited", "Group Risk and Compliance solution", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "UK", "USD", 250000.0m, 341176.47m, 45035294.12m, 132.0m, "USD", 250000.0m, 290000.0m, 38860000.0m, 134.0m, "BAU"),
        new("102531", "East Africa Data Centre Limited", "Data Centre Colocation", "Communications", "Infrastructure", "Charles Owala", "Existing", "Kenya", "KES", 33514810.0m, 33514810.0m, 33514810.0m, 1.0m, "KES", 37679531.0m, 37679531.0m, 37679531.0m, 1.0m, "BAU"),
        new("100392", "Dimensiondatasolutionseastafricaltd", "Branch Connectivity - Internet Solution - Subscription", "Communications", "Infrastructure", "Charles Owala", "Existing", "Kenya", "KES", 25032663.24m, 27032663.24m, 27032663.24m, 1.0m, "KES", 35693189.0m, 35693189.0m, 35693189.0m, 1.0m, "BAU"),
        new("", "Hashicorp", "Terraform Licenses", "IT Expenses", "Infrastructure", "Timothy Seki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 0.0m, 0.0m, 0.0m, 134.0m, "Strategic"),
        new("100888", "Netguardians", "Fraud Management System - Subscription", "IT Expenses", "InfoSec", "Timothy Seki", "Existing", "Switzerland", "USD", 263578.0m, 305750.0m, 40359063.0m, 132.0002m, "USD", 247750.0m, 247750.0m, 33198500.0m, 134.0m, "BAU"),
        new("100693", "TSYS", "Prime Card Management (Prime/Online/Fraudguard)", "IT Expenses", "Channels", "Charles Owala", "Existing", "UK", "USD", 154616.0m, 211005.0m, 27852643.0m, 131.9999m, "USD", 189111.0m, 243007.0m, 32562963.0m, 134.0001m, "BAU"),
        new("101075", "NLS", "Consolidated SLA for Kollect pro, Nquest, Itax interface, Channel Manager & special events from NLS", "IT Expenses", "Applications", "Charles Owala", "Existing", "Kenya", "USD", 226200.0m, 226200.0m, 29858400.0m, 132.0m, "USD", 218080.0m, 218080.0m, 29222720.0m, 134.0m, "BAU"),
        new("100602", "HID", "Identity Management - Subscription & SLA DigitalPersona Subscription License", "IT Expenses", "InfoSec", "Timothy Seki", "Existing", "France", "USD", 132085.0m, 153219.0m, 20224855.0m, 131.9997m, "USD", 185159.0m, 214784.0m, 28781115.0m, 134.0003m, "BAU"),
        new("103583", "SGX", "Online FXTrading Platform For Customers", "IT Expenses", "Applications", "Kevin Njuguna", "New", "Singapore", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 167040.0m, 210470.0m, 28203034.0m, 134.0003m, "Strategic"),
        new("PENDING", "TBA", "AI Subscriptions(Chatgpt,Claude Enterprise,Gemini,Elevenlabs)", "IT Expenses", "BPM", "Patrick Kariuki/Patrick Muchoki/Charles Owala", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 210000.0m, 210000.0m, 28140000.0m, 134.0m, "Strategic"),
        new("PENDING", "TBA", "DevSecOps Enhancements – Checkmarx", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 200000.0m, 200000.0m, 26800000.0m, 134.0m, "BAU"),
        new("PENDING", "TBA", "Cloud Observability Platform", "IT Expenses", "Infrastructure", "Charles Owala", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 200000.0m, 100000.0m, 13400000.0m, 134.0m, "Strategic"),
        new("PENDING", "TBA", "Enterprise Identity Services Suite (Database Estate)", "IT Expenses", "Infrastructure", "Charles Owala", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 200000.0m, 100000.0m, 13400000.0m, 134.0m, "BAU"),
        new("100049", "Computech", "Enterprise Back-Up Solution", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "USD", 152065.0m, 152065.0m, 20072602.0m, 132.0001m, "USD", 194798.0m, 194798.0m, 26102955.0m, 134.0001m, "BAU"),
        new("103387", "UiPath SRL", "UiPath Flex Attended License", "IT Expenses", "BPM", "Patrick Muchoki", "Existing with Growth", "ROMANIA", "USD", 36975.0m, 42891.0m, 5661612.0m, 132.0m, "USD", 100000.0m, 120000.0m, 16080000.0m, 134.0m, "Strategic"),
        new("100413", "Liquid Telecommunications Ltd", "Branch Connectivity", "Communications", "Infrastructure", "Charles Owala", "Existing", "Kenya", "KES", 17484103.0m, 17484103.0m, 17484103.0m, 1.0m, "KES", 23285376.0m, 23285376.0m, 23285376.0m, 1.0m, "Strategic"),
        new("100259", "The LR Management Group Proprietary", "E learning - AMC", "Training", "Applications", "Kevin Njuguna", "Existing", "Kenya", "KES", 20917210.0m, 20917210.0m, 20917210.0m, 1.0m, "KES", 22995800.0m, 22995800.0m, 22995800.0m, 1.0m, "BAU"),
        new("103335", "Simplify3x Software Private Limited", "Outsourced Resources for I.T CODE REVIEW", "IT Expenses", "Outsourced", "Charles Owala", "New", "India", "USD", 191093.76m, 391987.2m, 51742310.4m, 132.0m, "USD", 139392.0m, 161695.0m, 21667092.0m, 133.9998m, "BAU"),
        new("100373", "Deloitte And Touche", "I.T Audit", "IT Expenses", "InfoSec", "Timothy Seki", "Existing", "Kenya", "KES", 25000000.0m, 29000000.0m, 29000000.0m, 1.0m, "KES", 21489081.0m, 21489081.0m, 21489081.0m, 1.0m, "Strategic"),
        new("PENDING", "TBA", "Cybersecurity Awareness Platform", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 160000.0m, 160000.0m, 21440000.0m, 134.0m, "BAU"),
        new("100607", "EFT Corporation", "Postilion ATM Switch", "IT Expenses", "Channels", "Charles Owala", "Existing", "Mauritius", "USD", 114509.0m, 132830.0m, 17533569.0m, 132.0001m, "USD", 129612.0m, 155535.0m, 20841683.0m, 134.0m, "BAU"),
        new("102783", "Sprout Social Inc", "SocialMedia Listening Tool Subs", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "USD", 41787.0m, 60591.0m, 7998041.0m, 132.0005m, "KES", 81207.0m, 117749.0m, 20622642.0m, 1.0m, "BAU"),
        new("100395", "Jamii Telkom", "Branch Connectivity", "Communications", "Infrastructure", "Charles Owala", "Existing", "Kenya", "KES", 18610969.0m, 18610969.0m, 18610969.0m, 1.0m, "KES", 20327328.0m, 20327328.0m, 20327328.0m, 1.0m, "BAU"),
        new("100745", "Transbusiness Machine", "IBM QRadar SIEM - Subscription & SLA", "IT Expenses", "InfoSec", "Timothy Seki", "Existing", "Kenya", "USD", 143000.0m, 19889758.0m, 19889758.0m, 1.0m, "USD", 150000.0m, 150000.0m, 20100000.0m, 134.0m, "BAU"),
        new("PENDING", "TBA", "Application Whitelisting / Application Control", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 100000.0m, 100000.0m, 13400000.0m, 134.0m, "BAU"),
        new("PENDING", "TBA", "Cybersecurity Awareness, Training & Upskilling Initiatives", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 0.0m, 0.0m, 0.0m, 134.0m, "BAU"),
        new("102034", "Office Technologies Ltd", "Leasing of Printers", "Printing & Stationery", "Applications", "Kevin Njuguna", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 19887622.0m, 19887622.0m, 19887622.0m, 1.0m, "BAU"),
        new("100111", "Impax Business Solutions", "CRM Cloud Support - AMC", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "USD", 57600.0m, 57600.0m, 7603200.0m, 132.0m, "USD", 87000.0m, 87000.0m, 11658000.0m, 134.0m, "BAU"),
        new("100257", "Copycat", "HP 3par Storage & Servers - AMC & SLA", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "KES", 16500816.0m, 16500816.0m, 16500816.0m, 1.0m, "KES", 19800979.0m, 19800979.0m, 19800979.0m, 1.0m, "BAU"),
        new("100385", "Sybyl", "SDWAN-Router and Switches", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "USD", 40600.0m, 40600.0m, 5359200.0m, 132.0m, "USD", 140600.0m, 140600.0m, 18840400.0m, 134.0m, "BAU"),
        new("103474", "PORTSWIGGER LTD", "Dynamic Application Security Testing Tool-BurpSuite", "IT Expenses", "InfoSec", "Timothy Seki", "Existing", "UK", "USD", 133974.0m, 133974.0m, 17684594.0m, 132.0002m, "USD", 139774.0m, 139774.0m, 18729743.0m, 134.0002m, "BAU"),
        new("100049", "Computech", "Lease of Computers - Desktops & Laptops", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "USD", 114257.0m, 114257.0m, 15081927.0m, 132.0m, "KES", 17569359.0m, 17569359.0m, 17569359.0m, 1.0m, "BAU"),
        new("103335", "Simplify3x Software Private Limited", "Outsourced Resources for BPM", "IT Expenses", "Outsourced", "Patrick Muchoki", "Existing", "India", "USD", 337920.0m, 391987.2m, 51742310.4m, 132.0m, "USD", 100000.0m, 100000.0m, 13400000.0m, 134.0m, "BAU"),
        new("103197", "Orange Cyberdefense South Africa", "RedTeam Vulnerability Assessment", "IT Expenses", "InfoSec", "Timothy Seki", "Existing", "South Africa", "USD", 110023.0m, 110023.0m, 14523095.0m, 132.0005m, "USD", 50000.0m, 58000.0m, 7772000.0m, 134.0m, "BAU"),
        new("100988", "Oracle Technology Systems Kenya", "X10- SoftwareSupport", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "USD", 127600.0m, 148016.0m, 19538112.0m, 132.0m, "USD", 127600.0m, 127600.0m, 17098400.0m, 134.0m, "BAU"),
        new("100614", "Factiva Ltd", "Dow Jones Risk & Compliance Feeds", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "UK", "USD", 87485.0m, 87485.0m, 11547983.0m, 131.9996m, "USD", 109557.0m, 127086.0m, 17029469.0m, 133.9996m, "BAU"),
        new("100794", "LNRS Data Services Limited", "Bankers Almanac & Global Payments", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "UK", "GBP", 83900.0m, 83900.0m, 11074762.0m, 131.9995m, "GBP", 83107.0m, 96404.0m, 16884193.0m, 175.14m, "BAU"),
        new("102035", "Risk Logix", "Enterprise GRC System - AMC", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "UK", "USD", 94285.0m, 128671.0m, 16984605.0m, 132.0003m, "USD", 95000.0m, 124450.0m, 16676300.0m, 134.0m, "BAU"),
        new("100385", "Sybyl", "Huawei Storage Dorado 18000 Expansion", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "USD", 120309.0m, 120309.0m, 15880788.0m, 132.0m, "USD", 120309.0m, 120309.0m, 16121406.0m, 134.0m, "BAU"),
        new("102613", "Phynatech", "IT-Project Manager Shirley", "IT Expenses", "Outsourced", "Ngula Wambua", "Existing", "Kenya", "KES", 8352000.0m, 9688320.0m, 9688320.0m, 1.0m, "KES", 16008000.0m, 16008000.0m, 16008000.0m, 1.0m, "BAU"),
        new("102396", "AMAZON WEB SERVICES EMEA SARL", "AWS Subscription", "IT Expenses", "Data Management", "Patrick Kariuki", "Existing", "USA", "USD", 92373.98m, 0.0m, 0.0m, 132.0m, "USD", 80000.0m, 92800.0m, 12435200.0m, 134.0m, "Strategic"),
        new("103264", "NSI RAI LIMITED", "ManageEngine ServiceDesk - AMC", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "USD", 126393.0m, 126393.0m, 16683811.0m, 131.9995m, "USD", 112105.0m, 112105.0m, 15022093.0m, 134.0002m, "BAU"),
        new("PENDING", "TBA", "Cloud Security Posture Management (CSPM)", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "KES", 12920000.0m, 14987200.0m, 14987200.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "BAU"),
        new("100256", "Temenos Headquarters Sa", "Onsite Support FLS(Fast Level Support)", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Geneva-Switzerland", "USD", 111723.0m, 111723.0m, 14747436.0m, 132.0m, "USD", 80000.0m, 80000.0m, 10720000.0m, 134.0m, "BAU"),
        new("100834", "East Africa Data Handlers", "Forensic Tools", "IT Expenses", "InfoSec", "Peter Osanya", "Existing", "Kenya", "KES", 14682114.0m, 17031252.14m, 17031252.14m, 1.0m, "KES", 14682114.0m, 14682114.0m, 14682114.0m, 1.0m, "BAU"),
        new("103280", "Gurock", "Testrail for Test Management", "IT Expenses", "EPM", "Ngula Wambua", "Existing", "USA", "USD", 73200.0m, 106140.0m, 14010480.0m, 132.0m, "USD", 81026.0m, 117488.0m, 15743389.0m, 134.0m, "BAU"),
        new("100049", "Computech", "ICT Outsourced Staff for LAN Support - 12 resources & maintenance", "IT Expenses", "Outsourced", "Kevin Njuguna", "Existing", "Kenya", "KES", 13918914.0m, 13918914.0m, 13918914.0m, 1.0m, "KES", 13407344.0m, 13407344.0m, 13407344.0m, 1.0m, "BAU"),
        new("PENDING", "TBA", "Subsidiary support and Compliance enablement initiaves", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 100000.0m, 0.0m, 0.0m, 134.0m, "BAU"),
        new("103413", "Monotype", "Century Gothic subscription", "IT Expenses", "Applications", "Charles Ndirangu", "Existing", "UK", "GBP", 76775.0m, 104414.0m, 19316590.0m, 185.0m, "GBP", 120000.0m, 139200.0m, 24379488.0m, 175.14m, "BAU"),
        new("103297", "RelationalFinancialSolutionsLimited", "(Atlassian)Jira Software Subscription for Test Case Management", "IT Expenses", "EPM", "Ngula Wambua", "Existing", "Kenya", "KES", 19690080.0m, 22840493.0m, 22840493.0m, 1.0m, "USD", 94558.0m, 94558.0m, 12670758.0m, 133.9999m, "BAU"),
        new("100848", "Infosents", "Forensics Audit", "IT Expenses", "InfoSec", "Timothy Seki", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 12591947.0m, 12591947.0m, 12591947.0m, 1.0m, "BAU"),
        new("PENDING", "TBA", "External Attack Surface Management (EASM) Solution", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "KES", 10336000.0m, 11989760.0m, 11989760.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "BAU"),
        new("103473", "MediroBelayManagedServices(Pty) Ltd", "Performance Testing and Engineering subscription", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "South Africa", "USD", 69900.0m, 81084.0m, 10703088.0m, 132.0m, "USD", 89192.0m, 89192.0m, 11951782.0m, 134.0006m, "BAU"),
        new("102398", "SECTECH", "Custody Plus system - AMC", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "UK", "USD", 51719.0m, 70581.0m, 9316722.0m, 132.0004m, "USD", 66455.0m, 85394.0m, 11442800.0m, 134.0m, "BAU"),
        new("101075", "NLS", "Level 3 Technical Support For Core APIS", "IT Expenses", "Channels", "Charles Owala", "Existing", "Kenya", "KES", 11437864.0m, 13267923.0m, 13267923.0m, 1.0m, "KES", 11437864.0m, 11437864.0m, 11437864.0m, 1.0m, "BAU"),
        new("100385", "Sybyl", "Data Center Network Switches-ADC/ICOLO/NCBA CENTRE", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "USD", 78691.0m, 78691.0m, 10387172.0m, 131.9995m, "USD", 82983.0m, 82983.0m, 11119719.0m, 134.0m, "BAU"),
        new("100069", "Dimension Data Solutions Limited", "CoreSecuritySubs Yr1-PaloAlto Firewall", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "USD", 79215.0m, 79215.0m, 10456354.0m, 131.9997m, "USD", 79215.0m, 79215.0m, 10614810.0m, 134.0m, "BAU"),
        new("101059", "FIS Systems", "Intellisuite Reconciliation System - AMC", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "KES", 9671508.0m, 9671508.0m, 9671508.0m, 1.0m, "KES", 10575504.0m, 10575504.0m, 10575504.0m, 1.0m, "BAU"),
        new("100111", "Impax Business Solutions", "Fixed Asset Bankwide Asset Verification", "IT Expenses", "Applications", "Kevin Njuguna", "New", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 5000000.0m, 5000000.0m, 5000000.0m, 1.0m, "BAU"),
        new("100385", "Sybyl", "ICT Outsourced Staff - 2 resources (DBAs)", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "KES", 9187200.0m, 9187200.0m, 9187200.0m, 1.0m, "KES", 9646560.0m, 9646560.0m, 9646560.0m, 1.0m, "BAU"),
        new("100069", "Dimension Data Solutions Limited", "CiscoFirewall Subs&Premiumsupport YR1", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "USD", 71770.0m, 71770.0m, 9473574.0m, 131.9991m, "USD", 71770.0m, 71770.0m, 9617180.0m, 134.0m, "BAU"),
        new("100385", "Sybyl", "Campus Network NCBA Centre,House,Promenade,Annex and Wabera", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "USD", 60488.0m, 60488.0m, 0.0m, 132.0m, "USD", 60488.0m, 60488.0m, 9068361.0m, 149.92m, "BAU"),
        new("100367", "Craft Silicon", "NCBA Now - Elma Support", "Elma App Fees", "Channels", "Collyns Ouko", "Existing", "Kenya", "USD", 69600.0m, 69600.0m, 9187200.0m, 132.0m, "USD", 69600.0m, 69600.0m, 9048000.0m, 130.0m, "BAU"),
        new("102175", "Sunoida", "Vision Revenue Assurance", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "UAE", "USD", 55000.0m, 70888.89m, 9357333.33m, 132.0m, "USD", 57750.0m, 66990.0m, 8976660.0m, 134.0m, "BAU"),
        new("103232", "Afenoid", "PCI DSS Audit", "IT Expenses", "InfoSec", "Timothy Seki", "Existing", "UK", "USD", 55000.0m, 63800.0m, 8421600.0m, 132.0m, "USD", 55000.0m, 63800.0m, 8549200.0m, 134.0m, "BAU"),
        new("PENDING", "TBA", "SQL monitoring tool", "IT Expenses", "Infrastructure", "Charles Owala", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 63700.0m, 63700.0m, 8535800.0m, 134.0m, "BAU"),
        new("100634", "Hitec Laboratiories Limited", "Policy Hub", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "UK", "GBP", 20545.0m, 23832.0m, 4408895.0m, 184.999m, "GBP", 38316.0m, 44446.0m, 7784309.0m, 175.1408m, "BAU"),
        new("100999", "Fintech", "ChequePoint System - AMC", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "USD", 52194.0m, 52194.0m, 6889666.0m, 132.0011m, "USD", 58562.0m, 58562.0m, 7847333.0m, 134.0004m, "BAU"),
        new("101149", "Isolutions Associates", "Insight-VM Subscription (vulnerability)", "IT Expenses", "InfoSec", "Timothy Seki", "Existing", "Kenya", "KES", 6095035.0m, 6095035.0m, 6095035.0m, 1.0m, "KES", 7362810.0m, 7362810.0m, 7362810.0m, 1.0m, "BAU"),
        new("100633", "Sensys", "Sensys T24Slim Environment", "IT Expenses", "Infrastructure", "Charles Owala", "New", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 7656000.0m, 7656000.0m, 7656000.0m, 1.0m, "BAU"),
        new("100069", "Dimension Data Solutions Limited", "Firewall Policy Governance and Management - Tufin", "IT Expenses", "Infrastructure", "Charles Owala", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "KES", 7514401.0m, 7514401.0m, 7514401.0m, 1.0m, "BAU"),
        new("", "Applied Principles", "CIMTRAK File Integrity Monitoring Solution", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "KES", 7438813.0m, 7438813.0m, 7438813.0m, 1.0m, "BAU"),
        new("102823", "SurveyToConnectTechnologySolutions", "Customer Experience Survey Tool", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Dubai", "USD", 63000.0m, 91350.0m, 12058200.0m, 132.0m, "USD", 47670.0m, 55297.0m, 7188636.0m, 130.0005m, "BAU"),
        new("102676", "Geda Limited", "E-signature solution docusign", "IT Expenses", "BPM", "Patrick Muchoki", "Existing", "Kenya", "USD", 46052.0m, 46052.0m, 6078864.0m, 132.0m, "USD", 55262.0m, 55262.0m, 7184112.0m, 130.0009m, "BAU"),
        new("102155", "M-Tech", "C2B - SLA Support", "IT Expenses", "Channels", "Collyns Ouko", "Existing", "Kenya", "KES", 6600000.0m, 6600000.0m, 6600000.0m, 1.0m, "KES", 6960000.0m, 6960000.0m, 6960000.0m, 1.0m, "BAU"),
        new("101725", "Ronford", "WAPTX, USSD (654), B2C, Biller Aggregation, SMS Gateway - SLA", "IT Expenses", "Channels", "Collyns Ouko", "Existing", "Kenya", "KES", 6960000.0m, 6960000.0m, 6960000.0m, 1.0m, "KES", 6960000.0m, 6960000.0m, 6960000.0m, 1.0m, "BAU"),
        new("PENDING", "TBA", "Analytics and license cost for Splunk Use cases", "IT Expenses", "Infrastructure", "Charles Owala", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 51000.0m, 51000.0m, 6834000.0m, 134.0m, "BAU"),
        new("100182", "NCR", "ATM Monitoring Software (APTRA) - Licences", "IT Expenses", "Channels", "Charles Owala", "Existing", "Kenya", "USD", 49000.0m, 49000.0m, 6468000.0m, 132.0m, "USD", 50470.0m, 50470.0m, 6762980.0m, 134.0m, "BAU"),
        new("102270", "Altron KE (Tano Digital)", "HSM Support", "IT Expenses", "Channels", "Charles Owala", "Existing", "Kenya", "USD", 150104.0m, 150104.0m, 19813717.0m, 131.9999m, "USD", 50035.0m, 50035.0m, 6704690.0m, 134.0m, "BAU"),
        new("PENDING", "TBA", "Microsoft Azure Sentinel – Logging Capacity Uplift", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 50000.0m, 50000.0m, 6700000.0m, 134.0m, "BAU"),
        new("PENDING", "TBA", "Automated Network Access Control (NAC) Gaps Remediation", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 30000.0m, 30000.0m, 4020000.0m, 134.0m, "BAU"),
        new("PENDING", "TBA", "Design and Build Support for the new Intranet", "IT Expenses", "Infrastructure", "Charles Owala", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 50000.0m, 50000.0m, 6700000.0m, 134.0m, "BAU"),
        new("102685", "ABRIS", "GAMMA T24 monitoring and COB Automation Solution - Licences & AMC", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Hungary", "USD", 32250.0m, 46763.0m, 6172650.0m, 131.9986m, "USD", 37248.0m, 50658.0m, 6788112.0m, 133.9988m, "BAU"),
        new("100413", "Liquid Telecommunications Ltd", "Branch Connectivity - Microsoft Express Route (Internet)", "Communications", "Infrastructure", "Charles Owala", "Existing", "Kenya", "USD", 44833.0m, 44833.0m, 5917980.0m, 132.0005m, "USD", 49256.0m, 49256.0m, 6600293.0m, 133.9998m, "BAU"),
        new("101078", "Tieto", "Tieto Card Consolidation Phase 1 Prepaid cards for corporate customers configuration; Prepayed Corporate Card migration from Powercard", "IT Expenses", "Channels", "Charles Owala", "New", "Latvia", "USD", 48720.0m, 48720.0m, 6431040.0m, 132.0m, "USD", 48720.0m, 48720.0m, 6528480.0m, 134.0m, "BAU"),
        new("102175", "Sunoida", "Foreign Account Tax Compliance Act (FATCA) and the Common Reporting Standards (CRS).", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Dubai", "USD", 42000.0m, 60900.0m, 8038800.0m, 132.0m, "USD", 42000.0m, 48720.0m, 6528480.0m, 134.0m, "BAU"),
        new("100049", "Computech", "Desktop Support & Maintenance for all subsidiaries in Kenya & Maintanance", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 6494979.0m, 6494979.0m, 6494979.0m, 1.0m, "BAU"),
        new("103644", "Kolsit Resourcing Ltd", "Data Engineer - RESOURCE", "IT Expenses", "Outsourced", "Patrick Kariuki", "New", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 5568000.0m, 5568000.0m, 5568000.0m, 1.0m, "BAU"),
        new("100385", "Sybyl", "M8 Oracle Server & SAN Switches - SLA (Hardware Support)", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "KES", 9291388.0m, 9291388.0m, 9291388.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "BAU"),
        new("101157", "NCC group", "Software Escrow-T24,SASA,ELMA,IBPS,Chequepoint,i-pen,custody plus,Connect Plus,M-PESA Broker – M Tech", "IT Expenses", "Infrastructure", "Charles Owala", "Existing with Growth", "UK", "GBP", 1930.0m, 2238.8m, 414178.0m, 185.0m, "GBP", 25229.0m, 29265.0m, 5125483.0m, 175.1404m, "BAU"),
        new("101129", "Prosolutions Integration Limited", "iCon Middleware - AMC", "IT Expenses", "Channels", "Charles Owala", "Existing", "South Africa", "USD", 28900.0m, 37249.0m, 4916853.0m, 131.9996m, "USD", 32780.0m, 38025.0m, 5095323.0m, 133.9993m, "Strategic"),
        new("101137", "Datasec Limited", "ISO Certifications Maturity Assessments", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 5060000.0m, 5060000.0m, 5060000.0m, 1.0m, "BAU"),
        new("100454", "Telkom - KE", "Branch Connectivity", "Communications", "Infrastructure", "Charles Owala", "Existing", "Kenya", "KES", 4770000.0m, 5422867.0m, 5422867.0m, 1.0m, "KES", 4795251.0m, 4795251.0m, 4795251.0m, 1.0m, "BAU"),
        new("102238", "Safetek Systems Limited", "Komiut Maintenance", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "USD", 34800.0m, 34800.0m, 4593600.0m, 132.0m, "USD", 34800.0m, 34800.0m, 4663200.0m, 134.0m, "BAU"),
        new("100225", "Safaricom", "IMIS / SIM swap", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 4580352.0m, 4580352.0m, 4580352.0m, 1.0m, "BAU"),
        new("PENDING", "TBA", "Cyber Crisis tabletop simulations", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Kenya", "KES", 3876000.0m, 4496160.0m, 4496160.0m, 1.0m, "KES", 2500000.0m, 2500000.0m, 2500000.0m, 1.0m, "BAU"),
        new("100385", "Sybyl", "Huawei Storage Expansion PR OceanStor Dorado 6000 V6-HWARE", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "USD", 33048.0m, 33048.0m, 4362370.0m, 132.001m, "USD", 33048.0m, 33048.0m, 4428467.0m, 134.0011m, "BAU"),
        new("100849", "Wolters Kluwer", "TeamCentral - AMC", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "UK", "USD", 23847.0m, 27663.0m, 3651466.0m, 131.9982m, "USD", 27293.0m, 31660.0m, 4242423.0m, 133.9995m, "BAU"),
        new("101236", "X-InfoTech", "Cards Instant Issuance Software Support - AMC", "IT Expenses", "Channels", "Charles Owala", "Existing", "Kenya", "KES", 5053979.0m, 5053979.0m, 5053979.0m, 1.0m, "KES", 4085815.0m, 4085815.0m, 4085815.0m, 1.0m, "BAU"),
        new("102927", "Talkative LTD", "VideoChat for Diaspora", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "UK", "USD", 21600.0m, 25056.0m, 3307392.0m, 132.0m, "USD", 26136.0m, 30318.0m, 4062580.0m, 133.9989m, "BAU"),
        new("102205", "Amali", "Online Cheque Deposit / Direct Debit Solution / Checkoff /Amali Hub / Clearing", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "KES", 3597473.0m, 3597473.0m, 3597473.0m, 1.0m, "KES", 3960704.0m, 3960704.0m, 3960704.0m, 1.0m, "BAU"),
        new("102705", "DataGear", "ADK-RenewalSWIFTAlliance July23-June2024", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "USD", 23020.0m, 23020.0m, 3038666.0m, 132.0011m, "USD", 27918.0m, 26649.0m, 3570934.0m, 133.9988m, "BAU"),
        new("101564", "Sea Submarine Communications Ltd", "OCI Connect", "IT Expenses", "Infrastructure", "Charles Owala", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 27840.0m, 27840.0m, 3730560.0m, 134.0m, "BAU"),
        new("102897", "Truecaller International Llp", "Trucaller Subscription", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "India", "USD", 23880.0m, 23880.0m, 3152160.0m, 132.0m, "USD", 26268.0m, 26268.0m, 3519912.0m, 134.0m, "BAU"),
        new("100118", "Echotel International Kenya Limited", "Cloud services", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 3363710.0m, 3363710.0m, 3363710.0m, 1.0m, "BAU"),
        new("102360", "Liquid Telecommunications Ltd", "SWIFT Connectivity Link", "Communications", "Infrastructure", "Charles Owala", "Existing", "UK", "USD", 21410.0m, 24836.0m, 3278360.0m, 132.0003m, "USD", 21410.0m, 24836.0m, 3328033.0m, 134.0004m, "BAU"),
        new("100747", "Finvent", "Wealth Management - AMC", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Greece", "EUR", 13188.0m, 19123.0m, 3155229.0m, 164.9965m, "USD", 17584.0m, 21101.0m, 3163432.0m, 149.9186m, "BAU"),
        new("103353", "BSI", "Certification ISO 20000, 27001&27701 For Kenya", "IT Expenses", "InfoSec", "Timothy Seki", "New", "Dubai", "USD", 12200.0m, 14152.0m, 1868064.0m, 132.0m, "USD", 18663.0m, 21649.0m, 2900915.0m, 133.9976m, "BAU"),
        new("101236", "X-InfoTech", "Idemia Solvo Fly 8L personalization script", "IT Expenses", "Channels", "Charles Owala", "Existing", "Kenya", "EUR", 19140.0m, 19140.0m, 0.0m, 165.0m, "EUR", 19140.0m, 19140.0m, 2869469.0m, 149.92m, "BAU"),
        new("100086", "Fincom", "MICR Cheque scanner / Readers - AMC", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 2853166.0m, 2853166.0m, 2853166.0m, 1.0m, "BAU"),
        new("100588", "Altron Digital Business", "SSL Certificates", "IT Expenses", "InfoSec", "Timothy Seki", "Existing", "South Africa", "USD", 10034.0m, 12932.0m, 1707055.0m, 132.0024m, "USD", 42900.0m, 49764.0m, 6668376.0m, 134.0m, "BAU"),
        new("103357", "APTIVAA MANAGEMENT CONSULTING L L C", "Expected Credit Losses (ECL) Computation System", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Dubai", "USD", 16020.0m, 18583.0m, 2452982.0m, 132.0014m, "USD", 17622.0m, 20442.0m, 2739164.0m, 133.9969m, "BAU"),
        new("103232", "Afenoid", "SWIFT CSP Assessment", "IT Expenses", "Infrastructure", "Timothy Seki", "Existing", "UK", "USD", 20300.0m, 20300.0m, 2710050.0m, 133.5m, "USD", 20300.0m, 20300.0m, 2720200.0m, 134.0m, "BAU"),
        new("103237", "NASDAQ BOARDVANTAGE", "Board Meetings - Subscription", "IT Expenses", "Applications", "David Nyamato", "Existing", "UK", "USD", 13549.0m, 0.0m, 0.0m, 132.0m, "USD", 13549.0m, 18426.0m, 2469115.0m, 134.0017m, "BAU"),
        new("101786", "Chella Software Private Ltd Sez Uni", "AMC for ClearVision", "IT Expenses", "INVESTMENT BANK", "INVESTMENT BANK", "Existing", "India", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 0.0m, 0.0m, 0.0m, 134.0m, "BAU"),
        new("102155", "M-Tech", "USSD 388 DormantAccount Monthly SLA & Rental Fee", "Communications", "Channels", "charles Owala", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 2338560.0m, 2338560.0m, 2338560.0m, 1.0m, "BAU"),
        new("100385", "Sybyl", "Huawei Dorado Storage - AMC & SLA", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "USD", 16524.0m, 16524.0m, 2181185.0m, 132.001m, "USD", 17400.0m, 17400.0m, 2331600.0m, 134.0m, "BAU"),
        new("102920", "Enviro Serve Recycling And Services", "Ewaste Management", "IT Expenses", "Infrastructure", "Charles Owala", "New", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 2085811.0m, 2085811.0m, 2085811.0m, 1.0m, "BAU"),
        new("100832", "Fitch Solutions Group Ltd", "BMI Online Subscription", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "UK", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 15511.0m, 15511.0m, 2078474.0m, 134.0m, "BAU"),
        new("100090", "Fones Direct Ltd", "EndPoints Purchases", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 2060809.0m, 2060809.0m, 2060809.0m, 1.0m, "BAU"),
        new("100444", "Silensec", "Managed NCBA Website Security Services", "IT Expenses", "InfoSec", "Timothy Seki", "Existing", "Kenya", "USD", 13920.0m, 13920.0m, 1837440.0m, 132.0m, "USD", 5000.0m, 5000.0m, 670000.0m, 134.0m, "BAU"),
        new("100111", "Impax Business Solutions", "Fixed Asset Management Resource (1 year)", "IT Expenses", "Outsourced", "Justus Mungai", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 1948800.0m, 1948800.0m, 1948800.0m, 1.0m, "BAU"),
        new("103523", "Bloomberg Industry Group", "Bloomberg Tax Research", "Reuters/ bloomberg", "Applications", "Kevin Njuguna", "Existing", "USA", "USD", 10321.0m, 10321.0m, 1362372.0m, 132.0m, "USD", 11353.0m, 13170.0m, 1764726.0m, 133.9959m, "BAU"),
        new("100365", "Computer Revolution Africa", "ADOBE subscriptions,", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "KES", 1363046.0m, 0.0m, 0.0m, 1.0m, "KES", 1635656.0m, 1635656.0m, 1635656.0m, 1.0m, "BAU"),
        new("100634", "Hitec Laboratiories Limited", "Datastore - Subscription", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "UK", "GBP", 6488.23m, 7526.35m, 1392374.16m, 184.9999m, "GBP", 7526.0m, 8731.0m, 1529071.0m, 175.1313m, "BAU"),
        new("", "Crisis Control", "Call Tree Automation", "IT Expenses", "Applications", "Kevin Njuguna", "New", "UK", "USD", 7500.0m, 8700.0m, 1148400.0m, 132.0m, "USD", 7500.0m, 10875.0m, 1457250.0m, 134.0m, "Strategic"),
        new("102595", "Ranslr Limited", "VSS System resporation", "IT Expenses", "Channels", "charles Owala", "Existing", "Kenya", "USD", 9310.0m, 10800.0m, 1441747.0m, 133.4951m, "USD", 9310.0m, 10800.0m, 1447146.0m, 133.995m, "Strategic"),
        new("102155", "M-Tech", "USSD 244 Pamoja Monthly SLA & Rental Fee", "Communications", "Channels", "charles Owala", "Existing", "Kenya", "KES", 1188000.0m, 0.0m, 0.0m, 1.0m, "KES", 1252800.0m, 1252800.0m, 1252800.0m, 1.0m, "BAU"),
        new("102874", "Deloitte Tip Offs Anonymous (Pty) Limited", "Whistle Blowing System", "IT Expenses", "InfoSec", "Timothy Seki", "Existing", "South Africa", "USD", 6800.0m, 7888.0m, 1041216.0m, 132.0m, "USD", 6800.0m, 7888.0m, 1056992.0m, 134.0m, "BAU"),
        new("100049", "Computech", "Servers for Test and Development Environments", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "USD", 7412.0m, 7412.0m, 978348.0m, 131.9951m, "USD", 7412.0m, 0.0m, 0.0m, 134.0m, "Strategic"),
        new("100182", "NCR", "ATM Software - AMC", "IT Expenses", "Channels", "Charles Owala", "Existing", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 0.0m, 0.0m, 0.0m, 134.0m, "BAU"),
        new("101564", "Sea Submarine Communications Ltd", "Internet connectivity - 100Mbps ExNIC", "Communications", "Infrastructure", "Charles Owala", "Existing", "Kenya", "KES", 800400.0m, 800400.0m, 800400.0m, 1.0m, "KES", 840420.0m, 840420.0m, 840420.0m, 1.0m, "BAU"),
        new("102155", "M-Tech", "ShortCode 20488,24388,20588 Monthly Fees", "Communications", "Channels", "Charles Owala", "Existing", "Kenya", "KES", 792000.0m, 0.0m, 0.0m, 1.0m, "KES", 792000.0m, 792000.0m, 792000.0m, 1.0m, "BAU"),
        new("100077", "Elite Digital", "Adobe AMC (MCC)", "IT Expenses", "Applications", "James Mutiso", "Existing", "Kenya", "USD", 5563.0m, 5563.0m, 734364.0m, 132.0086m, "USD", 5563.0m, 5563.0m, 745490.0m, 134.0086m, "BAU"),
        new("100403", "(KENEX)KENYACOMMERCEEXCHANGESERVICEBUREAU", "Kprinter AMC", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "USD", 4176.0m, 4176.0m, 551232.0m, 132.0m, "USD", 4594.0m, 4594.0m, 615542.0m, 133.9882m, "BAU"),
        new("100403", "(KENEX)KENYACOMMERCEEXCHANGESERVICEBUREAU", "Swift DR(BCP)", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "EUR", 0.0m, 0.0m, 0.0m, 165.0m, "USD", 2784.0m, 2784.0m, 417377.0m, 149.9199m, "BAU"),
        new("102215", "Sybrin Kenya Limited", "CTS Read only", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "USD", 3092.0m, 3092.0m, 408198.0m, 132.0175m, "USD", 3092.0m, 3092.0m, 414383.0m, 134.0178m, "BAU"),
        new("101216", "Velocity", "Electronic Statements", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "KES", 814000.0m, 0.0m, 0.0m, 1.0m, "USD", 2900.0m, 2900.0m, 388600.0m, 134.0m, "BAU"),
        new("100403", "(KENEX)KENYACOMMERCEEXCHANGESERVICEBUREAU", "SWIFT ISO20022 MT&MX License", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "USD", 2320.0m, 2320.0m, 306240.0m, 132.0m, "USD", 2552.0m, 2552.0m, 341968.0m, 134.0m, "BAU"),
        new("100367", "Craft Silicon", "Transactions", "Elma App Fees", "Elma App Fees", "Collyns Ouko", "Existing", "Kenya", "KES", 138000.0m, 0.0m, 0.0m, 1.0m, "KES", 138000.0m, 138000.0m, 138000.0m, 1.0m, "BAU"),
        new("100367", "Craft Silicon", "Bulk SMS - Subscription", "Communications", "Channels", "Collyns Ouko", "Existing", "Kenya", "KES", 100000.0m, 100000.0m, 100000.0m, 1.0m, "KES", 100000.0m, 100000.0m, 100000.0m, 1.0m, "BAU"),
        new("100366", "Comunications Authority of Kenya", "VSAT Connectivity License", "IT Expenses", "Channels", "Charles Owala", "Existing", "Kenya", "KES", 80000.0m, 80000.0m, 80000.0m, 1.0m, "KES", 100000.0m, 100000.0m, 100000.0m, 1.0m, "BAU"),
        new("100364", "Compulynx Limited", "Middleware E-TIMS Invoices", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 100000.0m, 100000.0m, 100000.0m, 1.0m, "BAU"),
        new("101564", "Sea Submarine Communications Ltd", "Internet connectivity 2 Gigabytes", "Communications", "Infrastructure", "Charles Owala", "Existing", "Kenya", "KES", 11525760.0m, 11525760.0m, 11525760.0m, 1.0m, "KES", 11261628.0m, 11261628.0m, 11261628.0m, 1.0m, "BAU"),
        new("101417", "Afrinic", "Bank Subscription Services", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Mauritius", "USD", 330.0m, 448.8m, 0.0m, 132.0m, "USD", 330.0m, 449.0m, 60139.0m, 133.9399m, "BAU"),
        new("102151", "Marathon Element Blue", "Customer Credit Journey Redesign", "IT Expenses", "Outsourced", "Patrick Muchoki", "Existing", "Kenya", "KES", 94500000.0m, 109620000.0m, 109620000.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "BAU"),
        new("102687", "Seidor", "Ariba", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "EUR", 243739.0m, 232345.0m, 38336999.0m, 165.0003m, "EUR", 0.0m, 0.0m, 0.0m, 149.92m, "BAU"),
        new("100988", "Oracle Technology Systems Kenya", "Oracle Software - AMC (NON-ULA)", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "KES", 16298996.0m, 16298996.0m, 16298996.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "BAU"),
        new("101617", "Redington", "Oracle M8 SuperCluster Lease", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "BAU"),
        new("100988", "Oracle Technology Systems Kenya", "NCBA Connect (FCDB) - AMC", "IT Expenses", "Channels", "Charles Owala", "Existing", "Kenya", "KES", 9135226.0m, 9135226.0m, 9135226.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "BAU"),
        new("100988", "Oracle Technology Systems Kenya", "NCBA Connect (FCDB) - Extended Support (FCDB is end of life for 9 Years). Awaiting CIB go live", "IT Expenses", "Channels", "Charles Owala", "Existing", "Kenya", "USD", 150800.0m, 150800.0m, 19905600.0m, 132.0m, "USD", 0.0m, 0.0m, 0.0m, 134.0m, "BAU"),
        new("100257", "Copycat", "Postgre SQLOnPrem-48Licensesfor 360 Plan & Support Loop DFS", "IT Expenses", "LOOP", "Amon Ngechu", "Existing", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 0.0m, 0.0m, 0.0m, 134.0m, "BAU"),
        new("100009", "Airtel Networks Kenya Limited", "Voice Calls", "Communications", "Commercial Services", "Justus Mungai", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "BAU"),
        new("102100", "PENSOFT SYSTEMS LIMITED", "Bancassurance System (EBIMA) - AMC", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "USD", 0.0m, 0.0m, 0.0m, 134.0m, "BAU"),
        new("102160", "Zenevan", "NCBA Group Website Dev. & Maintenance", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "KES", 3201600.0m, 3201600.0m, 3201600.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "BAU"),
        new("100057", "Crescent Tech Ltd", "Printer Maintenance", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "BAU"),
        new("101156", "Revival Software (Former ACL)", "Audit Analytics", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "BAU"),
        new("100454", "Telkom Kenya", "Voice Calls", "Communications", "Commercial Services", "Justus Mungai", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "BAU"),
        new("100988", "Oracle Technology Systems Kenya", "Exadata Support for BanqTech", "IT Expenses", "BanqTech", "Amon Ngechu", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "BAU"),
        new("100988", "Oracle Technology Systems Kenya", "Customer Value Management System for BanqTech", "IT Expenses", "BanqTech", "Amon Ngechu", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "BAU"),
        new("100225", "Safaricom", "Voice call", "Communications", "Infrastructure", "Justus Mungai", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "BAU"),
        new("100225", "Safaricom", "CUG Calls", "Communications", "Commercial Services", "Justus Mungai", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "BAU"),
        new("100225", "Safaricom", "USSD Shortcodes - Subscription", "Communications", "Channels", "Charles Owala", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "BAU"),
        new("102055", "Beijing Murong Info Technology Inc", "Loop Merchant Web & App Development and Maintenance(LOOP)", "IT Expenses", "LOOP", "LOOP", "Existing", "China", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 0.0m, 0.0m, 0.0m, 134.0m, "BAU"),
        new("101242", "Fime SAS", "EMV Certification(LOOP)", "LOOP", "LOOP", "LOOP", "Existing", "France", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 0.0m, 0.0m, 0.0m, 134.0m, "BAU"),
        new("102250", "Invent Consulting Ltd", "Car Duka Support and Maintenance(Leasing)", "Leasing", "Leasing", "Leasing", "Existing", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 0.0m, 0.0m, 0.0m, 134.0m, "BAU"),
        new("100404", "Kenswitch Limited", "Card and Mpesa Trasactions", "IT Expenses", "Channels", "Charles Owala", "Existing", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 0.0m, 0.0m, 0.0m, 134.0m, "BAU"),
        new("102912", "Logrocket, Inc.", "Logrocket product analysis(LOOP)", "LOOP", "LOOP", "LOOP", "Existing", "USA", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 0.0m, 0.0m, 0.0m, 134.0m, "BAU"),
        new("102898", "Mango Technologies, Inc.", "Click up subscription(LOOP)", "LOOP", "LOOP", "LOOP", "Existing", "USA", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 0.0m, 0.0m, 0.0m, 134.0m, "BAU"),
        new("102395", "Masterpiece Fusion Ltd", "Beedee System Maintenance(TradeFinance)", "Trade Finance", "Trade Finance", "Sally Chege", "Existing", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 0.0m, 0.0m, 0.0m, 134.0m, "BAU"),
        new("102890", "Modefinserver Private Limited", "Augmented Resources(LOOP)", "LOOP", "LOOP", "LOOP", "Existing", "UAE", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 0.0m, 0.0m, 0.0m, 134.0m, "BAU"),
        new("102400", "Salute I World Ltd", "Endpoint purchases", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "BAU"),
        new("103262", "Synthesissoftwaretechnologies(Pty)L", "Next Best Offer Solution", "IT Expenses", "Data Management", "Patrick Kariuki", "Existing", "South Africa", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 0.0m, 0.0m, 0.0m, 134.0m, "BAU"),
        new("102498", "Finsense", "Devops Engineers", "IT Expenses", "Outsourced", "Charles Owala", "Existing", "Kenya", "KES", 13030536.0m, 15115422.0m, 15115422.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "Strategic"),
        new("102151", "Marathon Element Blue", "NCBA Group Website Dev. & Maintenance", "IT Expenses", "Applications", "Kevin Njuguna", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 3828000.0m, 3828000.0m, 3828000.0m, 1.0m, "BAU"),
        new("103462", "Simplify IT Limited", "CodeTwo Signature subscription", "IT Expenses", "Infrastructure", "Charles Owala", "Existing", "Kenya", "KES", 0.0m, 0.0m, 0.0m, 1.0m, "KES", 2088000.0m, 2088000.0m, 2088000.0m, 1.0m, "BAU"),
        new("", "Quintica (Service Now)", "Software Asset Management Tool", "IT Expenses", "Applications", "Kevin Njuguna", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 200000.0m, 200000.0m, 26800000.0m, 134.0m, "Strategic"),
        new("PENDING", "TBA", "Test Automation Implementation", "IT Expenses", "EPM", "Ngula Wambua", "New", "Kenya", "KES", 2992800.0m, 3471648.0m, 3471648.0m, 1.0m, "KES", 5985600.0m, 5985600.0m, 5985600.0m, 1.0m, "Strategic"),
        new("", "IBPS Process Improvement Initiatives & Innovation", "IT Expenses", "IT Expenses", "BPM", "Patrick Muchoki", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 0.0m, 0.0m, 0.0m, 134.0m, "Strategic"),
        new("", "Change Requests Opex Budget", "IT Expenses", "IT Expenses", "EPM", "Ngula Wambua", "New", "Kenya", "USD", 0.0m, 0.0m, 0.0m, 132.0m, "USD", 378788.0m, 378788.0m, 50757576.0m, 134.0m, "BAU"),
        new("PENDING", "TBA", "Credit Scorecards", "IT Expenses", "DMO", "Patrick Muchoki", "New", "Kenya", "KES", 36400000.0m, 42224000.0m, 42224000.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "Strategic"),
        new("PENDING", "TBA", "Monitoring System-Transaction Level Observability Enhancements", "IT Expenses", "Applications", "Kevin Njuguna", "New", "Kenya", "KES", 30000000.0m, 34800000.0m, 34800000.0m, 1.0m, "KES", 0.0m, 0.0m, 0.0m, 1.0m, "Strategic"),
    };
}
