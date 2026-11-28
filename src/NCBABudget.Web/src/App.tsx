import { lazy, Suspense } from 'react'
import { Routes, Route, Navigate, useNavigate } from 'react-router-dom'
import { Spinner } from '@fluentui/react-components'
import AppShell from '@/components/AppShell'
import { AuthProvider, useAuthContext } from '@/context/AuthContext'
import { CycleProvider } from '@/context/CycleContext'

// Lazy page imports
const DashboardPage      = lazy(() => import('@/pages/DashboardPage'))
const CyclesPage         = lazy(() => import('@/pages/CyclesPage'))
const CycleDetailPage    = lazy(() => import('@/pages/CycleDetailPage'))
const VendorRegisterPage = lazy(() => import('@/pages/VendorRegisterPage'))
const CostLinesPage      = lazy(() => import('@/pages/CostLinesPage'))
const FinanceWorkbenchPage = lazy(() => import('@/pages/FinanceWorkbenchPage'))
const DepartmentPage     = lazy(() => import('@/pages/DepartmentPage'))
const ProposalsPage      = lazy(() => import('@/pages/ProposalsPage'))
const ScenariosPage      = lazy(() => import('@/pages/ScenariosPage'))
const AuditPage          = lazy(() => import('@/pages/AuditPage'))
const AdminPage          = lazy(() => import('@/pages/AdminPage'))

function RequireAuth({ children }: { children: React.ReactNode }) {
  const { isAuthenticated } = useAuthContext()
  if (!isAuthenticated) {
    return <Navigate to="/login" replace />
  }
  return <>{children}</>
}

function LoginPage() {
  const { isAuthenticated } = useAuthContext()
  if (isAuthenticated) {
    return <Navigate to="/dashboard" replace />
  }
  return (
    <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'center', minHeight: '100vh', background: 'linear-gradient(135deg, #F5EEF8 0%, #EFE2F7 45%, #FDECF7 100%)' }}>
      <div style={{ background: '#FFFFFF', borderRadius: 16, padding: 40, textAlign: 'center', maxWidth: 440, border: '1px solid #EDEBE9', boxShadow: '0 8px 32px rgba(116, 39, 116, 0.12)' }}>
        <div style={{ width: 52, height: 52, borderRadius: 12, background: 'linear-gradient(135deg, #742774 0%, #A4267C 100%)', color: '#FFFFFF', display: 'inline-flex', alignItems: 'center', justifyContent: 'center', fontWeight: 700, fontSize: 22, marginBottom: 20, boxShadow: '0 4px 12px rgba(116, 39, 116, 0.25)' }}>
          P
        </div>
        <h2 style={{ color: '#242424', marginBottom: 8, fontWeight: 600 }}>NCBA Budget Planning Platform</h2>
        <p style={{ color: '#616161', marginBottom: 24, fontSize: 14 }}>Explore the budget workflow in Demo Mode or configure Azure AD SSO</p>
        <SignInButton />
      </div>
    </div>
  )
}

function SignInButton() {
  const { enterDemoMode } = useAuthContext()
  const navigate = useNavigate()

  const handleDemoLogin = () => {
    enterDemoMode()
    navigate('/dashboard', { replace: true })
  }

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 12 }}>
      <button
        onClick={handleDemoLogin}
        style={{
          background: 'linear-gradient(90deg, #742774 0%, #A4267C 100%)',
          color: 'white',
          border: 'none',
          borderRadius: 6,
          padding: '12px 24px',
          fontSize: 15,
          fontWeight: 600,
          cursor: 'pointer',
          boxShadow: '0 2px 8px rgba(116, 39, 116, 0.28)',
        }}
      >
        Continue to App (Demo / Workflow Preview)
      </button>

      <button
        disabled
        title="Microsoft Entra ID (Azure AD) SSO is disabled until Tenant ID & Client ID are configured"
        style={{
          background: '#E2E8F0',
          color: '#64748B',
          border: '1px solid #CBD5E1',
          borderRadius: 4,
          padding: '10px 24px',
          fontSize: 14,
          cursor: 'not-allowed',
          opacity: 0.75,
        }}
      >
        Sign in with Microsoft (Disabled — Azure AD not configured)
      </button>

      <span style={{ fontSize: 12, color: '#64748B', marginTop: 4 }}>
        Microsoft SSO is greyed out so you can test the application and workflows without an Azure AD tenant.
      </span>
    </div>
  )
}

const SuspenseFallback = () => (
  <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', height: '50vh' }}>
    <Spinner size="large" label="Loading…" />
  </div>
)

export default function App() {
  return (
    <AuthProvider>
      <CycleProvider>
        <Suspense fallback={<SuspenseFallback />}>
          <Routes>
            <Route path="/login" element={<LoginPage />} />
            <Route
              path="/"
              element={
                <RequireAuth>
                  <AppShell />
                </RequireAuth>
              }
            >
              <Route index element={<Navigate to="/dashboard" replace />} />
              <Route path="dashboard" element={<DashboardPage />} />
              <Route path="cycles" element={<CyclesPage />} />
              <Route path="cycles/:cycleId" element={<CycleDetailPage />} />
              <Route path="cycles/:cycleId/vendors" element={<VendorRegisterPage />} />
              <Route path="cycles/:cycleId/costlines" element={<CostLinesPage />} />
              <Route path="cycles/:cycleId/finance" element={<FinanceWorkbenchPage />} />
              <Route path="cycles/:cycleId/departments/:deptId" element={<DepartmentPage />} />
              <Route path="cycles/:cycleId/proposals" element={<ProposalsPage />} />
              <Route path="cycles/:cycleId/scenarios" element={<ScenariosPage />} />
              <Route path="cycles/:cycleId/audit" element={<AuditPage />} />
              <Route path="admin" element={<AdminPage />} />
            </Route>
            <Route path="*" element={<Navigate to="/dashboard" replace />} />
          </Routes>
        </Suspense>
      </CycleProvider>
    </AuthProvider>
  )
}
