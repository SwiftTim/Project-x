-- ============================================================
-- NCBA Budget Platform – Reference / Seed Data
-- File: 01_ReferenceData.sql
-- Run after: 001_InitialSchema.sql
-- ============================================================

SET NOCOUNT ON;
GO

-- ──────────────────────────────────────────────
-- 1. DEPARTMENTS
-- ──────────────────────────────────────────────
INSERT INTO Departments (Name, Code, HeadUserId) VALUES
    ('Commercial Services', 'CS',  NULL),
    ('Technology',          'TECH', NULL),
    ('Operations',          'OPS',  NULL),
    ('Enterprise Performance Management', 'EPM', NULL),
    ('Digital & Mobile Operations',      'DMO', NULL);
GO

-- ──────────────────────────────────────────────
-- 2. TAX TREATMENTS
-- ──────────────────────────────────────────────
INSERT INTO TaxTreatments (Country, TreatmentCode, Description, Rate, IsWithholding, IsDta, EffectiveFrom, CreatedBy) VALUES
    ('Kenya',   'KE-VAT-16',    'Kenya Standard VAT 16%',                            16.0000, 0, 0, '2024-01-01', 'system'),
    ('Kenya',   'KE-WHT-5',     'Kenya WHT 5% – Professional Services',               5.0000, 1, 0, '2024-01-01', 'system'),
    ('Kenya',   'KE-WHT-20',    'Kenya WHT 20% – Maintenance & Repair',              20.0000, 1, 0, '2024-01-01', 'system'),
    ('UK',      'DTA-UK',       'DTA with United Kingdom – reduced rate',             10.0000, 1, 1, '2024-01-01', 'system'),
    ('India',   'DTA-INDIA',    'DTA with India – reduced WHT rate',                 10.0000, 1, 1, '2024-01-01', 'system'),
    ('USA',     'US-EXPORT',    'US Export Supply – WHT 15%',                        15.0000, 1, 0, '2024-01-01', 'system'),
    ('EU',      'EU-STANDARD',  'EU Standard VAT equivalent rate',                   20.0000, 0, 0, '2024-01-01', 'system'),
    ('Kenya',   'KE-ZERO',      'Zero-rated supply (VAT Act s.8)',                    0.0000, 0, 0, '2024-01-01', 'system'),
    ('Kenya',   'KE-EXEMPT',    'VAT-exempt supply (VAT Act Second Schedule)',         0.0000, 0, 0, '2024-01-01', 'system'),
    ('Global',  'NEGOTIATED',   'Negotiated / special rate – see agreement',           0.0000, 0, 0, '2024-01-01', 'system');
GO

-- ──────────────────────────────────────────────
-- 3. FX RATES (effective 2026-01-01)
-- ──────────────────────────────────────────────
INSERT INTO FxRates (FromCurrency, ToCurrency, Rate, RateDate, Source, CreatedBy) VALUES
    ('USD', 'KES', 130.000000, '2026-01-01', 'CBK Reference Rate', 'system'),
    ('EUR', 'KES', 142.000000, '2026-01-01', 'CBK Reference Rate', 'system'),
    ('GBP', 'KES', 165.000000, '2026-01-01', 'CBK Reference Rate', 'system'),
    ('KES', 'KES',   1.000000, '2026-01-01', 'Identity',           'system');
GO

-- ──────────────────────────────────────────────
-- 4. VENDORS
-- ──────────────────────────────────────────────
INSERT INTO Vendors (VendorName, SapVendorNumber, Country, Status) VALUES
    ('Microsoft Corporation',    'V-10001', 'USA',     'Active'),
    ('Oracle Corporation',       'V-10002', 'USA',     'Active'),
    ('SAP SE',                   'V-10003', 'Germany', 'Active'),
    ('Safaricom PLC',            'V-10004', 'Kenya',   'Active'),
    ('IBM Corporation',          'V-10005', 'USA',     'Active');
GO

