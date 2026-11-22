# NCBA Bank — Annual Budget Planning Automation & Optimisation Platform

**Version:** 0.2 (Draft Concept Implementation)  
**Target Audience:** Commercial Services, Technology & Operations, Finance, Tax, and Executive Stakeholders  
**Tech Stack:** ASP.NET Core 6 (C#) Web API • React 18 + TypeScript + Microsoft Fluent UI v9 • Microsoft Entra ID (Azure AD) • SQL Server

---

## 🏛️ Business Overview & Context

This platform digitalises and controls the annual OPEX budget planning, challenge, scenario modelling, and approval lifecycle for NCBA Bank's technology and operations services. It replaces a manual, spreadsheet- and email-driven process with a single source of budget truth.

### Key Objectives
1. **Roll-Forward & Exception Management**: Rolls forward approved vendor and service catalogues from the prior year (e.g. 2026/2027) so teams edit only exceptions.
2. **Standard 10-Column Cost Build-up**: Breaks out base costs, contracted price locks, planning CPI (default 3%), tax treatments (VAT 16%, WHT 5%/20%, DTA treaties), and period FX conversion to Kenya Shillings (KES).
3. **Appointed Finance Resource Role**: The Head of Commercial Services appoints up to two named Finance resources who validate vendor master numbers, cost centres, tax treatments, and prior unpaid obligations via a dedicated workbench before Stage 2 submission. A formal **Finance Validation Certificate** is generated and attached to executive decision packs.
4. **Deterministic Budget Challenge Engine**: When Group Directors or Finance set a portfolio reduction ceiling (e.g. reducing from KES 6.85B to KES 4.0B), the engine allocates cuts fairly across departments using transparent weights (flexible spend share vs. proposed additions value), protecting contractual minimums, regulatory controls, and confirmed unpaid obligations.
5. **Appeals & 3-Day Turnaround Governance**: Department heads view their allocated targets and suggested line cuts, and can re-select discretionary items or raise formal appeals.

---

## 🏗️ Architecture & Microsoft Integration

```mermaid
flowchart TD
    EntraID["Microsoft Entra ID (Azure AD)\nSingle Sign-On & Role-Based Access"]
    Client["React Frontend\nMicrosoft Fluent UI v9 & Teams Theme"]
    API["ASP.NET Core 6 Web API\nC# 10 • Clean Architecture"]
    DB[("SQL Server / Azure SQL\nEF Core 6")]
    EPPlus["EPPlus Engine\n10-Column Master Excel Export"]
    OpenXml["OpenXML SDK\n8-Slide Management PowerPoint Pack"]
    Copilot["Azure OpenAI Service\nCopilot Advisory Review (ROI & Risk)"]
    Teams["Microsoft Teams Connector\nStage Deadline & Escalation Alerts"]

    EntraID --> Client
    Client --> API
    API --> DB
    API --> EPPlus
    API --> OpenXml
    API --> Copilot
    API --> Teams
```

---

## 📦 13 Modules Breakdown

| Module | Name | Key Functionality | Main Users |
|---|---|---|---|
| **M1** | Cycle & Workflow | 9-stage governance timeline, stage timers, immutable snapshots | Cycle Admin, Head of CS |
| **M2** | Vendor & Service Register | >200 vendors, distinct services, SAP vendor IDs, criticality | Commercial Preparers |
| **M3** | Pricing & Cost Build-up | Fixed vs CPI (3%), multi-year minimums, invoice reconciliation | Commercial Services |
| **M4** | Tax & FX Rules | Kenya VAT 16%, WHT 5%/20%, DTA treaties, treasury FX rates | Tax Rule Steward, Finance |
| **M5** | Proposals & Delegation | Department new service requests, up to 2 delegates per dept | Department Heads & Delegates |
| **M6** | Validation & Finance Workbench | Queue for vendor mismatches, tax review, Finance Certificate | Appointed Finance Resource |
| **M7** | Challenge & Scenario Engine | Target ceiling input, fair allocation metrics, protected spend | Group Director, Head of CS |
| **M8** | Actuals & Commitments | Separation of approved budget, actual paid, and unpaid obligations | Finance Resource |
| **M9** | AI Assistance (Copilot) | Advisory risk-of-not-continuing and ROI challenge | All roles (Advisory Only) |
| **M10** | Reporting & Analytics | Executive dashboards, Excel master export, PowerPoint pack | Group Director, Finance |
| **M11** | Notifications & Collaboration| Deadline reminders, Teams webhooks, department task inboxes | All users |
| **M12** | Identity, Audit & Admin | Entra ID authentication, field-level access, SIEM audit trail | Auditors, Administrators |
| **M13** | Integration & Data Gateway | Controlled Excel import/export, SAP ECC & Ariba read-only stubs | Integration Admins |

---

## 🚀 Running the Platform

### Prerequisites
- [.NET 6.0 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) or later
- [Node.js](https://nodejs.org/) v18+ and npm
- SQL Server (or InMemory provider for rapid offline testing)

### 1. Backend Web API
```bash
cd src/NCBABudget.API
dotnet restore
dotnet run
```
- API starts at `http://localhost:5000`
- Interactive Swagger documentation available at: `http://localhost:5000/swagger`

### 2. React Web Frontend
```bash
cd src/NCBABudget.Web
npm install
npm run dev
```
- Web application opens at `http://localhost:3000`
- Styled with **Microsoft Fluent UI v9** using NCBA corporate branding (`#004C97` Navy, `#E8B84B` Gold).

---

## 🔒 Security & Bank Compliance Notice

1. **Deterministic Calculations**: Budget calculations, tax computations, and challenge allocations are completely deterministic and mathematically reproducible. AI / Copilot models are strictly advisory and never approve budgets, invent tax positions, or override contractual terms.
2. **Segregation of Duties**: Enforces hard platform caps:
   - Max 2 Finance Resources per cycle (1 Primary, 1 Alternate)
   - Max 3 Commercial Services preparers
   - Max 2 preparation delegates per department head
3. **Auditability**: All state mutations and overrides are logged into the tamper-protected SIEM audit trail with Entra ID user identifiers, timestamps, and client IP addresses.