-- ──────────────────────────────────────────────
-- 5. SAMPLE VENDOR SERVICES
-- (linked to vendors above; Ids 1-5 assumed after seed)
-- ──────────────────────────────────────────────
-- Microsoft → Technology dept (Id=2)
INSERT INTO VendorServices (VendorId, ServiceName, ShortDescription, ArchitecturePlacement, Status, DepartmentId) VALUES
    (1, 'Microsoft 365 E3 Licensing',  'Enterprise email, collaboration and productivity suite', 'SaaS – Cloud',   'Active', 2),
    (1, 'Azure Cloud Platform',        'IaaS/PaaS compute, storage and networking',              'IaaS – Cloud',   'Active', 2),
    (2, 'Oracle DB Enterprise',        'On-premise relational database licensing & support',      'On-Premise',     'Active', 2),
    (3, 'SAP S/4HANA Finance Module',  'Core banking and finance ERP module',                    'Hybrid',         'Active', 4),
    (4, 'Safaricom M-PESA Gateway',    'Mobile money integration and transaction processing',     'SaaS – Local',   'Active', 5),
    (5, 'IBM MQ Enterprise',           'Enterprise messaging middleware',                         'On-Premise',     'Active', 3);
GO

-- ──────────────────────────────────────────────
-- 6. BUDGET CYCLE
-- ──────────────────────────────────────────────
INSERT INTO BudgetCycles (Name, Year, Status, StartDate, EndDate, BaselineYear, DefaultCpiPct, CreatedBy) VALUES
    ('2027 OPEX Budget', 2027, 'Draft',
     '2026-07-01 00:00:00', '2027-06-30 00:00:00',
     2026, 5.50, 'system');
GO

-- Create the 9 default stages for cycle 1
DECLARE @CycleId INT = SCOPE_IDENTITY();

INSERT INTO CycleStages (CycleId, StageNumber, Name, Status) VALUES
    (@CycleId, 0, 'Cycle Setup',                     'Open'),
    (@CycleId, 1, 'Vendor & Service Catalogue',      'Pending'),
    (@CycleId, 2, 'Department Submission',           'Pending'),
    (@CycleId, 3, 'Finance Validation & Tax Review', 'Pending'),
    (@CycleId, 4, 'Budget Compilation',              'Pending'),
    (@CycleId, 5, 'Challenge & Scenario Modelling',  'Pending'),
    (@CycleId, 6, 'Appeals & Adjudication',          'Pending'),
    (@CycleId, 7, 'Board Approval',                  'Pending'),
    (@CycleId, 8, 'Publication & Handover',          'Pending');
GO

-- ──────────────────────────────────────────────
-- 7. SAMPLE COST LINES for the 2027 cycle
-- ──────────────────────────────────────────────
-- Ids: Cycle=1, VendorServices 1-6, TaxTreatments 1,6,4,8,1,2
INSERT INTO CostLines
    (CycleId, VendorServiceId, PricingBasis, CpiPct, BaseCost, TaxTreatmentId, TaxAmount, TotalCostInclTax,
     Currency, FxRate, CostInKes, IsProtected, IsAddition, FinanceStatus)
VALUES
    -- M365 E3 (USD → KES, VAT+WHT via treaty, treat as US-EXPORT 15% WHT)
    (1, 1, 'Fixed', NULL, 150000.00, 6, 22500.00, 172500.00, 'USD', 130.00, 22425000.00, 0, 0, 'Pending'),
    -- Azure Cloud (USD, US-EXPORT WHT 15%)
    (1, 2, 'CPI',  5.5, 200000.00, 6, 30000.00, 230000.00, 'USD', 130.00, 29900000.00, 0, 0, 'Pending'),
    -- Oracle DB (USD, DTA-UK rate used as approximation for US, 10%)
    (1, 3, 'Contracted', NULL, 80000.00, 4, 8000.00, 88000.00, 'USD', 130.00, 11440000.00, 1, 0, 'Pending'),
    -- SAP S/4HANA (EUR, Zero-rated per DTA)
    (1, 4, 'Fixed', NULL, 120000.00, 8, 0.00, 120000.00, 'EUR', 142.00, 17040000.00, 1, 0, 'Pending'),
    -- Safaricom M-PESA (KES, 16% VAT)
    (1, 5, 'Fixed', NULL, 5000000.00, 1, 800000.00, 5800000.00, 'KES', 1.00, 5800000.00, 0, 0, 'Pending'),
    -- IBM MQ (USD, WHT 5% professional)
    (1, 6, 'CPI',  5.5, 60000.00, 2, 3000.00, 63000.00, 'USD', 130.00, 8190000.00, 0, 1, 'Pending');
GO

PRINT 'Seed data 01_ReferenceData loaded successfully.';
GO
